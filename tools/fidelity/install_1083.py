"""Install the private trio in an unopened feature checkout. Never replace existing models."""
import argparse
from io import BytesIO
import json
from pathlib import Path
import re
import runpy
import subprocess
import sys
import uuid

from PIL import Image

base = runpy.run_path(str(Path(__file__).with_name('prepare_1083.py')))
project, parts, local = (base[k] for k in ('PROJECT','PRIVATE','RESOURCES'))


def guid(data):
    return re.search(rb'(?m)^guid: ([a-f0-9]{32})',data)[1]


def install(source, unified=False):
    if not json.loads((source.parent/'result.json').read_text())['passed']:
        raise ValueError('Require a validated local lineup')
    if not (project/'.git').is_file():
        raise RuntimeError('Install only into a feature worktree')
    has_face = (source/parts/'sekai.json').is_file()
    face_shader = Path('OfflineSekai.shader')
    if has_face:
        for name in [face_shader,face_shader.with_suffix('.shader.meta')]:
            if (source/parts/name).read_bytes()!=(project/'Assets/Resources'/name).read_bytes():
                raise ValueError('Rebuild against the current Sekai shader and GUID')
    if unified:
        if not has_face:
            raise ValueError('Expected unified face export')
        roots = [parts.parent/'Sekai21',local/'Unified']
    else:
        if (project/'Temp/UnityLockfile').exists():
            raise RuntimeError('Close the target Editor first')
        roots = [parts.parent,local]
    targets = roots + [p.with_suffix('.meta') for p in roots]
    for path in targets:
        if (project/path).exists() or (project/path).is_symlink() or not (project/path).resolve().is_relative_to(project):
            raise FileExistsError(project/path)
    files = {}
    if unified:
        def miku(root):
            rows=json.loads((root/local/'catalog.json').read_bytes())['slots']
            row,=[r for r in rows if r['slot']==2 and r['musicId']==1083 and r['model']=='Miku']
            return row['bones']
        if miku(project)!=miku(source):
            raise ValueError('Installed skeleton paths differ; refusing to override the model')
        model=local/'Models/Miku.prefab'
        names=[parts/'Miku.fbx',*sorted((source/parts).glob('Miku_*.mat')),*sorted((source/parts).glob('sekai-*.png')),model]
        for path in names:
            dest=(roots[1] if path==model else roots[0])/path.name
            for suffix in ('','.meta'):
                files[Path(str(dest)+suffix)]=base['safe_source'](source,str(path)+suffix).read_bytes()
    for path in ([] if unified else targets):
        src = source/path
        for p in (src.rglob('*') if src.is_dir() else [src]):
            if p.is_dir():
                continue
            rel = p.relative_to(source)
            if rel.name in ('OfflineSekai.shader','OfflineSekai.shader.meta'):
                continue  # The checkout already supplies this shader GUID.
            if p.suffix not in {'.png','.fbx','.meta','.prefab','.asset','.mat','.shader','.json'}:
                raise ValueError(rel)
            files[rel] = base['safe_source'](source,rel).read_bytes()
    catalog = local/'catalog.json'
    if not unified:
        rows = json.loads(files[catalog])['slots']
        if [(r['slot'],r['model'],r['musicId']) for r in rows] != [(1,'Ellen',1083),(2,'Miku',1083),(3,'MioHonda',1083)]:
            raise ValueError('Unexpected lineup')
        for row in rows:
            row['alignLimbs'] = True
        files[catalog] = json.dumps({'slots':rows},indent=2).encode()
    shader = project/'Assets/Resources/LiveModelShaders/Gallop__3D__Chara__Toon__TSER.shader'
    toon = guid(shader.with_suffix('.shader.meta').read_bytes())
    if b'"LIGHTMODE"="UniversalForward"' not in shader.read_bytes():
        raise ValueError('Native toon pass not found')
    cgss = parts/'CGSSOpaque.shader'
    tag = b'"LightMode" = "ForwardBase"'
    if not unified:
        if files[cgss].count(tag)!=1:
            raise ValueError('Review the CGSS shader before adapting its forward pass')
        files[cgss] = files[cgss].replace(tag,b'"LightMode" = "UniversalForward"')
    for p,data in list(files.items()):
        if p.suffix=='.asset':
            # Unity's runtime skin check needs weights after the editor releases its CPU copy.
            files[p] = data.replace(b'm_IsReadable: 0',b'm_IsReadable: 1')
        if p.name.endswith(('_multi.png.meta','_cheek_A.png.meta')):
            files[p] = data.replace(b'sRGBTexture: 1',b'sRGBTexture: 0')
        if has_face and p.name.startswith('Miku_'):
            continue  # Already uses the mapped Sekai shader, not preview Unlit.
        if p.suffix!='.mat' or not p.name.startswith(('Ellen_', 'Miku_')):
            continue
        data,n = re.subn(rb'm_Shader: \{fileID: 1075[12], guid: 0+f0+, type: 0\}',
                         b'm_Shader: {fileID: 4800000, guid: '+toon+b', type: 3}',data)
        if n!=1:
            raise ValueError('Unexpected preview shader on '+p.name)
        main = re.search(rb'    - _MainTex:\s+m_Texture: [^\n]+\n[^\n]+\n[^\n]+\n',data)[0]
        # TSER samples both colors with the same UV. Never borrow a different character's atlas.
        maps = main + main.replace(b'_MainTex',b'_ToonMap')
        if b'_Cutoff:' in data:
            ref = re.search(rb'guid: (\w{32})',main)[1]
            texture, = [s.with_suffix('') for s in files if s.name.endswith('.png.meta') and guid(files[s])==ref]
            original = Image.open(BytesIO(files[texture]))
            alpha = original.getchannel('A')
            if alpha.getextrema()[0]<255:
                # TSER.hlsl DXBC 0-2 reads coverage from blue. Leave other channels at shader defaults.
                mask = parts/(p.stem+'_mask.png')
                white = Image.new('L',original.size,255)
                coverage = Image.merge('RGBA',(white,white,alpha,white))
                buf = BytesIO()
                coverage.save(buf,'PNG')
                files[mask] = buf.getvalue()
                key = uuid.uuid4().hex.encode()
                files[mask.with_suffix('.png.meta')] = files[texture.with_suffix('.png.meta')].replace(ref,key).replace(b'sRGBTexture: 1',b'sRGBTexture: 0')
                maps += main.replace(b'_MainTex',b'_TripleMaskMap').replace(ref,key)
        files[p] = data.replace(main,maps)
    known = {guid(v) for p,v in files.items() if p.suffix=='.meta'} | {toon,b'0000000000000000f000000000000000'}
    if has_face:
        known.add(guid((project/'Assets/Resources/OfflineSekai.shader.meta').read_bytes()))
    for path,data in files.items():
        if path.suffix in {'.mat','.prefab','.asset'} and set(re.findall(rb'guid: (\w{32})',data))-known:
            raise ValueError('Unresolved GUID in '+str(path))
    git = ['git','-c','safe.directory='+project.as_posix(),'-C',str(project)]
    paths = [p.as_posix() for p in files]
    ignored = subprocess.check_output([*git,'check-ignore','--',*paths],text=True).splitlines()
    if set(ignored)!=set(paths):
        raise RuntimeError('All private files must be ignored by Git')
    for p in sorted(files,key=lambda path:(path==catalog,path.suffix!='.meta',path.suffix=='.prefab')):
        dest = project/p
        dest.parent.mkdir(exist_ok=True,parents=True)
        with dest.open('xb') as f:
            f.write(files[p])
    assert all((project/p).read_bytes()==v for p,v in files.items())
    print('Installed',len(files),'ignored files; verified private references and bytes')


if __name__=='__main__':
    parser=argparse.ArgumentParser(description=__doc__)
    parser.add_argument('project',type=Path)
    parser.add_argument('--unified-miku',action='store_true',help='Install an optional unified rig beside the original model')
    args=parser.parse_args()
    if not sys.flags.isolated or not sys.dont_write_bytecode:
        parser.error('Use python -I -B')
    install(args.project.resolve(strict=True),args.unified_miku)
