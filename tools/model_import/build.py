"""Offline build of the private UmaViewer model readers. No package feeds or external project references."""
import argparse
import os
from pathlib import Path
import shutil
import subprocess

ROOT = Path(__file__).resolve().parent
LOCAL = ROOT / '.local'
PROJECTS = ('StarRail', 'SilverPalace', 'WuWa')


def build(sdk, projects):
    env = dict(os.environ, DOTNET_CLI_HOME=str(LOCAL / 'cli'), DOTNET_SKIP_FIRST_TIME_EXPERIENCE='1',
               DOTNET_CLI_TELEMETRY_OPTOUT='1', DOTNET_CLI_WORKLOAD_UPDATE_NOTIFY_DISABLE='1',
               DOTNET_NOLOGO='1', NUGET_PACKAGES=str(LOCAL / 'packages'))
    feeds = LOCAL / 'empty'
    feeds.mkdir(parents=True, exist_ok=True)
    for project in projects:
        deps = LOCAL / project
        if not deps.is_dir():
            raise FileNotFoundError('Missing private dependencies: ' + project)
        dest = LOCAL / 'readers' / project
        command = [str(sdk), 'build', str(ROOT / project / (project+'.csproj')), '-c', 'Release', '--output', str(dest),
                   '--source', str(feeds), '-p:NuGetAudit=false', '-p:UseAppHost=false', '-p:UseSharedCompilation=false',
                   '-p:DebugType=None', '--nologo', '--disable-build-servers']
        subprocess.run(command, cwd=ROOT, env=env, check=True)
        for dll in deps.glob('*.dll'):
            if dll.name.startswith('UmaViewer.Import.') or dll.is_symlink():
                raise ValueError('Invalid library: ' + dll.name)
            shutil.copy2(dll, dest / dll.name)
        if not (dest / ('UmaViewer.Import.' + project + '.dll')).is_file():
            raise RuntimeError('Missing reader: ' + project)


if __name__ == '__main__':
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--dotnet', type=Path, required=True, help='Installed .NET 10 SDK host')
    parser.add_argument('projects', nargs='*', metavar='PROJECT')
    args = parser.parse_args()
    if not set(args.projects).issubset(PROJECTS):
        parser.error('Projects: ' + ', '.join(PROJECTS))
    build(args.dotnet.resolve(strict=True), args.projects or PROJECTS)
