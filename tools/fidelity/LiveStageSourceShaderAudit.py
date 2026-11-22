"""Bounded offline source/native audit and final source freeze (NO compiler/Unity).
This is trusted project tooling. Native inputs are never imported/executed as code.
Run Python -I -B. Preserves all production shader bytes and existing meta GUIDs.
"""
import argparse
import collections
import hashlib
import importlib.util
import itertools
import json
import pathlib
import re
import sys

assert sys.flags.isolated and sys.dont_write_bytecode
ROOT = pathlib.Path(__file__).resolve().parent
spec = importlib.util.spec_from_file_location('stage_schema', ROOT / 'LiveStageSourceShaderSchema.py')
schema = importlib.util.module_from_spec(spec); spec.loader.exec_module(schema)
guard = schema.guard
number_spec = importlib.util.spec_from_file_location('stage_numbers', ROOT / 'LiveStageSourceShaderNumbers.py')
numbers = importlib.util.module_from_spec(number_spec); number_spec.loader.exec_module(numbers)


def load(path, limit=16 * 1024 * 1024):
    assert path.stat().st_size <= limit, ('Bounded read refused', path)
    return json.loads(path.read_text(encoding='utf-8'))


def signatures(path, section):
    assert path.stat().st_size <= 1024 * 1024
    active = False; result = {}
    for line in path.read_text(encoding='utf-8').splitlines():
        if 'Input signature:' in line: active = section == 'input'
        elif 'Output signature:' in line: active = section == 'output'
        match = re.fullmatch(r'// (\w+)\s+(\d+)\s+([xyzw]+)\s+(\d+)\s+(\w+)\s+(\w+)(?:\s+([xyzw]+))?\s*', line)
        if match and active: result[(match[1].upper(), match[2])] = (match[3], match[7] or '')
    return result


def state_checks(state, text, label):
    maps = {
        'Cull': ('culling', {0: 'Off', 1: 'Front', 2: 'Back'}),
        'ZClip': ('zClip', {0: 'Off', 1: 'On'}),
        'ZWrite': ('zWrite', {0: 'Off', 1: 'On'}),
        'ZTest': ('zTest', {0: 'Off', 1: 'Never', 2: 'Less', 3: 'Equal', 4: 'LEqual', 5: 'Greater', 6: 'NotEqual', 7: 'GEqual', 8: 'Always'}),
        'AlphaToMask': ('alphaToMask', {0: 'Off', 1: 'On'}),
    }
    def value(field, lookup=None):
        if field['name'] not in ('', '<noninit>'): return '[' + field['name'] + ']'
        return lookup[int(field['val'])] if lookup else str(int(field['val']))
    for name, (key, values) in maps.items(): assert name + ' ' + value(state[key], values) in text, (label, name)
    blend = state['rtBlend0']; modes = {0:'Zero',1:'One',2:'DstColor',3:'SrcColor',4:'OneMinusDstColor',5:'SrcAlpha',6:'OneMinusSrcColor',7:'DstAlpha',8:'OneMinusDstAlpha',9:'SrcAlphaSaturate',10:'OneMinusSrcAlpha'}
    factors = [value(blend[k], modes) for k in ('srcBlend','destBlend','srcBlendAlpha','destBlendAlpha')]
    line = 'Blend Off' if factors == ['One','Zero','One','Zero'] else 'Blend ' + ' '.join(factors[:2]) + ', ' + ' '.join(factors[2:])
    assert line in text, (label, line)
    mask = int(blend['colMask']['val']); line = 'ColorMask ' + (''.join(c for bit,c in ((8,'R'),(4,'G'),(2,'B'),(1,'A')) if mask & bit) or '0')
    assert line in text, (label, line)
    for key, token in (('stencilRef','Ref'),('stencilReadMask','ReadMask'),('stencilWriteMask','WriteMask')):
        assert token + ' ' + value(state[key]) in text, (label, key)
    compare={0:'Off',1:'Never',2:'Less',3:'Equal',4:'LEqual',5:'Greater',6:'NotEqual',7:'GEqual',8:'Always'}
    stencil={0:'Keep',1:'Zero',2:'Replace',3:'IncrSat',4:'DecrSat',5:'Invert',6:'IncrWrap',7:'DecrWrap'}
    for key, token in (('comp','Comp'),('pass','Pass'),('fail','Fail'),('zFail','ZFail')):
        assert token + ' ' + value(state['stencilOp'][key], compare if key=='comp' else stencil) in text,(label,key)
    for key, val in state['m_Tags']['tags']: assert json.dumps(key) + '=' + json.dumps(val) in text, (label,key,val)


