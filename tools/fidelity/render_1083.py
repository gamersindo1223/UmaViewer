"""Render an isolated 1083 trio from a local dependency probe and a measured reference."""
import argparse
import csv
import json
from pathlib import Path
import re
import runpy
import shutil
import struct
import subprocess
import sys

import UnityPy

HERE = Path(__file__).resolve().parent
base = runpy.run_path(str(HERE/'prepare_1083.py'))


def skeleton(path):
    text = path.read_text('utf-8-sig')
    ids = bytes.fromhex(re.search(r'm_ID: ([0-9a-fA-F]+)', text)[1])
    paths = {int(i): name for i, name in re.findall(r'^    (\d+): (.*)$', text, re.M)}
    bind = text.split('m_AvatarSkeletonPose:')[1].split('m_DefaultPose:')[0]
    poses = re.findall(r'- t: \{([^}]+)\}\s+q: \{([^}]+)\}\s+s: \{([^}]+)\}', bind)
    def vector(raw):
        return {k: float(v) for k,v in (item.strip().split(':') for item in raw.split(','))}
    bones = []
    for (key,), (p,q,s) in zip(struct.iter_unpack('<I',ids), poses, strict=True):
        name = paths[key]
        if name == 'Position' or name.startswith('Position/'):
            bones.append(dict(path=name, p=vector(p), q=vector(q), s=vector(s)))
    return sorted(bones, key=lambda b:b['path'].count('/'))


def prepare_song(args, project, sources):
    song = args.song.resolve(strict=True)
    def track(path):
        sources[path] = base['digest'](path)
        return path
    probe = json.loads(track(song/'probe.json').read_text('utf-8-sig'))
    rows = {b['asset_name']: b for b in probe['bundles']}
    def bundle(name):
        row = rows[name]
        file = base['safe_source'](song, Path(row['directory'])/'source.bundle')
        if file.stat().st_size > 128*2**20 or row['source']['status'] != 'parsed':
            raise ValueError('Invalid probe input: '+name)
        if sources[track(file)] != row['source']['decoded_sha256']:
            raise ValueError('Source changed: '+name)
        return file
    def sheet(name):
        env = UnityPy.load(bundle('cutt/cutt_son1083/'+name).read_bytes())
        obj, = [o for o in env.objects if o.type.name == 'MonoBehaviour']
        return obj.read_typetree()
    data, worksheet = sheet('data'), sheet('son1083_camera')
    tracks = []
    for index in data['characterSettings']['motionSequenceIndices'][:3]:
        group = worksheet['charaMotSeqList'][index]['keys']
        if group['_attribute'] or group['_playMode']:
            raise ValueError('Unexpected motion mode')
        keys = []
        for k in group['thisList']:
            if k['loop'] or k['_isUsePrevAnimationTime'] or not k['isMotionHeadFrameAll']:
                raise ValueError('Unsupported motion key')
            path = bundle('3d/motion/live/body/'+k['motionName'])
            keys.append(dict(frame=k['frame'], motionHeadFrame=k['motionHeadFrame'], playSpeed=k['playSpeed'],
                             playFrameLength=k['playFrameLength'], IsTimescaleDisabled=bool(k['_isTimescaleDisabled']),
                             clip=Path(k['motionName']).name, file=path.as_posix()))
        tracks.append(dict(thisList=keys))
    total = int(data['timeLength']*60)
    count = (total-args.start)//2 if args.frames is None else args.frames
    if not 0 <= args.start < total or count < 2 or args.start+2*count > total:
        raise ValueError('Use a 60 Hz start and a 30 Hz frame count within the worksheet')
    stage = '3d/env/live/live10129/pfb_env_live10129_controller000'
    default = 'sourceresources/3d/env/live/live10129/materials/mtl_env_live10129_default000'
    controller, atlas = bundle(stage), bundle(default)
    cab = rows[default]['serialized_files'][0]['name']
    externals = rows[stage]['serialized_files'][0]['externals']
    material, = [i for i,e in enumerate(externals,1) if e['path'].endswith('/'+cab)]
    env = UnityPy.load(controller.read_bytes())
    parts = [r.m_GameObject.read().m_Name for r in (o.read() for o in env.objects if o.type.name=='MeshRenderer')
             if r.m_Materials and r.m_Materials[0].file_id == material and r.m_Enabled]
    if 'yagura_001' not in parts or 'ground_001' not in parts:
        raise ValueError('Missing main stage geometry')
    for path in [HERE/'offline_rig/Performance1083.cs.txt', base['PARTS']/'Cutt/LiveNativeMotionClock.cs']:
        shutil.copyfile(track(path), project/'Assets/Editor'/path.name.removesuffix('.txt'))
    bones = skeleton(track(base['PROJECT']/'Assets/Resources/Animations/Chara_Avatar.asset'))
    method = json.loads(track(args.measurement.resolve(strict=True)).read_text('utf-8-sig'))['method']
    lead = int(re.search(r'ref frame = live_t\*60\+(\d+)', method)[1])
    track(args.reference.resolve(strict=True))
    ffmpeg = shutil.which('ffmpeg')
    if not ffmpeg or not shutil.which('ffprobe'):
        raise FileNotFoundError('ffmpeg and ffprobe required')
    spec = dict(bones=bones, tracks=tracks, timescales=worksheet['timescaleKeys'], parts=parts,
                stage=controller.as_posix(), atlas=atlas.as_posix(), encoder=ffmpeg, start=args.start,
                count=count, lead=lead, height=args.height)
    (project/'performance.json').write_text(json.dumps(spec,allow_nan=False),encoding='utf-8')
    print('Motion keys:', [len(t['thisList']) for t in tracks], 'stage parts:',len(parts), 'frames:',count, flush=True)


