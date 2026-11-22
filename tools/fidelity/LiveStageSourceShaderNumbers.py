"""Narrow reversible ShaderLab Properties exponent repair and bit-exact regression.
No shaders are regenerated. Strings, comments, HLSL, passes, properties order and
all .meta GUIDs are preserved byte-for-byte. Default is read-only audit; --apply
requires hash-ledger preconditions and repairs only explicitly named directories
and the three coordinator-authorized native beam shaders. Run Python -I -B.
"""
import argparse
import decimal
import hashlib
import importlib.util
import json
import pathlib
import re
import struct
import sys

assert sys.flags.isolated and sys.dont_write_bytecode
ROOT = pathlib.Path(__file__).resolve().parent
spec = importlib.util.spec_from_file_location('stage_number_guard', ROOT / 'LiveStageSourceShaderExtract.py')
guard = importlib.util.module_from_spec(spec); spec.loader.exec_module(guard)
EXPONENT = re.compile(r'(?<![\w.])[-+]?\d+(?:\.\d*)?[eE][+-]?\d+(?!\w)')
TOKENS = re.compile(r'"(?:\\.|[^"\\])*"|//[^\n]*|/\*.*?\*/|(?<![\w.])[-+]?\d+(?:\.\d*)?[eE][+-]?\d+(?!\w)', re.S)
NUMBER = r'[-+]?(?:\d+(?:\.\d*)?|\.\d+)(?:[eE][-+]?\d+)?'


def sha(data): return hashlib.sha256(data).hexdigest()
def bits(value): return struct.pack('<f', float(value)).hex()


def fixed_number(token):
    result = format(decimal.Decimal(token), 'f')
    if '.' not in result: result += '.0'
    assert bits(token) == bits(result), ('Binary32 changed', token, result)
    return result


def properties_span(text):
    match = re.search(r'\bProperties\s*\{', text); assert match
    start = match.end(); depth = 1
    lex = re.compile(r'"(?:\\.|[^"\\])*"|//[^\n]*|/\*.*?\*/|[{}]', re.S)
    for token in lex.finditer(text, start):
        if token[0] == '{': depth += 1
        elif token[0] == '}':
            depth -= 1
            if depth == 0: return start, token.start()
    raise ValueError('Unclosed Properties block')


def repair_properties(text):
    start, end = properties_span(text); properties = text[start:end]; changes = []
    def replace(match):
        token = match[0]
        if not EXPONENT.fullmatch(token): return token
        replacement = fixed_number(token)
        changes.append({'line': text.count('\n', 0, start + match.start()) + 1, 'before': token, 'after': replacement, 'binary32LittleEndian': bits(token)})
        return replacement
    result = text[:start] + TOKENS.sub(replace, properties) + text[end:]
    # Only literal token text changes. No whitespace/line layout, names, attributes,
    # duplicate properties, defaults/ranges semantics or executable source changes.
    after_start, after_end = properties_span(result)
    assert text[:start] == result[:after_start] and text[end:] == result[after_end:]
    for token in TOKENS.finditer(result[after_start:after_end]): assert not EXPONENT.fullmatch(token[0]), token[0]
    return result, changes


def native_property_bits(text, properties, name):
    start, end = properties_span(text); lines = [line.strip() for line in text[start:end].splitlines() if line.strip()]
    assert len(lines) == len(properties), (name, 'property count')
    for line, prop in zip(lines, properties):
        match = re.fullmatch(r'(?:\[[^\]]+\]\s*)*(\w+)\s*\("(?:\\.|[^"\\])*",\s*(Color|Vector|Float|Range\([^)]*\)|2D)\)\s*=\s*(.+)', line)
        assert match and match[1] == prop['m_Name'], (name, line)
        kind = prop['m_Type']; values = [prop['m_DefValue[' + str(i) + ']'] for i in range(4)]
        if kind == 4: continue
        if kind in (0, 1): expected = values; actual = re.findall(NUMBER, match[3])
        else: expected = [values[0]]; actual = re.findall(NUMBER, match[3])
        assert len(actual) == len(expected) and all(bits(a) == bits(e) for a, e in zip(actual, expected)), (name, prop['m_Name'], 'default bits')
        if kind == 3:
            limits = re.findall(NUMBER, match[2]); assert len(limits) == 2 and all(bits(a) == bits(e) for a, e in zip(limits, values[1:3])), (name, prop['m_Name'], 'range bits')


