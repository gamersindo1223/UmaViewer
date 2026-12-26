"""Run EditMode (including Play transitions and GPU checks) in a fresh local Windows project."""
import argparse
from contextlib import ExitStack
import json
import os
from pathlib import Path
import runpy
import shutil
import subprocess
import sys
import time
import xml.etree.ElementTree as ET

import psutil

ROOT = Path(__file__).resolve().parents[2]
helper = runpy.run_path(str(ROOT / 'tools/fidelity/rehearse_live.py'))
memory = helper['memory']
digest = helper['digest']


def idle():
    for p in psutil.process_iter(['name']):
        if (p.info['name'] or '').lower() in ('unity.exe', 'umaviewer.exe'):
            return False
    a, b = memory()
    return a >= 3072 and b >= 4096


def reserve():
    print('Waiting for idle Editor and physical/commit reserve; MiB', memory(), flush=True)
    for _ in range(300):
        if idle():
            return
        time.sleep(2)
    sys.exit('Editor busy or insufficient memory')


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('output', type=Path)
    parser.add_argument('--protect', action='append', type=Path, required=True, help='additional existing Config file to lock')
    parser.add_argument('--filter', help='optional Unity testFilter; default: whole assembly')
    args = parser.parse_args()
    out = args.output.resolve()
    version = (ROOT / 'ProjectSettings/ProjectVersion.txt').read_text().splitlines()[0].split()[-1]
    editor = Path('C:/Program Files/Unity/Hub/Editor') / version / 'Editor/Unity.exe'
    if not sys.flags.isolated or not editor.is_file() or os.getenv('UNITY_MCP_ALLOW_BATCH'):
        parser.error('Require python -I, matching Unity Editor and no batch MCP opt-in')
    if out.is_relative_to(ROOT) or not out.parent.is_dir() or out.exists() or shutil.disk_usage(out.parent).free < 6 << 30:
        parser.error('Use a fresh output outside the checkout with 6 GiB free')
    reserve()
    if any((ROOT / p).exists() for p in ('Temp/UnityLockfile', 'Assets/Tests/Editor/_TempStillTest',
                                        'Assets/Resources/UmaViewerExternal', 'Assets/ExternalModels')):
        sys.exit('Expected a closed checkout without private or pre-existing test assets')
    with ExitStack() as stack:
        config = ROOT / 'Config.json'
        for path in [config, *args.protect]:
            helper['lock'](stack, path.resolve(strict=True))
        native = Path(json.loads(config.read_text('utf-8-sig'))['MainPath']).resolve(strict=True)
        db = [native / 'master/master.mdb', native / 'meta']
        for path in db:
            helper['lock'](stack, path)
        files = [config, *args.protect, *db, ROOT / 'Assets/Scenes/Version2.unity']
        before = [digest(p) for p in files]
        project = out / 'Editor'
        project.mkdir(parents=True)
        skip = shutil.ignore_patterns('cri_auth', 'cri_auth.meta', 'sound_proj.acf', 'sound_proj.acf.meta', 'Config.json')
        for directory in ('Assets', 'Packages', 'ProjectSettings', 'Library/PackageCache'):
            def exclude(path, names):
                for name in names:
                    item = Path(path) / name
                    if item.is_symlink() or item.is_junction():
                        raise ValueError('Linked project input: ' + name)
                return skip(path, names)
            shutil.copytree(ROOT / directory, project / directory, ignore=exclude)
        sources = [p.relative_to(ROOT) for p in (ROOT / 'Assets').rglob('*.cs')]
        frozen = {p: digest(ROOT / p) for p in sources}
        if any(digest(project / p) != value for p, value in frozen.items()):
            sys.exit('Source changed during snapshot')
        log, xml = out / 'Unity.log', out / 'tests.xml'
        cmd = [editor, '-batchmode', '-force-d3d11', '-projectPath', project, '-runTests', '-testPlatform', 'EditMode',
               '-assemblyNames', 'UmaViewer.Fidelity.Editor.Tests', '-testResults', xml, '-logFile', log,
               '-job-worker-count', '1', '-shaderCompilerSingleThreaded']
        if args.filter:
            cmd += ['-testFilter', args.filter]
        env = dict(os.environ, DOTNET_PROCESSOR_COUNT='2', DOTNET_gcServer='0', DOTNET_GCConserveMemory='9',
                   UMA_NATIVE_PERSISTENT=str(native), UMAVIEWER_NATIVE_PERSISTENT_PATH=str(native),
                   UMAVIEWER_TEST_CONFIG=str(config))
        shaders = Path('D:/il2cppdumper/_dump_oct/shaders/shader_dec.bundle')
        if shaders.is_file():
            for key in ('UMA_NATIVE_SHADER_BUNDLE', 'UMAVIEWER_NATIVE_SHADER_BUNDLE', 'UMAVIEWER_NATIVE_POST_SHADER_BUNDLE'):
                env.setdefault(key, str(shaders))
        reserve()
        try:
            with subprocess.Popen(cmd, cwd=project, env=env) as proc:
                print('Isolated Editor', proc.pid, len(sources), 'C# sources', memory(), flush=True)
                start = time.monotonic()
                while proc.poll() is None:
                    if min(memory()) < 512 or time.monotonic() - start > 1500 or shutil.disk_usage(out).free < 1 << 30:
                        proc.terminate()
                        sys.exit('Stopped isolated Editor: deadline or emergency reserve')
                    time.sleep(.5)
        finally:
            if before != [digest(p) for p in files] or any(digest(project / p) != value for p, value in frozen.items()):
                raise RuntimeError('Protected input changed')
            print('Protected inputs and frozen test sources unchanged', flush=True)
        if not xml.exists():
            sys.exit('No result XML; check Unity.log')
        compiled = set()
        for rsp in (project / 'Library/Bee/artifacts').glob('*aE.dag/*.rsp'):
            for line in rsp.read_text('utf-8-sig', errors='replace').splitlines():
                if line.startswith('"Assets/') and line.endswith('.cs"'):
                    compiled.add(Path(line[1:-1]))
        missing = set(sources) - compiled
        print('Editor C# inputs:', len(sources) - len(missing), '/', len(sources))
        result = ET.parse(xml).getroot()
        print('Editor exit', proc.returncode, {k: result.get(k) for k in ('total', 'passed', 'failed', 'skipped', 'inconclusive')})
        for case in result.iter('test-case'):
            if case.get('result') != 'Passed':
                print(case.get('result'), case.get('fullname'))
        if missing:
            sys.exit('Uncompiled Editor scripts: ' + ', '.join(map(str, sorted(missing))))
        if proc.returncode or not int(result.get('passed', 0)) or result.get('failed') != '0':
            sys.exit(1)


if __name__ == '__main__':
    main()
