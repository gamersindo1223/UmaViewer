"""Check a protected 1083 Aria observation: native hand socket, visible prop and Live shading."""
import argparse
import json
from pathlib import Path
from statistics import median
from math import dist


def check(folder):
    def load(name):
        return json.loads((folder/name).read_bytes())
    cleanup=load('cleanup.json')
    assert cleanup['restored'] and cleanup['unchanged'] and not cleanup['memoryStopped']
    paths=load('paths.json')
    rows=[json.loads(s) for s in (folder/'aria.jsonl').read_bytes().splitlines()]
    left,right=([s.rsplit('/',1)[-1] for s in paths[key]] for key in ('native','model'))
    pairs=[(r,p) for r in rows for p in r['props'] if p['active'] and p['visible'] and p['socket']=='Hand_Attach_R' and p['asset'].endswith('pfb_chr_prop1024_00')]
    assert len(pairs)>2
    wrist=right.index('Bip001 R Hand')
    finger=right.index('Bip001 R Finger21')
    socket=left.index('Hand_Attach_R')
    native=left.index('Wrist_R')
    # Exclude transitions where the attachment is animated away from the hand.
    gripped=[(r,p) for r,p in pairs if dist(r['native'][native],r['native'][socket])<.12]
    assert len(gripped)>2
    assert all(dist(p['p'],r['native'][socket])<.001 for r,p in gripped), 'Native socket moved'
    before=[dist(p['p'],r['model'][finger]) for r,p in gripped]
    after=[dist(p['skinPosition'],r['model'][finger]) for r,p in gripped]
    print('Visible props',len(pairs),'hand samples',len(gripped),'median native/visual gap (mm)',round(1000*median(before),2),round(1000*median(after),2))
    print('Shader',sorted({r['shader'] for r in rows}),'color samples',len({tuple(r['color']) for r in rows}),'face light samples',len({tuple(r['faceLight']) for r in rows}))
    assert all(p['skinned']==['OfflineGrip'] for _,p in gripped)
    assert all(abs(dist(p['skinPosition'],r['model'][wrist])-dist(p['p'],r['native'][native]))<.001 for r,p in gripped)
    assert median(after)<.05 and median(after)<median(before)
    assert all(r['shader']=='UmaViewer/Offline/ZZZ' and r['uv']>0 and r['lightMap']>0 for r in rows)
    assert len({tuple(r['faceLight']) for r in rows})>1 and len({tuple(r['color']) for r in rows})>1
    assert any(r['visible'] and r['shot'] and (folder/f"aria-{r['frame']}.png").is_file() for r in rows)


if __name__=='__main__':
    parser=argparse.ArgumentParser(description=__doc__)
    parser.add_argument('folder',type=Path)
    check(parser.parse_args().folder)
