"""Recheck a generated --render run and make a visual summary without launching Unity."""
import argparse
import csv
import hashlib
import json
from pathlib import Path
import runpy

from PIL import Image, ImageDraw, ImageFont


CHECKER = Path(__file__).with_name('check_offline_pose.py')
PAPER = '#111824'
INK = '#edf3fc'
MUTED = '#aebed4'
COLORS = {'body': '#48e87e', 'face': '#56e8f5', 'control': '#6595ff', 'fallback': '#ff6963'}


def review(run):
    checker = runpy.run_path(str(CHECKER))
    receipt = json.loads((run / 'results.json').read_text(encoding='utf-8-sig'))
    if not receipt['passed'] or receipt['exit'] or not receipt['unchangedInputs'] or receipt['stop']:
        raise ValueError('The original fixture did not complete successfully')
    play = checker['verify_play'](run, (run / 'Editor.log').read_text('utf-8-sig', errors='replace'))
    if not play['passed'] or play != receipt['play']:
        raise ValueError('Pose and cleanup checks differ from the recorded run')
    render = checker['verify_surfaces'](run / 'surfaces')
    if not render['passed']:
        raise ValueError(render['error'])
    rows = render.pop('measurements')
    with (run / 'pixels.csv').open(encoding='utf-8-sig', newline='') as stream:
        recorded = list(csv.DictReader(stream))
    if render != receipt['render'] or recorded != [{k: str(v) for k, v in row.items()} for row in rows]:
        raise ValueError('The pixel observations differ from the recorded run')
    return render, rows


def font(size, bold=False):
    try:
        return ImageFont.truetype('segoeuib.ttf' if bold else 'segoeui.ttf', size)
    except OSError:
        return ImageFont.load_default(size=size)


def summary(run, render, rows):
    sheet = Image.new('RGB', (896, 926), PAPER)
    draw = ImageDraw.Draw(sheet)
    draw.text((32, 20), 'Joined rig  /  Unity camera check', font=font(28, True), fill=INK)
    draw.text((32, 61), 'Generated geometry    /    55 frames    /    fixed orthographic camera', font=font(16), fill=MUTED)
    labels = [('body', 'Body'), ('face', 'Head'), ('control', 'Control slot'), ('fallback', 'Original slot marker')]
    for x, (key, title) in zip((32, 174, 312, 495), labels):
        draw.ellipse((x, 102, x + 11, 113), fill=COLORS[key])
        draw.text((x + 18, 96), title, font=font(15, True), fill=INK)
    # Paste the actual 256 x 256 frames at 1:1. All annotations stay outside the images.
    samples = [(11, 'Before hide'), (12, 'Hidden'), (16, 'Visible again'),
               (28, 'Moving'), (44, 'Before joint loss'), (45, 'Original restored')]
    for n, (frame, caption) in enumerate(samples):
        x, y = 32 + (n % 3) * 288, 138 + (n // 3) * 306
        with Image.open(run / 'surfaces' / f'frame-{frame:02d}.png') as image:
            sheet.paste(image, (x, y))
        draw.text((x, y + 263), f'{frame:02d}    {caption}', font=font(16, True), fill=INK)
    draw.line((32, 750, 864, 750), fill='#344158')
    draw.text((32, 764), 'Measured center error from the projected source motion', font=font(17, True), fill=INK)
    for y, key, title in [(802, 'body', 'Body'), (835, 'face', 'Head')]:
        stats = render['parts'][key]
        draw.text((32, y), title, font=font(16, True), fill=COLORS[key])
        draw.text((118, y), f"{stats['maxCenterErrorPx']:.3f} px maximum", font=font(16), fill=INK)
        draw.text((330, y), f"{stats['verticalSpanPx']:.2f} px vertical travel", font=font(16), fill=INK)
        # Leave gaps wherever the mesh was hidden or replaced.
        for row in rows:
            if row['part'] == key:
                x = 566 + (row['frame'] - 1) * 5
                draw.rectangle((x, y + 21 - round(50 * row['centerErrorPx']), x + 2, y + 21), fill=COLORS[key])
    draw.text((32, 887), 'Slot 4 uses two independently skinned triangles. The blue control stays visible throughout.',
              font=font(15), fill=MUTED)
    return sheet


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('run', type=Path)
    parser.add_argument('output', type=Path, help='New directory outside the run and project')
    args = parser.parse_args()
    run, out = args.run.resolve(strict=True), args.output.resolve()
    if out.exists() or out.is_relative_to(run) or out.is_relative_to(CHECKER.resolve().parents[2]):
        parser.error('Use a new directory outside the run and project')
    render, rows = review(run)
    sheet = summary(run, render, rows)
    frames = []
    hashes = {}
    for path in sorted((run / 'surfaces').glob('*.png')):
        hashes[path.name] = hashlib.sha256(path.read_bytes()).hexdigest()
        with Image.open(path) as image:
            frames.append(image.copy())
    out.mkdir()
    sheet.save(out / 'summary.png')
    # GIF encoders can combine identical adjacent images. Verify the displayed pixels and duration.
    frames[0].save(out / 'motion.gif', save_all=True, append_images=frames[1:], duration=100, loop=0)
    index = 0
    with Image.open(out / 'motion.gif') as replay:
        for i in range(replay.n_frames):
            replay.seek(i)
            duration = replay.info['duration']
            if duration <= 0 or duration % 100:
                raise ValueError('Unexpected GIF timing')
            pixels = replay.convert('RGB').tobytes()
            for _ in range(duration // 100):
                if index >= len(frames) or pixels != frames[index].tobytes():
                    raise ValueError(f'Replay pixels differ at source frame {index + 1}')
                index += 1
    if index != render['frames']:
        raise ValueError('Incomplete replay')
    (out / 'review.json').write_text(json.dumps({'framesChecked': index, 'pixelRows': len(rows),
        'displayMillisecondsPerFrame': 100, 'sourcePngSha256': hashes}, indent=2), encoding='utf-8')
    print(f'Checked {index} source frames, {len(rows)} measurements and the decoded replay in {out}')


if __name__ == '__main__':
    main()
