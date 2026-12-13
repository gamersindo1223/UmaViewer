"""Test generated rigs in a fresh Unity project, never in the open viewer."""
import argparse
import csv
import ctypes
import hashlib
import json
import math
import os
from pathlib import Path
import re
import shutil
import subprocess
import sys
import time


PROJECT = Path(__file__).resolve().parents[2]
POSE = PROJECT / 'Assets/Scripts/umamusume/Gallop/Live/OfflineAvatarPose.cs'
TESTS = PROJECT / 'Assets/Tests/Editor/OfflineAvatarPoseTests.cs'


def sha(path):
    return hashlib.sha256(path.read_bytes()).hexdigest()


def memory_mib():
    class Status(ctypes.Structure):
        _fields_ = [('size', ctypes.c_uint32), ('load', ctypes.c_uint32)] + [
            (name, ctypes.c_uint64) for name in ('total', 'physical', 'totalCommit', 'commit',
                                                 'virtualTotal', 'virtualFree', 'extra')]
    status = Status()
    status.size = ctypes.sizeof(status)
    if not ctypes.windll.kernel32.GlobalMemoryStatusEx(ctypes.byref(status)):
        raise ctypes.WinError()
    return [status.physical // 2**20, status.commit // 2**20]


def verify_play(project, messages):
    path = project / 'split-frames.csv'
    cleanup = project / 'play-cleanup.txt'
    failure = project / 'play-failure.txt'
    if failure.exists():
        return {'passed': False, 'error': failure.read_text('utf-8-sig')[:800]}
    if not path.is_file() or not cleanup.is_file() or cleanup.read_text('utf-8-sig') != 'PASS':
        return {'passed': False, 'error': 'Missing frame observations or clean return to EditMode'}
    rows = list(csv.DictReader(path.read_text('utf-8-sig').splitlines()))
    # slot -> failure, injection frame, source motion rate
    cases = {2: ('disabledSkin', 30, .19), 3: ('lostMesh', 35, .13), 4: ('lostWrist', 45, .11)}
    if len(rows) != 55 * len(cases):
        return {'passed': False, 'error': 'Expected all three observations on each of 55 frames'}
    results = {}
    for column, (slot, (fault, stop, rate)) in enumerate(cases.items()):
        counts = {'visible': 0, 'hidden': 0, 'restored': 0}
        heights, errors, separations = [], [], []
        for frame, row in enumerate(rows[column::len(cases)], 1):
            visible = frame < stop and not 12 <= frame < 16
            restored = frame >= stop
            # Destroy is deferred until the end of the injection frame. Retain real
            # component and mesh readings on that frame and require absence afterwards.
            expected = {'frame': frame, 'slot': slot, 'outfit': int(slot == 2 and 22 <= frame < 27),
                        'replacementActive': visible, 'nativeGateOpen': restored,
                        'skinEnabled': frame < stop or (frame == stop and slot != 2),
                        'meshBound': frame < stop or (frame == stop and slot != 3),
                        'wristPresent': slot != 4 or not restored,
                        'faceSkinActive': slot == 4 and visible}
            for name, value in expected.items():
                if row.get(name) != str(value):
                    return {'passed': False, 'error': f'Slot {slot} frame {frame}: {name} expected {value}, got {row.get(name)}'}
            counts['visible' if visible else 'restored' if restored else 'hidden'] += 1
            if not visible:
                continue
            try:
                hip = float(row['hipY'])
                if slot == 4:
                    separation = float(row['headSeparation'])
                    if not 0 <= separation < .00001:
                        return {'passed': False, 'error': f'Head separated at frame {frame}'}
                    separations.append(separation)
                sample = [abs(hip - .17 * math.sin(frame * rate)), abs(float(row['waistY']) - hip - 1),
                          float(row['bodyError']), float(row['faceError'])]
            except (KeyError, TypeError, ValueError):
                return {'passed': False, 'error': f'Malformed pose at slot {slot} frame {frame}'}
            if not all(math.isfinite(v) and 0 <= v < limit for v, limit in zip(sample, (.0005, .0005, .1, .1))):
                return {'passed': False, 'error': f'Invalid pose at slot {slot} frame {frame}'}
            heights.append(hip)
            errors.append(sample)
        results[fault] = {'slot': slot, 'faultFrame': stop, **counts, 'hipSpan': max(heights) - min(heights),
                          'maxErrors': dict(zip(('hip', 'torso', 'bodyDegrees', 'faceDegrees'), map(max, zip(*errors))))}
        if slot == 4:
            results[fault]['joinedHeadSamples'] = len(separations)
            results[fault]['maxHeadSeparation'] = max(separations)
    prefix = 'Offline model removed; native rendering restored. '
    warnings = {'geometry': messages.count(prefix + 'No enabled skinned renderer retains triangle geometry.'),
                'joint': messages.count(prefix + 'A mapped joint was removed.')}
    passed = (warnings == {'geometry': 2, 'joint': 1} and messages.count(prefix) == 3
              and 'Offline model skipped;' not in messages)
    return {'passed': passed, 'frames': 55, 'samples': len(rows), 'cases': results,
            'fallbackWarnings': warnings, 'cleanExit': True}


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--play', action='store_true', help='Also sample the generated rig in the isolated Play session')
    parser.add_argument('output', type=Path, help='New, persistent evidence directory outside the checkout')
    parser.add_argument('--editor', type=Path, help='Unity.exe matching ProjectVersion.txt')
    args = parser.parse_args()
    if sys.platform != 'win32' or not sys.flags.isolated or not sys.dont_write_bytecode:
        parser.error('On Windows use python -I -B')
    version_file = PROJECT / 'ProjectSettings/ProjectVersion.txt'
    version = re.search(r'^m_EditorVersion: (\S+)', version_file.read_text('utf-8-sig'), re.M)[1]
    editor = args.editor or Path('C:/Program Files/Unity/Hub/Editor') / version / 'Editor/Unity.exe'
    out = args.output.resolve()
    if out.exists() or out.is_relative_to(PROJECT) or not out.parent.is_dir():
        parser.error('Choose a new output directory under an existing parent outside the project')
    if not editor.is_file() or os.getenv('UNITY_MCP_ALLOW_BATCH'):
        parser.error('Expected a matching Unity installation and no batch MCP opt-in')
    free = memory_mib()
    if min(free) < 3072 or shutil.disk_usage(out.parent).free < 6 * 2**30:
        parser.error('Requires 3 GiB physical and commit headroom and 6 GiB free disk before launch')

    fixtures = Path(__file__).resolve().parent / 'offline_rig'
    runtime = [POSE, POSE.with_name('LiveActiveOutfitOwner.cs'), POSE.with_name('OfflineLiveVisual.cs'),
               fixtures / 'FixtureHost.cs.txt']
    editor_files = [PROJECT / 'Assets/Editor/OfflineLiveImporter.cs', fixtures / 'RegistrationChecks.cs.txt']
    if args.play:
        runtime.append(fixtures / 'SplitRigPlay.cs.txt')
        editor_files.append(fixtures / 'SplitRigSession.cs.txt')
    sources = runtime + editor_files + [TESTS, version_file]
    hashes = {p.name: sha(p) for p in sources}
    out.mkdir()
    project = out / 'Project'
    scripts = project / 'Assets/Editor'
    scripts.mkdir(parents=True)
    (project / 'ProjectSettings').mkdir()
    (project / 'Packages').mkdir()
    shutil.copyfile(version_file, project / 'ProjectSettings/ProjectVersion.txt')
    for source in runtime + editor_files:
        target = (scripts.parent if source in runtime else scripts) / source.name.removesuffix('.txt')
        shutil.copyfile(source, target)
        if sha(target) != hashes[source.name]:
            raise RuntimeError('Fixture source changed during copy: ' + source.name)
    (project / 'offline-check.marker').write_text('Generated fixtures only', encoding='utf-8')
    (scripts / TESTS.name).write_text('#define OFFLINE_CHECK_ONLY\n' + TESTS.read_text('utf-8-sig'), encoding='utf-8')
    (project / 'Packages/manifest.json').write_text(json.dumps({'dependencies': {
        'com.unity.modules.animation': '1.0.0', 'com.unity.modules.jsonserialize': '1.0.0'}}))
    log = out / 'Editor.log'
    entry = 'SplitRigSession.Start' if args.play else 'RegistrationChecks.Batch'
    command = [str(editor.resolve()), '-batchmode', '-force-d3d11', '-projectPath', str(project),
               '-executeMethod', entry, '-logFile', str(log)]
    if not args.play:
        command.append('-quit')
    (out / 'command.json').write_text(json.dumps({'argv': command, 'sourceSha256': hashes, 'version': version}, indent=2))
    if min(memory_mib()) < 3072:
        raise RuntimeError('Memory changed during setup; no editor launched')
    job = subprocess.Popen(command, cwd=project, stdin=subprocess.DEVNULL, stdout=subprocess.DEVNULL, stderr=subprocess.DEVNULL)
    print('Isolated Unity PID', job.pid, 'entry', entry, 'initial physical/commit MiB', free, flush=True)
    start = time.monotonic()
    reason = None
    while job.poll() is None:
        free = list(map(min, free, memory_mib()))
        if min(free) < 2048 or time.monotonic() - start > 300:
            reason = '2 GiB floor' if min(free) < 2048 else 'timeout'
            # Only the process created for this disposable project is owned by this runner.
            if args.play:
                (project / 'stop.request').write_text(reason, encoding='utf-8')
                try:
                    job.wait(timeout=10)
                except subprocess.TimeoutExpired:
                    pass
            if job.poll() is None:
                job.terminate()
            job.wait(timeout=30)
            break
        time.sleep(1)
    checks = project / 'pose-checks.txt'
    lines = checks.read_text('utf-8-sig').splitlines() if checks.exists() else []
    messages = log.read_text('utf-8-sig', errors='replace') if log.exists() else ''
    errors = [line for line in messages.splitlines() if 'error CS' in line or 'Exception:' in line]
    registration = project / 'registration-checks.txt'
    registrations = registration.read_text('utf-8-sig').splitlines() if registration.exists() else []
    for generated in (project / 'pose-checks.txt', registration, project / 'play-cleanup.txt', project / 'split-frames.csv'):
        if generated.is_file():
            shutil.copyfile(generated, out / generated.name)
    unchanged = all(sha(p) == hashes[p.name] for p in sources)
    ok = (job.returncode == 0 and not reason and unchanged and not errors
          and len(lines) == len(set(lines)) == 19 and len(registrations) == len(set(registrations)) == 10)
    playback = verify_play(project, messages) if args.play else None
    if playback is not None:
        ok = ok and playback['passed']
    summary = {'passed': ok, 'scope': 'Generated rig and prefab only; no game assets, native scene or audio.',
               'exit': job.returncode, 'minimumFreeMiB': free, 'stop': reason, 'unchangedInputs': unchanged,
               'checks': lines, 'registration': registrations, 'play': playback, 'errors': errors[:8]}
    (out / 'results.json').write_text(json.dumps(summary, indent=2), encoding='utf-8')
    print(json.dumps(summary, indent=2))
    return 0 if ok else 1


if __name__ == '__main__':
    sys.exit(main())
