"""Package a fresh Windows development player and an auto-flushing console launcher."""
from pathlib import Path
import hashlib
import os
import re
import struct
import subprocess
import sys
import zipfile

import UnityPy

here = Path(__file__).resolve().parent
player = Path(sys.argv[1]).resolve(strict=True)
output = Path(sys.argv[2]).resolve()
if output.is_relative_to(player) or output.exists():
    raise ValueError('Use a fresh output directory outside the build')
output.mkdir()
exe = (player/'UmaViewer.exe').read_bytes()
assert exe[:2] == b'MZ' and struct.unpack_from('<H', exe, struct.unpack_from('<I', exe, 60)[0]+4)[0] == 0x8664
assembly = (player/'UmaViewer_Data/Managed/umamusume.dll').read_bytes()
assert all(label.encode('utf-16le') in assembly for label in ('[Startup]', '[Preload]', '[LiveTime] Playback started', '[LiveAssets] Show ', '[Gacha] ')) and b'LogStartupFailure' in assembly
for symbol in (b'GenshinModel', b'GenshinMaterial', b'GenshinFace', b'BuildGenshinCatalog', b'PMXReader', b'BindMmd', b'BindPmx', b'PreviewAssets', b'CommitLiveSelection', b'RequireProps'):
    if symbol not in assembly:
        raise ValueError('Player missing runtime integration: ' + symbol.decode())
files = {}
for p in player.rglob('*'):
    if p.is_symlink() or p.is_junction() or not p.resolve().is_relative_to(player):
        raise ValueError('Unexpected link in build')
    rel = p.relative_to(player)
    if not p.is_file() or rel.parts[0] not in {'UnityPlayer.dll', 'UnityCrashHandler64.exe', 'WinPixEventRuntime.dll', 'UmaViewer.exe', 'UmaViewer_Data', 'MonoBleedingEdge'}:
        continue
    if 'StreamingAssets' in rel.parts and rel.as_posix() != 'UmaViewer_Data/StreamingAssets/live_bloom_config.json':
        continue
    if p.suffix.lower() in ('.pdb', '.mdb', '.log'):
        continue
    if (p.suffix.lower() in {'.pmx', '.pmd', '.gmdl', '.fbx', '.glb', '.rgba'} or
            p.name.lower() in {'config.json', 'reader.json', 'catalog.json', 'cnkeys.json', 'cri_auth', 'sound_proj.acf', 'model.json', 'skeleton.json', 'materials.json'} or
            any(x in rel.as_posix().lower() for x in ('donotship', 'umaviewerexternal', 'animestudio', 'cue4parse', 'livecache', '.local/'))):
        raise ValueError('Private or debug file in player: '+p.name)
    files[rel.as_posix()] = p
required = {'UnityPlayer.dll','UmaViewer.exe','UmaViewer_Data/Managed/umamusume.dll','UmaViewer_Data/globalgamemanagers',
            'UmaViewer_Data/level0','UmaViewer_Data/level1','MonoBleedingEdge/EmbedRuntime/mono-2.0-bdwgc.dll',
            'UmaViewer_Data/Plugins/x86_64/sqlite3.dll','UmaViewer_Data/Plugins/x86_64/sqlite3mc_x64.dll'}
assert required <= files.keys(), required - files.keys()
# A stripped URP shader still has a name in the player but no executable passes.
assets = here.parents[1]/'Assets'
sources = [*(assets/'Scripts/umamusume/Gallop/RenderPipeline').glob('*.shader'),
           *(assets/'Resources').glob('Offline*.shader')]
expected = {re.search(r'^Shader\s+"([^"]+)"', p.read_text(encoding='utf-8-sig'), re.M)[1] for p in sources}
compiled = set()
for p in files.values():
    if p.suffix != '.assets':
        continue
    for obj in UnityPy.load(str(p)).objects:
        if obj.type.name == 'Shader':
            shader = obj.read().m_ParsedForm
            if any(sub.m_Passes for sub in shader.m_SubShaders):
                compiled.add(shader.m_Name)
if not expected or expected - compiled:
    raise ValueError('Missing or stripped player shaders: ' + str(sorted(expected - compiled)))
print('Verified player shader passes:', len(expected))
launcher = output/'Run with logs.exe'
compiler = Path(os.environ['WINDIR'])/'Microsoft.NET/Framework64/v4.0.30319/csc.exe'
subprocess.run([compiler,'/nologo','/target:exe','/platform:anycpu','/optimize+','/out:'+str(launcher),here/'RunWithLogs.cs'],check=True)
files[launcher.name] = launcher
files['START-HERE.txt'] = here/'START-HERE.txt'
zip_path = output/'UmaViewer-2.1.34-Dev-LiveAssets-Windows-x64.zip'
with zipfile.ZipFile(zip_path, 'x', zipfile.ZIP_DEFLATED, compresslevel=3) as archive:
    for name, src in sorted(files.items()):
        archive.write(src, 'UmaViewer-Dev/'+name)
with zipfile.ZipFile(zip_path) as archive:
    assert len(archive.namelist()) == len(files) and archive.testzip() is None
with zip_path.open('rb') as f:
    digest = hashlib.file_digest(f, 'sha256').hexdigest()
zip_path.with_suffix('.zip.sha256').write_text(digest+'  '+zip_path.name+'\n',encoding='ascii')
print(zip_path, len(files), 'files,', zip_path.stat().st_size, 'bytes, SHA-256',digest)
