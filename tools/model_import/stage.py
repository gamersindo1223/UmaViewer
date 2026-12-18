"""One-time local migration. Stage only third-party libraries, runtime and private model inputs, never another app."""
import argparse
import json
from pathlib import Path
import shutil
import subprocess

ROOT = Path(__file__).resolve().parents[2]
LOCAL = ROOT / 'tools/model_import/.local'
DATA = ROOT.parent / 'UmaViewerModelData'


def copy(src, dst):
    if not src.is_file() or src.is_symlink() or src.resolve() != src.absolute():
        raise ValueError('Expected a regular input file: ' + src.name)
    dst.parent.mkdir(parents=True, exist_ok=True)
    with src.open('rb') as reader, dst.open('xb') as writer:
        shutil.copyfileobj(reader, writer)


def stage(workspace, sdk):
    if not (ROOT/'.git').is_file() or LOCAL.exists() or DATA.exists():
        raise ValueError('Use an unstaged feature worktree with new private directories')
    subprocess.run(['git','-c','safe.directory='+ROOT.as_posix(),'-C',ROOT,'check-ignore','-q','tools/model_import/.local/reader.json'],check=True)
    if not (sdk/'shared/Microsoft.NETCore.App').is_dir():
        raise ValueError('Provide the installed .NET 10 host folder')
    runtime = LOCAL / 'dotnet'
    for name in ('dotnet.exe','LICENSE.txt','ThirdPartyNotices.txt'):
        copy(sdk/name, runtime/name)
    for folder in ('host/fxr','shared/Microsoft.NETCore.App'):
        version, = (sdk/folder).glob('10.*')
        for file in version.rglob('*'):
            if file.is_file():
                copy(file, runtime/file.relative_to(sdk))
    for project, source, prefix in [('StarRail','StarRail','STARRAIL'),('SilverPalace','SilverPalace','SILVERPALACE'),('WuWa','WutheringWaves','WUWA')]:
        src = workspace/source
        deps = LOCAL/project
        data = DATA/project
        settings = dict(line.split('=',1) for line in (src/'.env').read_text('utf-8-sig').splitlines() if '=' in line and not line.startswith('#'))
        def configured(key):
            path = Path(settings[prefix+'_'+key].strip().strip('"'))
            if not path.is_absolute() or not path.exists():
                raise ValueError('Missing configured local input: ' + key)
            return path
        game = configured('GAME_DIR')
        if not game.is_dir():
            raise ValueError('Missing installation for '+project)
        bin_dir = src/'tools/extractor/bin'
        if project != 'StarRail':
            bin_dir /= 'Release/net10.0'
        for dll in [*bin_dir.glob('*.dll'),*(bin_dir/'runtimes/win-x64/native').glob('*.dll')]:
            if dll.name.endswith('Extractor.dll') or dll.name.startswith('AnimeStudio.') and dll.name not in ('AnimeStudio.dll','AnimeStudio.Ooz.dll'):
                continue
            copy(dll, deps/dll.name)
        if project == 'WuWa':
            copy(src/'cache/oodle-data-shared.dll',deps/'oodle-data-shared.dll')
        if project != 'StarRail':
            copy(configured('KEYS_JSON'),LOCAL/'settings'/project/'reader.json')
        if project == 'SilverPalace':
            copy(configured('USMAP_PATH'),LOCAL/'settings'/project/'mapping.usmap')
            extra = src/'cache/keys/silverpalace_aes_endpoint.json'
            if extra.is_file():
                copy(extra,LOCAL/'settings'/project/'extra.json')
        if project == 'StarRail':
            copy(src/'cache/shader_pathid_map.json',data/'cache/shader_pathid_map.json')
            copy(workspace/'AnimeStudio/repo/LICENSE',deps/'LICENSE.AnimeStudio')
        copy(src/'cache/catalog.json',data/'cache/catalog.json')
        for manifest in (src/'cache/re_samples').glob('*/model.json'):
            if json.loads(manifest.read_bytes()).get('category')!='character':
                continue
            for file in manifest.parent.rglob('*'):
                if file.suffix in ('.json','.bin','.png') and file.is_file():
                    copy(file,data/file.relative_to(src))
        (data/'cache/models').mkdir()
        print('Staged',project,flush=True)


if __name__=='__main__':
    parser=argparse.ArgumentParser(description=__doc__)
    parser.add_argument('workspace',type=Path)
    parser.add_argument('sdk',type=Path)
    args=parser.parse_args()
    stage(args.workspace.resolve(strict=True),args.sdk.resolve(strict=True))
