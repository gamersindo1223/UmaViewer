"""Stage a private Genshin Impact character index from the supplied local Animator and CAB maps."""
import argparse
import json
from pathlib import Path
import re
import shutil
import xml.etree.ElementTree as ET


def stage(maps, game, dest=None):
    dest = dest or (Path(__file__).resolve().parent / '.local/Genshin')
    blocks = (game / 'GenshinImpact_Data/StreamingAssets/AssetBundles/blocks').resolve(strict=True)
    xml, cab = maps / 'genshin.xml', maps / 'genshin.bin'
    if dest.exists() or not dest.parent.is_dir() or dest.parent.is_junction() or dest.parent.is_symlink():
        raise ValueError('Use a fresh private Genshin directory in the staged reader installation')
    if not 0 < xml.stat().st_size <= 128 << 20 or not 0 < cab.stat().st_size <= 512 << 20:
        raise ValueError('Unexpected map size')
    with cab.open('rb') as f:
        n = f.read(1)[0]
        if n & 128:
            n = (n & 127) | (f.read(1)[0] << 7)
        if Path(f.read(n).decode('utf8')).resolve(strict=True) != blocks:
            raise ValueError('The CAB map belongs to a different installation')
    models = {}
    for _, node in ET.iterparse(xml):
        if node.tag != 'Asset':
            continue
        name = node.findtext('Name', '')
        if not name:
            node.clear()
            continue
        # Only primary playable rigs. Exclude NPC/UI/Kanban/Manekin/weapon/effect animators.
        match = re.fullmatch(r'Avatar_(?:Boy|Girl|Lady|Male|Loli)_(?:Sword|Claymore|Pole|Bow|Catalyst)_([A-Za-z0-9]+)', name)
        if match and node.findtext('Type') == 'Animator':
            path = Path(node.findtext('Source', ''))
            try:
                rel = path.relative_to(blocks).as_posix()
            except ValueError:
                rel = ''
            if not re.fullmatch(r'\d{2}/\d+\.blk', rel) or not path.is_file():
                node.clear()
                continue
            size = path.stat().st_size
            pid = int(node.findtext('PathID'))
            has_container = bool(node.findtext('Container'))
            entry = models.get(name)
            if entry is None:
                label = re.sub(r'(?<=[a-z])(?=[A-Z])', ' ', match[1])
                entry = dict(id=name, name=label, category='character', candidates=[])
                models[name] = entry
            entry['candidates'].append((not has_container, size, rel, pid))
        node.clear()
    if not models:
        raise ValueError('No primary avatars matched installed blocks')
    rows = []
    for name in sorted(models):
        entry = models[name]
        seen = set()
        ordered = []
        for _, _, rel, pid in sorted(entry['candidates']):
            key = (rel, pid)
            if key not in seen:
                seen.add(key)
                ordered.append(dict(block=rel, pathId=pid))
        rows.append(dict(
            id=entry['id'],
            name=entry['name'],
            category='character',
            block=ordered[0]['block'],
            pathId=ordered[0]['pathId'],
            candidates=ordered,
        ))
    dest.mkdir()
    shutil.copyfile(cab, dest / 'genshin.bin')
    with (dest / 'genshin.json').open('x', encoding='utf-8') as f:
        json.dump(dict(game='genshin', formatVersion=1, models=rows), f)
    print(len(rows), 'primary avatar candidates')


if __name__ == '__main__':
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('maps', type=Path)
    parser.add_argument('game', type=Path)
    parser.add_argument('--dest', type=Path, default=None)
    args = parser.parse_args()
    stage(args.maps.resolve(strict=True), args.game.resolve(strict=True), args.dest.resolve() if args.dest else None)