def regressions():
    fixture = json.loads((ROOT / 'LiveStageSourceShaderNumberFixture.json').read_text(encoding='utf-8'))
    for row in fixture['literals']: assert fixed_number(row['input']) == row['expected'], row
    sample = 'Shader "test" { Properties {\n' + fixture['propertyBlock'] + '} SubShader { Pass { HLSLPROGRAM\nfloat x = 1e-6;\nENDHLSL } } }'
    repaired, edits = repair_properties(sample); assert len(edits) == 5
    assert 'float x = 1e-6;' in repaired
    for literal in fixture['preservedStrings']: assert literal in repaired
    for hex_bits in fixture['binary32Bits']:
        raw = bytes.fromhex(hex_bits)[::-1]; value = struct.unpack('<f', raw)[0]
        token = format(value, '.9g'); result = fixed_number(token); assert struct.pack('<f', float(result)) == raw
    return {'fixtureCases': len(fixture['literals']), 'propertyTokenCases': len(edits), 'binary32EdgeCases': len(fixture['binary32Bits']), 'passHlslAndStringsPreserved': True}


def main():
    parser=argparse.ArgumentParser();parser.add_argument('project',type=pathlib.Path);parser.add_argument('stage_work',type=pathlib.Path);parser.add_argument('character_work',type=pathlib.Path);parser.add_argument('--apply',action='store_true');args=parser.parse_args()
    print('MEMORY',guard.memory_guard(32*1024*1024),flush=True)
    regression=regressions()
    ledgers={}
    for work in (args.stage_work,args.character_work):
        for filename in ('source-ledger.json','owned-files-sha256.json'):
            path=work/filename
            if path.exists():ledgers[path]=json.loads(path.read_text(encoding='utf-8'))
    assets=args.project/'Assets/Resources'
    families={'stage':sorted((assets/'LiveStageShaders').glob('*.shader')),'character':sorted((assets/'LiveModelShaders').glob('*.shader')),'beam':[assets/'RenderPipeline'/name for name in ('NativeStageBeamLight.shader','NativeStageBeamLightCutoff.shader','NativeStageBeamLightFadeout.shader')]}
    assert len(families['stage'])==64 and len(families['character'])==125 and all(p.is_file() for p in families['beam'])
    report={'regression':regression,'groups':{},'changes':[],'applied':args.apply,'nativeBitsUnchanged':True,'passHlslMetaUnchanged':True,'nativeBundleSha256':guard.BUNDLE_SHA}
    plans=[];untouched={};native_checks=0
    for group,paths in families.items():
        affected=tokens=lines=0
        for index,path in enumerate(paths):
            if index%16==0:guard.memory_guard()
            before=path.read_bytes();text=before.decode('utf-8');after_text,edits=repair_properties(text);after=after_text.encode('utf-8');key=str(path.resolve())
            for ledger in ledgers.values():
                if key in ledger:assert ledger[key]==sha(before),('Concurrent edit; refuse repair',path)
            if group in ('stage','character'):
                work=args.stage_work if group=='stage' else args.character_work
                port=work/(path.stem+'.port.json');assert port.stat().st_size<1024*1024
                data=json.loads(port.read_text(encoding='utf-8'));native_property_bits(after_text,data['properties'],data['name']);native_checks+=len(data['properties'])
            meta=path.with_suffix('.shader.meta');assert meta.exists();untouched[str(meta)]=guard.sha(meta)
            include=path.with_suffix('.hlsl')
            if include.exists():untouched[str(include)]=guard.sha(include)
            if edits:
                affected+=1;tokens+=len(edits);lines+=len({e['line'] for e in edits});plans.append((path,before,after))
                report['changes'].append({'path':key,'group':group,'sha256Before':sha(before),'sha256After':sha(after),'edits':edits})
        report['groups'][group]={'filesScanned':len(paths),'filesChanged':affected,'numericTokensChanged':tokens,'propertyLinesChanged':lines,'exponentTokensAfter':0}
    report['nativePropertyRecordsBitChecked']=native_checks
    report['newEmitterBitRoundtripVerified']=True
    if args.apply:
        backup=args.stage_work/'shaderlab-number-repair-backup';assert not backup.exists(),'One-shot repair requires a new backup directory';backup.mkdir()
        for index,(path,before,after) in enumerate(plans):
            guard.memory_guard()
            (backup/(str(index)+'.shader.bytes')).write_bytes(before)
            path.write_bytes(after)
            key=str(path.resolve())
            for ledger in ledgers.values():
                if key in ledger:ledger[key]=sha(after)
        for path,ledger in ledgers.items():path.write_text(json.dumps(ledger,indent=2),encoding='utf-8')
        report['backupDirectory']=str(backup)
    for path,checksum in untouched.items():assert guard.sha(pathlib.Path(path))==checksum,('HLSL/meta changed',path)
    report['untouchedHlslMetaHashes']=untouched
    report['memoryAtEnd']=guard.memory_guard()
    report_path=args.stage_work/('shaderlab-number-repair.json' if args.apply else 'shaderlab-number-audit.json')
    report_path.write_text(json.dumps(report,indent=2),encoding='utf-8')
    print(json.dumps({'groups':report['groups'],'nativePropertyRecordsBitChecked':native_checks,'regression':regression,'report':str(report_path)},indent=2),flush=True)


if __name__=='__main__':main()