def verify(out, reference, start, count):
    import numpy as np
    from PIL import Image

    # Compare the encoded audio against the same window decoded independently at sample precision.
    def pcm(path, offset):
        samples = round(count/30*44100)
        cmd = ['ffmpeg','-nostdin','-loglevel','error','-i',str(path),'-vn','-ac','1','-ar','44100',
               '-af',f'atrim=start_sample={round(offset*44100)}:end_sample={round(offset*44100)+samples}',
               '-f','f32le','pipe:1']
        wave = np.frombuffer(subprocess.check_output(cmd),dtype='<f4')
        assert len(wave) >= samples-2, 'Truncated audio'
        return wave[:samples-2]
    a = pcm(reference,start)
    b = pcm(out/'Tracen-Ondo.mp4',0)
    similarity = float((a@b)/(np.linalg.norm(a)*np.linalg.norm(b)))
    assert similarity > .97, f'Reference audio mismatch: {similarity}'
    visibility = {}
    for image in sorted(out.glob('[0-9]*.png')):
        if not image.stem.isdigit():
            continue
        rgb = np.asarray(Image.open(image).convert('RGB'),dtype=np.int16)
        h,w = rgb.shape[:2]
        boxes = {}
        for model in ['Ellen','Miku','MioHonda']:
            other = np.asarray(Image.open(out/f'{image.stem}-without-{model}.png').convert('RGB'))
            y,x = np.where(np.max(np.abs(rgb-other),axis=2)>10)
            assert len(x)>w*h*.004 and min(x)>0 and min(y)>0 and max(x)<w-1 and max(y)<h-1, (model,image)
            boxes[model] = [int(x.min()),int(y.min()),int(x.max()),int(y.max()),len(x)]
        visibility[image.stem]=boxes
    assert len(visibility) >= min(count,3)
    return dict(audioCosine=similarity, visibleBoundsAndPixels=visibility)


def finish(args, out):
    spec = json.loads((out/'Project/performance.json').read_text())
    count = spec['count']
    with (out/'motion.csv').open() as f:
        rows = list(csv.DictReader(f))
    for slot in range(3):
        samples = rows[slot::3]
        assert [int(r['frame']) for r in samples] == list(range(spec['start'],spec['start']+count*2,2))
        assert all(int(r['slot']) == slot+1 for r in samples)
        assert len({r['wrist'] for r in samples}) > 1, 'Static target'
    start = (spec['start']+spec['lead'])/60
    output = out/'Tracen-Ondo.mp4'
    cmd = [spec['encoder'],'-nostdin','-loglevel','error','-i',str(out/'silent.mp4'),'-i',str(args.reference.resolve()),
           '-map','0:v','-map','1:a:0','-c:v','copy','-af',f'atrim=start={start:.9f}:duration={count/30:.9f},asetpts=PTS-STARTPTS',
           '-c:a','aac','-b:a','192k','-movflags','+faststart','-n',str(output)]
    subprocess.run(cmd,check=True)
    streams = json.loads(subprocess.check_output(['ffprobe','-v','error','-show_streams','-of','json',str(output)]))['streams']
    video, audio = streams
    assert video['codec_name']=='h264' and audio['codec_name']=='aac' and int(video['nb_frames'])==count
    assert all(abs(float(s['start_time'])) < .001 and abs(float(s['duration'])-count/30)<1/30 for s in streams)
    result = dict(mux=cmd, frames=count, referenceStart=start, streams=streams, sha256=base['digest'](output))
    result.update(verify(out,args.reference,start,count))
    (out/'video.json').write_text(json.dumps(result,indent=2))
    print(output, count, 'frames, reference starts at',start, flush=True)


if __name__=='__main__':
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--song',type=Path,required=True)
    parser.add_argument('--reference',type=Path,required=True)
    parser.add_argument('--measurement',type=Path,required=True)
    parser.add_argument('--start',type=int,default=0,help='first worksheet frame (60 Hz)')
    parser.add_argument('--frames',type=int,help='output frame count (30 Hz)')
    parser.add_argument('--height',type=int,choices=(720,1080),default=1080)
    sys.exit(base['launch'](parser,sys.modules[__name__]))
