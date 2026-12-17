"""Prepare a private three-slot 1083 lineup from the supplied local exports, never the open Editor."""
import argparse
import hashlib
import json
import os
from pathlib import Path
import runpy
import shutil
import sqlite3
import struct
import subprocess
import sys
import time

HERE = Path(__file__).resolve().parent
PROJECT = HERE.parents[1]
PARTS = PROJECT / 'Assets/Scripts/umamusume/Gallop/Live'
PRIVATE = Path('Assets/ExternalModels/Live1083')
RESOURCES = Path('Assets/Resources/UmaViewerExternal')


def digest(path):
    with path.open('rb') as stream:
        return hashlib.file_digest(stream, 'sha256').hexdigest()


def safe_source(base, relative):
    path = base / relative
    if not path.resolve(strict=True).is_relative_to(base) or not path.is_file() or path.is_symlink():
        raise ValueError(f'Expected a regular local input: {path}')
    return path


def sekai_assets(file, assets):
    # The supplied GLB is the texture companion of the same FBX. Never load external URIs.
    with file.open('rb') as f:
        magic, version, length, size, kind = struct.unpack('<4s4I', f.read(20))
        if (magic, version, length, kind) != (b'glTF', 2, file.stat().st_size, 0x4E4F534A) or size > 8*2**20:
            raise ValueError('Expected a local GLB 2 scene')
        scene = json.loads(f.read(size))
        n, kind = struct.unpack('<II', f.read(8))
        if n > 96*2**20 or kind != 0x004E4942 or f.tell()+n != length:
            raise ValueError('Invalid GLB binary chunk')
        buf = f.read(n)
    if scene['nodes'][scene['scenes'][scene['scene']]['nodes'][0]]['name'] != 'Dancer_21_0':
        raise ValueError('Wrong Project Sekai dancer; expected the supplied character 21 export')
    for i, image in enumerate(scene['images']):
        view = scene['bufferViews'][image['bufferView']]
        start = view.get('byteOffset', 0)
        end = start + view['byteLength']
        if view['buffer'] != 0 or not 0 <= start < end <= n or not buf.startswith(b'\x89PNG\r\n\x1a\n', start):
            raise ValueError('Invalid embedded PNG')
        (assets/f'sekai-{i}.png').write_bytes(buf[start:end])
    face = next((m for m in scene['meshes'] if m['name']=='Face'),None)
    if face is None:
        if len(scene['images'])!=5:
            raise ValueError('Unrecognized split Sekai export')
        return
    names = face['extras']['targetNames']
    if not all('BS_mouth.mouth_'+v in names for v in 'aiueo') or 'BS_eye.eye_close' not in names:
        raise ValueError('Unified Sekai face has no complete vowel and blink set')
    def texture(index):
        if index is None:
            return -1
        if type(index) is not int or not 0<=index<len(scene['textures']):
            raise ValueError('Bad material texture index')
        image = scene['textures'][index]['source']
        if type(image) is not int or not 0<=image<len(scene['images']):
            raise ValueError('Bad material image')
        return image
    rows=[]
    for mesh in scene['meshes']:
        for slot,primitive in enumerate(mesh['primitives']):
            mat=scene['materials'][primitive['material']]
            props=mat['extras']
            maps=props['sekaiMaps']
            colors=props['skinColors']
            if props['useFaceSdf'] and ('TEXCOORD_1' not in primitive['attributes'] or 'faceShadowTex' not in maps):
                raise ValueError('Missing face light map or secondary UVs')
            rows.append(dict(mesh=mesh['name'],slot=slot,name=mat['name'],
                             diffuse=texture(mat['pbrMetallicRoughness']['baseColorTexture']['index']),
                             shade=texture(maps.get('shadowTex')),value=texture(maps.get('valueTex')),
                             sdf=texture(maps.get('faceShadowTex')) if props['useFaceSdf'] else -1,
                             cutoff=mat.get('alphaCutoff',.5) if mat.get('alphaMode')=='MASK' else 0,
                             shadows=not (props['shadowOff'] or props['isEye'] or props['isEyeHighlight']),
                             skin=colors['default'],shadow1=colors['shadow1'],shadow2=colors['shadow2']))
    (assets/'sekai.json').write_text(json.dumps(dict(materials=rows,shapes=names),allow_nan=False),encoding='utf-8')