def lexical_csharp(path):
    # Delimiter/source checks ONLY, explicitly not C# compilation.
    text=path.read_text(encoding='utf-8')
    stripped=re.sub(r'@"(?:""|[^"])*"|"(?:\\.|[^"\\])*"|\'(?:\\.|[^\'\\])*\'|//[^\n]*|/\*.*?\*/','',text,flags=re.S)
    stack=[];pairs={')':'(',']':'[','}':'{'}
    for c in stripped:
        if c in '([{':stack.append(c)
        elif c in ')]}':assert stack and stack.pop()==pairs[c],(path,c)
    assert not stack,(path,stack)


def main():
    parser=argparse.ArgumentParser();parser.add_argument('work',type=pathlib.Path);parser.add_argument('project',type=pathlib.Path);a=parser.parse_args()
    print('MEMORY',guard.memory_guard(64*1024*1024),flush=True)
    source=load(a.work/'source-manifest.json');native=load(a.work/'native-extract/manifest.json',8*1024*1024);ledger=load(a.work/'source-ledger.json')
    assert source['bundleSha256']==native['sha256']==guard.BUNDLE_SHA
    assert guard.sha(pathlib.Path(native['bundle']))==guard.BUNDLE_SHA
    records={r['name']:r for r in native['shaders']};assert set(records)=={r['name'] for r in source['shaders']}
    root=a.project/'Assets/Resources/LiveStageShaders'
    assert len(list(root.glob('*.shader')))==len(records)==64
    report={'bundleSha256':guard.BUNDLE_SHA,'families':0,'passes':0,'nativeStageVariants':0,'sourcePrograms':0,'instructionCount':0,'uniqueNativeDxbcHashes':0,'checks':[],'gpuVerified':False,'compiled':False,'failures':[]}
    program_hashes=set();native_hashes={};all_opcodes=collections.Counter();special=[]
    for family in source['shaders']:
        guard.memory_guard(32*1024*1024)
        name=family['name'];record=records[name];folder=pathlib.Path(record['folder']);stem=name.replace('/','__')
        tree_path=folder/'tree.json';tree=load(tree_path,1024*1024)
        # Extraction's text checksums were computed over UTF-8/LF before Windows
        # write_text translated newlines. Verify that explicit text convention, then
        # record the ACTUAL retained-byte checksum in native-evidence-sha256.json.
        assert hashlib.sha256(tree_path.read_text(encoding='utf-8').encode('utf-8')).hexdigest()==record['treeSha256'],(name,'normalized tree checksum')
        assert tree['m_ParsedForm']['m_Name']==name and len(tree['m_ParsedForm']['m_SubShaders'])==1
        shader_path=root/(stem+'.shader');hlsl_path=root/(stem+'.hlsl')
        shader=shader_path.read_text(encoding='utf-8');hlsl=hlsl_path.read_text(encoding='utf-8')
        repaired, exponent_changes=numbers.repair_properties(shader)
        assert repaired==shader and not exponent_changes, (name,'ShaderLab exponent regression')
        numbers.native_property_bits(shader,family['properties'],name)
        for path in (shader_path,hlsl_path,shader_path.with_suffix('.shader.meta'),hlsl_path.with_suffix('.hlsl.meta')):
            assert path.exists() and guard.sha(path)==ledger[str(path.resolve())],('Concurrent production source change',path)
        assert 'Shader '+json.dumps(family['sourceShaderName']) in shader
        assert 'UsePass ' not in shader and 'SubProgram ' not in shader and 'Fallback Off' in shader
        assert guard.BUNDLE_SHA in shader and '// Native pathID: '+str(record['pathId']) in hlsl
        assert family['properties']==tree['m_ParsedForm']['m_PropInfo']['m_Props']
        property_block=shader.split('    Properties\n    {\n',1)[1].split('    }',1)[0]
        property_names=re.findall(r'^\s*(?:\[[^\]]+\]\s*)*(\w+)\s*\(',property_block,re.M)
        assert property_names==[p['m_Name'] for p in family['properties']],(name,'Property order/duplicates')
        source_passes=re.split(r'(?m)^        // Native pass ',shader)[1:];native_passes=tree['m_ParsedForm']['m_SubShaders'][0]['m_Passes']
        assert len(source_passes)==len(native_passes)==family['passCount']
        for index,(port,ps,emitted) in enumerate(zip(family['passes'],native_passes,source_passes)):
            assert port['state']==ps['m_State']
            state_checks(ps['m_State'],emitted.split('HLSLPROGRAM',1)[0],(name,index))
            vs=[v for group in ps['progVertex']['m_PlayerSubPrograms'] for v in group]
            fs=[v for group in ps['progFragment']['m_PlayerSubPrograms'] for v in group]
            union={k for v in vs for k in v['m_KeywordIndices']}
            for frag in fs:
                active=set(frag['m_KeywordIndices'])&union
                vert=next(v for v in vs if set(v['m_KeywordIndices'])==active)
                outputs=signatures(folder/('program-'+str(vert['m_BlobIndex'])+'.txt'),'output');inputs=signatures(folder/('program-'+str(frag['m_BlobIndex'])+'.txt'),'input')
                for semantic,(mask,used) in inputs.items():
                    if used:assert semantic in outputs and len(mask)<=len(outputs[semantic][0]),(name,index,semantic)
            for stage,key in (('vertex','progVertex'),('fragment','progFragment')):
                metadata=[p for group in ps[key]['m_PlayerSubPrograms'] for p in group]
                assert len(metadata)==len(port[stage])
                for item,expected in zip(port[stage],metadata):
                    assert item['blob']==expected['m_BlobIndex']
                    assert item['keywords']==sorted(tree['m_ParsedForm']['m_KeywordNames'][k] for k in expected['m_KeywordIndices'])
                    for keyword in item['keywords']: assert re.search(r'#pragma multi_compile(?:_vertex|_fragment)? _ '+re.escape(keyword)+r'\b',emitted),(name,index,keyword)
            special.append({'identity':name,'index':index,'name':port['name'],'state':port['state'],'vertex':port['vertex'],'fragment':port['fragment']})
        for item in record['programs']:
            p=pathlib.Path(item['asm']);dxbc=p.with_suffix('.dxbc');assert guard.sha(dxbc)==item['sha256']
            assert hashlib.sha256(p.read_text(encoding='utf-8').encode('utf-8')).hexdigest()==item['asmSha256']
            native_hashes[str(dxbc)]=item['sha256'];native_hashes[str(p)]=guard.sha(p)
        for item in record['parameterBlobs']:
            path=folder/('parameters-'+str(item['index'])+'.bin');assert guard.sha(path)==item['sha256'];native_hashes[str(path)]=item['sha256']
        native_hashes[str(folder/'tree.json')]=guard.sha(folder/'tree.json')
        for program in family['programs']:
            program_hashes.add(program['sha256']);assert program['sha256'] in hlsl
            count=sum(program['opcodes'].values());assert count>0;report['instructionCount']+=count;all_opcodes.update(program['opcodes'])
            for sampler in program['comparisonSamplers']:assert 'SamplerComparisonState sampler'+sampler+';' in hlsl
            for dynamic in program['dynamicReads']:
                assert dynamic['field'] in family['uniforms'] and family['uniforms'][dynamic['field']]['array']>0
                assert dynamic['source'] in hlsl
        assert len(re.findall(r'// DXBC \d+:',hlsl))==sum(sum(p['opcodes'].values()) for p in family['programs'])
        report['families']+=1;report['passes']+=len(family['passes']);report['sourcePrograms']+=len(family['programs']);report['nativeStageVariants']+=len(family['provenance'])
    assert report['passes']==220 and report['sourcePrograms']==463 and report['nativeStageVariants']==785
    report['uniqueNativeDxbcHashes']=len(program_hashes);report['opcodes']=dict(all_opcodes)
    for op in ('sample_c_lz','loop','endloop','continue','breakc_nz','ishl','ilt','round_z'):assert all_opcodes[op]>0
    # Owned metas only. Existing GUIDs are never rewritten.
    tests=list((a.project/'Assets/Tests/Editor').glob('LiveStageSourceShader*.cs'))
    library=a.project/'Assets/Scripts/umamusume/Gallop/Live/LiveStageSourceShaderLibrary.cs'
    fixture=a.project/'Assets/Tests/Editor/Fixtures/LiveStageSourceShaderGpuProbe.shader'
    for path in tests+[library,fixture]:schema.meta(path)
    schema.meta(root,folder=True)
    owned=list(root.iterdir())+[root.with_name(root.name+'.meta'),library,library.with_suffix('.cs.meta'),fixture,fixture.with_suffix('.shader.meta')]
    for p in tests:owned.extend((p,p.with_suffix('.cs.meta')))
    owned.extend(sorted(ROOT.glob('LiveStageSourceShader*.py')))
    owned.append(ROOT/'LiveStageSourceShaderNumberFixture.json')
    assert len(tests)==4
    for p in tests+[library]:lexical_csharp(p)
    gpu=(a.project/'Assets/Tests/Editor/LiveStageSourceShaderGpuTests.cs').read_text(encoding='utf-8')
    assert 'Shadows(command,actorProperties,shadows,state)' in gpu and 'Shadows(command,shadows,state)' not in gpu
    assert 'SetGlobalFloatArray' not in gpu and 'SetGlobalVectorArray' not in gpu and 'SetGlobalMatrixArray' not in gpu
    assert '[NonParallelizable]' in gpu and 'ReadStencil' in gpu and 'real comparison-shadow loop' in gpu
    # New GUID uniqueness across all Assets, bounded one small meta at a time.
    by_guid=collections.defaultdict(list)
    for index,path in enumerate((a.project/'Assets').rglob('*.meta')):
        if index%512==0:guard.memory_guard()
        with path.open(encoding='utf-8-sig',errors='replace') as stream:
            for _ in range(8):
                line=stream.readline()
                if line.startswith('guid: '):by_guid[line.strip()[6:]].append(str(path));break
    for path in owned:
        if path.suffix!='.meta':continue
        match=re.search(r'^guid: ([0-9a-f]{32})$',path.read_text(),re.M);assert match and len(by_guid[match[1]])==1,(path,'GUID collision')
    hashes={str(path.resolve()):guard.sha(path) for path in sorted(set(owned)) if path.is_file()}
    (a.work/'owned-files-sha256.json').write_text(json.dumps(hashes,indent=2),encoding='utf-8')
    (a.work/'native-evidence-sha256.json').write_text(json.dumps(native_hashes,indent=2),encoding='utf-8')
    (a.work/'special-pass-contract.json').write_text(json.dumps(special,indent=2),encoding='utf-8')
    report['checks']=['All64 exact pinned Stage/Prop identities','All220 pass states incl blend alpha,depth,cull,stencil and tags','All785 native stage/keyword references','All native input/output semantic links','Every emitted instruction counted; all source/native DXBC and parameter SHA256 verified','Complete comparison-sampler and dynamic-shadow array/loop paths','Production bytes unchanged since emission','No native Shader.Find/compiled-original fallback','Owned C# delimiter checks only; NO C# or shader compiler','New GUIDs unique across Assets','Native original bundle SHA256 unchanged']
    report['numberRegression']=numbers.regressions()
    report['checks'].append('No Properties exponent tokens; all native binary32 property defaults/ranges preserved')
    report['memoryAtFreeze']=guard.memory_guard()
    (a.work/'source-static-audit.json').write_text(json.dumps(report,indent=2),encoding='utf-8')
    handoff={'status':'SOURCE FROZEN','project':str(a.project),'work':str(a.work),'api':['Gallop.Live.LiveStageSourceShaderLibrary.Require(UnityEngine.Shader source)','Gallop.Live.LiveStageSourceShaderLibrary.Require(string exactName)'],'sourcePrefix':'Hidden/UmaViewer/LiveNativeStage/','resourcePrefix':'LiveStageShaders/','coverage':{k:report[k] for k in ('families','passes','nativeStageVariants','sourcePrograms','instructionCount','uniqueNativeDxbcHashes')},'exactIdentities':[f['name'] for f in source['shaders']],'otherOwners':native['otherOwners'],'nativeBundle':native['bundle'],'nativeBundleSha256':guard.BUNDLE_SHA,'missingOwnedIdentities':[],'unsupportedOpcodes':[],'sourceHashes':'owned-files-sha256.json','nativeHashes':'native-evidence-sha256.json','emitterSha256':guard.sha(ROOT/'LiveStageSourceShaderPort.py'),'staticAudit':'source-static-audit.json','nativePassContract':'special-pass-contract.json','flipscreenArtifactOnly':str(a.work/'flipscreen-request-01/manifest.json'),'verification':{'offlineStaticAudit':'PASS','CSharpCompilation':'NOT RUN','shaderCompilation':'NOT RUN','UnityImports':'NOT RUN','tests':'SOURCE ONLY, NOT RUN','nativeReferenceGPU':'NOT RUN','ordinaryLivePlayback':'NOT RUN','runtimeParityAccepted':False},'remainingObligations':['Main must run central compiler/import barrier and native-backed tests/ordinary playback; counts are not GPU acceptance.','Delegate StageController.ResolveNativeShader through Require after existing C/Monitor mappings; no LightBlinkDoubleSided fallback.','Main schedules native specialized pass groups; exact tags/states/indices in special-pass-contract.json.','Native shadow globals/arrays and actual comparison shadow maps, projector and stage/fog/light/wave clocks require runtime owners; shader port does not synthesize them.','StageSubTexDistortionTransparentWave native ParsedForm contains duplicate Wave property records; exact source preserved. Validate native/source importer behavior, do not silently discard metadata.','Neon is an authored main/back material role, with no Neon-named shader in the pinned499-identity bundle. Resolve each actual material shader; unknown identities throw.','Existing adjacent C/Monitor resources are independently owned and not reverified by this source handoff.','GPU fixture must prove _AdditionalLightsCount/UnityPerDraw light-data arrays produce nonvacuous native loop output; if Unity draw binding differs, fix fixture binding rather than suppress the shadow witness.','Main updates shared docs; this owner changed no shared StageController/Director/timeline/character/post/C/Monitor sources or docs.'],'freezeRule':'Do not modify/regenerate owned production or tests until main reports a concrete coordinated failure.'}
    (a.work/'handoff.json').write_text(json.dumps(handoff,indent=2),encoding='utf-8')
    print('SOURCE FROZEN',json.dumps({k:v for k,v in report.items() if k not in ('opcodes','checks')},indent=2),flush=True)
    print('HANDOFF',a.work/'handoff.json',flush=True)


if __name__=='__main__':main()
