"""Cache only explicitly selected exact Live sound banks outside the feature and game trees."""
import argparse
import gzip
import hashlib
import json
from pathlib import Path
import re
import sys
import urllib.request

ROOT = Path(__file__).resolve().parents[2]
CACHE = ROOT.parent / 'LiveCache' / 'sound'
CDN = 'https://prd-storage-game-umamusume.akamaized.net/dl/resources/Generic'


class NoRedirect(urllib.request.HTTPRedirectHandler):
    def redirect_request(self, *args):
        return None


def fetch(entry, native):
    name, key, size = (entry[k] for k in ('n', 'h', 'l'))
    if not re.fullmatch('[A-Z2-7]{32}', key) or not 4 <= size <= 128 << 20:
        raise ValueError('Invalid manifest record: ' + name)
    file = CACHE / key[:2] / key
    installed = native / 'dat' / key[:2] / key
    magic = b'@UTF' if name.endswith('.acb') else b'AFS2'
    if installed.is_file() or file.is_file():
        source = installed if installed.is_file() else file
        with source.open('rb') as f:
            if source.stat().st_size != size or f.read(4) != magic:
                raise ValueError('Existing bank does not match; left unchanged: ' + name)
        return source
    if file.resolve() != file:
        raise ValueError('Unexpected cache link')
    opener = urllib.request.build_opener(NoRedirect())
    with opener.open(f'{CDN}/{key[:2]}/{key}', timeout=45) as response:
        payload = response.read(size + 1)
        if response.status != 200 or len(payload) != size or not payload.startswith(magic):
            raise ValueError('Unexpected CDN bank or size: ' + name)
    file.parent.mkdir(parents=True, exist_ok=True)
    pending = file.with_suffix('.part')
    with pending.open('xb') as f:
        f.write(payload)
    if file.exists() or pending.read_bytes() != payload:
        raise ValueError('Cache publication failed: ' + name)
    pending.rename(file)
    return file


if __name__ == '__main__':
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('index', type=Path)
    parser.add_argument('music', type=int)
    parser.add_argument('banks', nargs='+', help='Exact suffixes from the resolved plan, e.g. oke_02.acb')
    args = parser.parse_args()
    if not sys.flags.isolated or not (ROOT/'.git').is_file() or not 0 < args.music < 100000:
        parser.error('Use python -I in the feature worktree with a positive song ID')
    if any(not re.fullmatch(r'(?:oke|chara_\d{4})_\d{2}\.(?:acb|awb)', bank) for bank in args.banks):
        parser.error('Use exact backing or vocal suffixes')
    native = Path(json.loads((ROOT/'Config.json').read_text('utf-8-sig'))['MainPath']).resolve(strict=True)
    if CACHE.resolve().is_relative_to(native) or CACHE.resolve() != CACHE:
        parser.error('Cache must be outside native data')
    prefix = f'sound/l/{args.music:04}/snd_bgm_live_{args.music:04}_'
    with gzip.open(args.index, 'rt', encoding='utf-8') as f:
        rows = [r for r in json.load(f) if r['n'].startswith(prefix)]
    for bank in args.banks:
        entry, = [r for r in rows if r['n'] == prefix + bank]
        source = fetch(entry, native)
        with source.open('rb') as f:
            print(bank, source.stat().st_size, hashlib.file_digest(f, 'sha256').hexdigest()[:16], flush=True)
