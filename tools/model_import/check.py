"""Smoke-test local readers against exact, non-sample characters."""
import argparse
import json
import os
from pathlib import Path
import subprocess

ROOT = Path(__file__).resolve().parents[2]
LOCAL = ROOT / 'tools/model_import/.local'
SAMPLES = {
    'zzz': ('StarRail', 'Avatar_Female_Size03_YiXuan_Model'),
    'genshin': ('StarRail', 'Avatar_Girl_Sword_Furina'),
    'honkai': ('StarRail', 'character_art_acheron_00'),
    'wuwa': ('WuWa', 'Aki_Character_Role_FemaleM_Chun_R2T1ChunMd10011_Model_R2T1ChunMd10011'),
    'silver-palace': ('SilverPalace', 'artres_charres_hero_argos_default_role_meshes_combat_sk_argosdefault_c_body01'),
}


def check(tag, output):
    project, entry = SAMPLES[tag]
    config = json.loads((ROOT/'Config.json').read_bytes())
    game = Path(config['external_game_datapath'][tag]).resolve(strict=True)
    if tag == 'zzz':
        manifest = LOCAL/'ZZZ/zzz.json'
    elif tag == 'genshin':
        manifest = LOCAL/'Genshin/genshin.json'
    else:
        assets = Path(config['external_game_assetpath'][tag]).resolve(strict=True)
        manifest = assets/'catalog.json'
    catalog = json.loads(manifest.read_bytes())
    selected, = [r for r in catalog.get('models', catalog.get('Models')) if r.get('id',r.get('Id')) == entry]
    reader = LOCAL/'readers'/project
    flags = [str(LOCAL/'dotnet/dotnet.exe'), str(reader/('UmaViewer.Import.'+project+'.dll')),
             '--game-dir', str(game), '--catalog', str(manifest), '--extract', entry, '--out', str(output)]
    if project != 'StarRail':
        flags += ['--keys', str(LOCAL/'settings'/project/'reader.json'), '--oodle', str(reader/'oodle-data-shared.dll')]
    if project == 'SilverPalace':
        flags += ['--usmap', str(LOCAL/'settings'/project/'mapping.usmap')]
        extra=LOCAL/'settings'/project/'extra.json'
        if extra.exists():
            flags += ['--settings-extra',str(extra)]
    env = dict(os.environ, DOTNET_MULTILEVEL_LOOKUP='0', DOTNET_ROOT=str(LOCAL/'dotnet'), TEMP=str(output.parent), TMP=str(output.parent))
    result = subprocess.run(flags, cwd=reader, env=env, stdout=subprocess.DEVNULL, stderr=subprocess.PIPE, timeout=240)
    if result.returncode:
        # Never emit reader configuration or third-party exception text.
        message = result.stderr.decode('utf-8','replace').splitlines()
        reason = message[-1][:125] if message and message[-1].startswith(('Expected ', 'Character export failed.', 'Silver Palace import failed', 'Could not mount', 'Invalid local reader')) else 'Reader failed'
        raise SystemExit(f'{project}: {reason} (exit {result.returncode})')
    model = json.loads((output/'model.json').read_bytes())
    assert model['id'] == entry and model['name'] == selected.get('name',selected.get('Name'))
    assert model['meshes'] and model['category'] == 'character' and model['formatVersion']==1
    assert all((output/'meshes'/f'{i}.bin').stat().st_size > 0 for i in range(len(model['meshes'])))
    bones = json.loads((output/'skeleton.json').read_bytes())['bones']
    images = list((output/'textures').glob('*.png'))
    assert bones and images and (output/'materials.json').is_file()
    print(project, model['name'], 'meshes',len(model['meshes']),'bones',len(bones),'textures',len(images),flush=True)


if __name__ == '__main__':
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('tag', choices=SAMPLES)
    parser.add_argument('output',type=Path)
    args=parser.parse_args()
    out=args.output.resolve()
    if not out.is_relative_to(ROOT.parents[1]) or out.is_relative_to(ROOT) or out.exists():
        parser.error('Use a new folder under _work outside the checkout')
    out.mkdir(parents=True)
    check(args.tag,out/args.tag)
