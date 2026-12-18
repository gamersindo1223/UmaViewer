"""Stage a private ZZZ character index from the supplied local Animator and CAB maps."""
import argparse
import json
from pathlib import Path
import re
import shutil
import xml.etree.ElementTree as ET


def stage(maps, game):
    dest = Path(__file__).resolve().parent/'.local/ZZZ'
    blocks = (game/'ZenlessZoneZero_Data/StreamingAssets/Blocks').resolve(strict=True)
    xml, cab = maps/'zzz.xml', maps/'zzz.bin'
    if dest.exists() or not dest.parent.is_dir() or dest.parent.is_junction() or dest.parent.is_symlink():
        raise ValueError('Use a fresh private ZZZ directory in the staged reader installation')
    if not 0 < xml.stat().st_size <= 64 << 20 or not 0 < cab.stat().st_size <= 512 << 20:
        raise ValueError('Unexpected map size')
    with cab.open('rb') as f:
        n = f.read(1)[0]
        if n & 128:
            n = (n & 127) | (f.read(1)[0] << 7)
        if Path(f.read(n).decode('utf8')).resolve(strict=True) != blocks:
            raise ValueError('The CAB map belongs to a different installation')
    models, companion = {}, {}
    for _, node in ET.iterparse(xml):
        name = node.findtext('Name', '')
        if not name:
            continue
        # Only primary playable rigs. Exclude companions, detachable limbs, effects and weapon animators.
        match = re.fullmatch(r'Avatar_(?:Male|Female)_Size\d+_([A-Za-z0-9]+)(?:_Model|_UI|_MainCity|_NPC)?', name)
        if match and node.findtext('Type') == 'Animator':
            path = Path(node.findtext('Source', ''))
            if not re.fullmatch(r'\d+\.blk', path.name) or path.parent != blocks or not path.is_file():
                continue
            size = path.stat().st_size
            if not name.endswith('_Model'):
                companion[name] = min(companion.get(name, (True, float('inf'), '')), (not node.findtext('Container'), size, path.name))
            elif node.findtext('Container') and (name not in models or size < models[name][0]):
                label = re.sub(r'(?<=[a-z])(?=[A-Z])', ' ', match[1])
                models[name] = (size, dict(id=name, name=label, category='character', block=path.name,
                                           pathId=int(node.findtext('PathID'))))
        node.clear()
    if not models:
        raise ValueError('No primary avatars matched installed blocks')
    for name, (_, row) in models.items():
        choices = (name[:-6]+suffix for suffix in ('', '_UI', '_MainCity', '_NPC'))
        row['companions'] = list(dict.fromkeys(companion[n][2] for n in choices if n in companion))
    dest.mkdir()
    shutil.copyfile(cab, dest/'zzz.bin')
    with (dest/'zzz.json').open('x',encoding='utf-8') as f:
        json.dump(dict(game='zzz',formatVersion=1,models=[models[n][1] for n in sorted(models)]), f)
    print(len(models), 'primary avatar candidates')


if __name__ == '__main__':
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('maps',type=Path)
    parser.add_argument('game',type=Path)
    args = parser.parse_args()
    stage(args.maps.resolve(strict=True),args.game.resolve(strict=True))