def prepare(root, project):
    assets = project / PRIVATE
    assets.mkdir(parents=True)
    (project/'Assets/Editor').mkdir()
    (project/'ProjectSettings').mkdir()
    (project/'Packages').mkdir()
    sources = {}
    def source(relative):
        p = safe_source(root, relative)
        sources[p] = digest(p)
        return p
    def copy(path, dest):
        sources[path] = digest(path)
        shutil.copyfile(path, dest)
        if digest(dest) != sources[path]:
            raise ValueError('Input changed while staging: '+str(path))
    copy(PROJECT/'ProjectSettings/ProjectVersion.txt', project/'ProjectSettings/ProjectVersion.txt')
    for name in ['OfflineAvatarPose.cs', 'OfflineLiveVisual.cs', 'LiveActiveOutfitOwner.cs', 'LiveNativeReflectionMaterialState.cs']:
        copy(PARTS/name, project/'Assets'/name)
    copy(HERE/'offline_rig/FixtureHost.cs.txt', project/'Assets/FixtureHost.cs')
    copy(PROJECT/'Assets/Editor/OfflineLiveImporter.cs', project/'Assets/Editor/OfflineLiveImporter.cs')
    copy(HERE/'offline_rig/Lineup1083.cs.txt', project/'Assets/Editor/Lineup1083.cs')
    modules = {f'com.unity.modules.{name}': '1.0.0' for name in ['animation', 'assetbundle', 'imageconversion', 'jsonserialize']}
    (project/'Packages/manifest.json').write_text(json.dumps({'dependencies': modules}))
    ellen = Path('ZZZ_Models/Ellen_Joe')
    copy(source(ellen/'Avatar_Female_Size02_Ellen_Model.fbx'), assets/'Ellen.fbx')
    for part in ('Body_1', 'Body_2', 'Face', 'Eye'):
        mat = json.loads(source(ellen/'Materials'/f'MAT_Ellen_{part}.json').read_text('utf-8-sig'))
        tex = mat['m_SavedProperties']['m_TexEnvs']['_MainTex']['m_Texture']['Name']
        if not tex or not tex.replace('_','').isalnum():
            raise ValueError('Invalid material texture name')
        copy(source(ellen/(tex+'.png')), assets/('Ellen_'+part+'.png'))
    sekai = Path('ProSek/decoded/exports')
    copy(source(sekai/'dancer_0001.fbx'), assets/'Miku.fbx')
    sekai_assets(source(sekai/'dancer_0001.glb'),assets)
    if (assets/'sekai.json').exists():
        shader=PROJECT/'Assets/Resources/OfflineSekai.shader'
        copy(shader,assets/shader.name)
        copy(shader.with_suffix('.shader.meta'),assets/'OfflineSekai.shader.meta')
    db = safe_source(root, 'Aidoru/viewer/Data/master/master.sqlite')
    with sqlite3.connect(db.as_uri()+'?mode=ro&immutable=1', uri=True) as con:
        row = con.execute('SELECT name,model_height_id,model_weight_id,model_bust_id,model_skin_id FROM chara_data WHERE chara_id=?',(234,)).fetchone()
    if not row or row[0] != '\u672c\u7530\u672a\u592e':
        raise ValueError('Mio Honda not identified in the supplied CGSS master')
    _, height, weight, bust, skin = row
    body = f'body0001_{height}_{weight}_{bust}'
    tex = f'body0001_{height}_{bust}_{skin}'
    bundles = Path('Aidoru/work/assets/every')
    request = {}
    for k, stem in [('head','3d_chara_head_0234_hq'),('headTextures','3d_tx_head0234_col000_hq'),('body','3d_md_'+body+'_hq')]:
        path = source(bundles/(stem+'.unity3d'))
        with path.open('rb') as file:
            if file.read(8) != b'UnityFS\0' or path.stat().st_size > 64*2**20:
                raise ValueError('Expected a bounded, already-unpacked UnityFS input')
        request[k] = path.as_posix()
    for label, stem in [('MioBody',tex), ('MioHead','chr0234')]:
        for role in (['hq','multi','spec','cheek_A','cheek_C'] if label=='MioHead' else ['hq','multi','spec']):
            copy(source(f'Aidoru/work/export/textures/tx_{stem}_{role}.png'), assets/f'{label}_{role}.png')
    for name in ('CGSSOpaque.shader','CGSSCheek.shader'):
        copy(source('Aidoru/viewer/CGSSViewer/Assets/Resources/'+name), assets/name)
    (project/'inputs.json').write_text(json.dumps(request), encoding='utf-8')
    return sources


def launch(parser, performance=None):
    parser.add_argument('workspace', type=Path)
    parser.add_argument('output', type=Path)
    parser.add_argument('--wait', type=int, default=120)
    args = parser.parse_args()
    if not sys.flags.isolated or not sys.dont_write_bytecode or os.name!='nt' or os.getenv('UNITY_MCP_ALLOW_BATCH'):
        parser.error('Use Windows python -I -B without batch MCP opt-in')
    root = args.workspace.resolve(strict=True)
    out = args.output.resolve()
    if out.exists() or not out.is_relative_to((root/'_work').resolve()) or out.is_relative_to(PROJECT) or not 0<=args.wait<=600:
        parser.error('Use a fresh persistent output under _work outside the checkout, and a wait of 0-600 seconds')
    version = (PROJECT/'ProjectSettings/ProjectVersion.txt').read_text().splitlines()[0].split()[-1]
    editor = Path('C:/Program Files/Unity/Hub/Editor')/version/'Editor/Unity.exe'
    if not editor.is_file() or shutil.disk_usage(root).free < 6*2**30:
        parser.error('Matching Unity editor and 6 GiB free disk required')
    memory = runpy.run_path(str(HERE/'check_offline_pose.py'))['memory_mib']
    deadline = time.monotonic() + args.wait
    # The 1083 render also needs the stage, six motion clips and a video encoder.
    required = 4608 if performance else 3072
    while min(memory()) < max(3700,required) and time.monotonic() < deadline:
        time.sleep(2)
    if min(memory()) < required:
        parser.error('Not enough physical/commit memory to start Unity: '+str(memory()))
    out.mkdir(parents=True)
    project = out/'Project'
    sources = prepare(root, project)
    method = 'Lineup1083.Build'
    if performance:
        performance.prepare_song(args, project, sources)
        method = 'Performance1083.Build'
    command = [str(editor),'-batchmode','-force-d3d11','-projectPath',str(project),'-executeMethod',method,'-quit','-logFile',str(out/'Editor.log')]
    if performance:
        command.extend(['-job-worker-count','2'])
    (out/'command.json').write_text(json.dumps({'argv':command,'sha256':{str(k):v for k,v in sources.items()}},indent=2))
    minimum = memory()
    if min(minimum)<max(3072,required-256) or (project/'Config.json').exists():
        raise RuntimeError('Isolation or memory preflight failed')
    job = subprocess.Popen(command, cwd=project, stdin=subprocess.DEVNULL, stdout=subprocess.DEVNULL, stderr=subprocess.DEVNULL)
    print('Private Unity preview PID', job.pid, 'headroom MiB',minimum, flush=True)
    deadline = time.monotonic() + (1800 if performance else 360)
    stop = None
    while job.poll() is None:
        minimum = list(map(min, minimum, memory()))
        if min(minimum)<2048 or time.monotonic()>deadline:
            stop = '2 GiB floor' if min(minimum)<2048 else 'timeout'
            if job.poll() is None:
                job.terminate()
            job.wait(timeout=25)
            break
        time.sleep(.75)
    changed = [str(p) for p,h in sources.items() if not p.is_file() or digest(p)!=h]
    log = (out/'Editor.log').read_text(encoding='utf-8-sig',errors='replace') if (out/'Editor.log').exists() else ''
    errors = [line[:340] for line in log.splitlines() if 'error CS' in line or 'Exception:' in line or 'Shader error' in line]
    ok = not job.returncode and not stop and not changed and not errors and (out/'lineup.png').is_file() and (out/'lineup.json').is_file()
    result = {'passed':bool(ok), 'editorExit':job.returncode,'minimumFreeMiB':minimum,'stop':stop,'changedInputs':changed,'errors':errors[:10]}
    (out/'result.json').write_text(json.dumps(result,indent=2))
    print(result)
    print('\n'.join(s[:300] for s in log.splitlines() if s.startswith('[1083]'))[:2200])
    if not ok:
        return 1
    if performance:
        performance.finish(args, out)
    return 0


if __name__=='__main__':
    sys.exit(launch(argparse.ArgumentParser(description=__doc__)))
