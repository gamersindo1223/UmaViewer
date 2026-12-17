"""Check a local 1083 rehearsal and mux its actual Game view and listener mix."""
import argparse
import csv
import json
import math
import os
from pathlib import Path
import statistics
import subprocess

os.environ['OPENBLAS_NUM_THREADS']='1'
import numpy as np
from PIL import Image, ImageDraw


def review(root,out):
    cleanup=json.loads((root/'cleanup.json').read_text())
    if not cleanup['restored'] or not cleanup['unchanged'] or cleanup.get('stopReason') or cleanup.get('memoryStopped', min(cleanup['minimumMiB'])<2048):
        raise ValueError('Unclean rehearsal')
    review_capture(root,out,cleanup_verified=True)


def review_capture(root,out,*,cleanup_verified=False):
    if not cleanup_verified:
        # A manually restored Editor can yield a video, never an accepted rehearsal receipt.
        state=json.loads((root/'editor-recovery.json').read_text())['after']
        if state['armed'] or state['playing'] or state['dirty'] or state['scene']!='Assets/Scenes/Version2.unity':
            raise ValueError('Editor recovery incomplete')
    rows=[json.loads(s) for s in (root/'live.jsonl').read_text('utf-8-sig').splitlines()]
    models=['Ellen','Miku','MioHonda']
    for r in rows:
        assert r['song']==1083 and r['roles']==18 and r['stage'] and r['vocals']>0
        assert len(r['names'])==3 and len(r['gates'])==18
        for i,name in enumerate(models):
            expected='hidden' if r['gates'][i]<0 else name+'(Clone)'
            assert r['names'][i]==f'{i+1}:{expected}' and r['gates'][i]<=0,(r['frame'],name,r['names'],r['gates'])
        assert all(gate!=0 for gate in r['gates'][3:]),r['gates']
    movement={}
    if 'joints' in rows[0]:
        for row in rows:
            for value in row['joints']:
                key,rotation=value.rsplit(':',1)
                movement.setdefault(key,set()).add(rotation)
        movement={name:len(rotations) for name,rotations in movement.items()}
        expected=['0:Bip001 L Finger11','0:Bip001 Spine1','0:Skn_Tail_03','0:Ctr_L_HairA_01',
                  '1:Left_Index_02','1:Spine','1:EX_Left_BS_hair_02','2:Index_02_L','2:Hair_back_01_L']
        frozen=[key for key in expected if movement.get(key,0)<2]
        if frozen:
            raise ValueError('Missing or stationary joints: '+str(frozen))
    tail=[]
    for row in rows:
        for value in row.get('joints',[]):
            if value.startswith('0:Skn_Tail_03:'):
                q=np.fromstring(value.rsplit(':',1)[1].strip('()'),sep=',')
                assert q.shape==(4,) and abs(np.linalg.norm(q)-1)<.001
                tail.append((row['live'],q/np.linalg.norm(q)))
    tail_stats={}
    if tail:
        def degrees(a,b):
            return math.degrees(2*math.acos(min(1,abs(float(a@b)))))
        peak,when=max((degrees(tail[0][1],q),t) for t,q in tail)
        changes=[degrees(a,b) for (ta,a),(tb,b) in zip(tail,tail[1:]) if tb-ta<=.51]
        tail_stats=dict(peakDegrees=peak,peakTime=when,peakAdjacentDegrees=max(changes),samples=len(tail))
    wrists=[len({r['wrists'][i] for r in rows if len(r['wrists'])==3}) for i in range(3)]
    visible=[max(r['visible'][i] for r in rows) for i in range(3)]
    assert min(wrists)>1 and min(visible)>0 and any(all(r['visible'])for r in rows)
    rate,channels,first=(root/'mix.csv').read_text().split(',')
    rate,channels=int(rate),int(channels)
    if rate<=0 or channels not in (1,2):
        raise ValueError('Missing or unsupported listener mix')
    audio=np.memmap(root/'mix.f32',dtype='<f4',mode='r').reshape(-1,channels)
    with (root/'frames.csv').open() as f:
        frames=[(int(i),float(t),float(a),float(dsp)) for i,t,a,dsp in csv.reader(f)]
    if not frames or frames[0][1]>.5 or frames[-1][1]<145 or any(not all(map(math.isfinite,row)) for row in frames):
        raise ValueError('Incomplete camera coverage')
    gaps=[y[1]-x[1] for x,y in zip(frames,frames[1:])]
    assert min(gaps)>0
    fixed=(root/'fixed-fps.txt').is_file()
    if fixed:
        fps=int((root/'fixed-fps.txt').read_text())
        assert fps==30 and all(abs(t-n/fps)<.0001 for n,(_,t,_,_) in enumerate(frames))
        # Unity can render the end timestamp too. Keep the half-open 1083 interval;
        # AudioRenderer delivers whole DSP blocks, not necessarily 1,600 samples each.
        assert len(audio)>=round((len(frames)-1)*rate/fps) and len(audio)<=round((len(frames)+1)*rate/fps)
        if len(audio)<round(len(frames)*rate/fps):
            frames.pop()
        trim=0
    else:
        # The listener callback records mixer blocks on the DSP clock, not Editor wall time.
        offsets=[dsp-a-float(first) for _,_,a,dsp in frames if a>0]
        trim=statistics.median(offsets)
    if not math.isfinite(trim) or abs(trim)>2:
        raise ValueError('Unresolved audio origin')
    drift=np.array([abs(a-t) for _,t,a,_ in frames])
    duration=len(frames)/fps if fixed else min(frames[-1][1],len(audio)/rate-trim)
    assert duration>=145 and np.isfinite(audio).all() and np.max(np.abs(audio))>.001
    out.mkdir(parents=True,exist_ok=False)
    picture=root/'picture.mp4'
    capture=None
    if picture.is_file():
        import cv2
        if not fixed or picture.is_symlink():
            raise ValueError('Expected a local fixed-rate picture track')
        capture=cv2.VideoCapture(str(picture))
        if not capture.isOpened() or capture.get(cv2.CAP_PROP_FPS)!=fps or int(capture.get(cv2.CAP_PROP_FRAME_COUNT)) not in (len(frames),len(frames)+1):
            raise ValueError('Incomplete streamed video')
        ordinal={i:n for n,(i,*_) in enumerate(frames)}
    else:
        manifest=out/'frames.ffconcat'
        with manifest.open('w',encoding='utf-8') as playlist:
            for (i,t,_,_),gap in zip(frames,gaps+[1/30]):
                if i==frames[0][0]:
                    gap+=t  # Hold the first capture over the initial render interval only.
                file=root/'frames'/f'{i}.jpg'
                if not file.is_file() or file.is_symlink() or "'" in file.as_posix():
                    raise ValueError(file)
                playlist.write(f"file '{file.as_posix()}'\noption framerate {fps if fixed else 1000}\nduration {gap:.6f}\n")

    def frame_image(index):
        if capture is None:
            return Image.open(root/'frames'/f'{index}.jpg')
        n=ordinal[index]
        if int(capture.get(cv2.CAP_PROP_POS_FRAMES))!=n:
            capture.set(cv2.CAP_PROP_POS_FRAMES,n)
        ok,bgr=capture.read()
        if not ok:
            raise ValueError('Unreadable streamed frame '+str(n))
        return Image.fromarray(cv2.cvtColor(bgr,cv2.COLOR_BGR2RGB))
    # Compare nearby end-of-frame readbacks to independently saved Game view PNGs.
    indices={i for i,*_ in frames}
    def luma(file):
        with (frame_image(file) if isinstance(file,int) else Image.open(file)) as im:
            return np.asarray(im.convert('L').resize((128,72)),float)
    differences=[]
    for p in sorted(root.glob('live-*.png'))[::3]:
        index=int(p.stem.split('-')[1])
        png=luma(p)
        neighbors=[luma(j) for j in range(index-2,index+3) if j in indices]
        if neighbors:
            differences.append([min(np.abs(png-a[::step]).mean() for a in neighbors) for step in (1,-1)])
    assert len(differences)>=3
    mae=np.median(differences,axis=0)
    flip=bool(mae[1]<mae[0])
    # User-reported 1083 crop, corresponding to reference frame 832. Measure the
    # unmodified capture, not the deliberately altered short diagnostic frames.
    shot=min(frames,key=lambda row:abs(row[1]-13.4))
    with frame_image(shot[0]) as im:
        inset_white=float((np.asarray(im.convert('RGB')).min(axis=2)>248).mean())
        if fixed:
            (im.transpose(Image.Transpose.FLIP_TOP_BOTTOM) if flip else im).save(out/'inset-13400.png')
    face_stats={}
    if (root/'face.csv').is_file():
        with (root/'face.csv').open() as f:
            face=list(csv.reader(f))
        assert face and all(float(x[2])<=100 and float(x[2])>=0 for x in face)
        closed=[x for x in face if float(x[2])>=99 and x[6]=='True']
        opened=[x for x in face if max(map(float,x[2:5]))<1 and x[6]=='True']
        winks=[x for x in face if max(map(float,x[3:5]))>=90 and x[6]=='True']
        assert closed and opened and max(float(x[5]) for x in face)>0
        face_stats=dict(closed=len(closed),open=len(opened),winks=len(winks))
        crops=Image.new('RGB',(3*400,360))
        crop_count=0
        for col,(name,options) in enumerate([('Open',opened),('Closed',closed),('Wink',winks)]):
            options=[x for x in options if len(x)==12 and 0<float(x[8])<1 and 0<float(x[9])<1 and float(x[10])>0 and int(x[0]) in indices]
            if not options:
                continue
            # Choose the largest usable eye projection, not a closer shot during a fade.
            for best in sorted(options,key=lambda x:-float(x[11])):
                with frame_image(int(best[0])) as im:
                    cx=float(best[8])*im.width; cy=float(best[9])*im.height
                    w=max(128,float(best[11])*2.6*im.width)
                    if min(cx,im.width-cx)<w/2 or cy<w*.38 or im.height-cy<w*.42:
                        continue
                    if flip:
                        im=im.transpose(Image.Transpose.FLIP_TOP_BOTTOM)
                    crop=im.crop((cx-w/2,cy-w*.38,cx+w/2,cy+w*.42)).resize((400,320),Image.Resampling.LANCZOS)
                    if np.asarray(crop.convert('L')).std()>30:
                        break
            else:
                continue
            face_stats[name+'Frame']=int(best[0])
            crop_count+=1
            crops.paste(crop,(col*400,0))
            ImageDraw.Draw(crops).text((col*400+10,330),f'{name}  {float(best[1]):.2f} s',fill='white')
        if crop_count==3:
            crops.save(out/'eyes.png')
    if (root/'sekai.csv').is_file():
        with (root/'sekai.csv').open() as file:
            samples=[r for r in csv.reader(file) if int(r[0]) in indices]
        weights=np.array([r[8:13] for r in samples],float)
        if not len(samples) or not np.isfinite(weights).all() or weights.min()<0 or weights.max()>100:
            raise ValueError('Invalid Sekai face weights')
        if np.count_nonzero(weights.max(0))<2 or not np.any(weights.sum(1)==0):
            raise ValueError('Miku did not alternate between vowels and rest')
        face_stats['Miku']={'samples':len(samples),'vowelPeaks':dict(zip('aiueo',weights.max(0).tolist())),
                            'activeFrames':int((weights.max(1)>0).sum()),'blinkPeak':max(float(r[7]) for r in samples)}
        # The projected mouth is the weighted center of the imported A-shape deltas.
        sheet=Image.new('RGB',(3*360,2*332),(25,25,25))
        for col,name in enumerate(['rest',*'aiueo']):
            options=[r for r,w in zip(samples,weights) if r[2]=='True' and float(r[5])>0 and
                     .15<float(r[3])<.85 and .2<float(r[4])<.85 and
                     (w.max()==0 if col==0 else w[col-1]>0 and w.argmax()==col-1)]
            if not options:
                continue
            best=max(options,key=lambda r:float(r[6])*(1 if col==0 else float(r[7+col])))
            with frame_image(int(best[0])) as im:
                if flip:
                    im=im.transpose(Image.Transpose.FLIP_TOP_BOTTOM)
                x,y=float(best[3])*im.width,float(best[4])*im.height
                size=max(90,float(best[6])*im.width*2)
                crop=im.crop((x-size/2,y-size*.6,x+size/2,y+size*.24)).resize((360,300),Image.Resampling.LANCZOS)
            pos=(col%3*360,col//3*332)
            sheet.paste(crop,pos)
            ImageDraw.Draw(sheet).text((pos[0]+12,pos[1]+308),f'{name.upper()}  {float(best[1]):.2f} s',fill='white')
        sheet.save(out/'miku-mouth.png')
    sheet=Image.new('RGB',(4*480,3*270))
    for pos,t in enumerate(np.linspace(3,duration-3,12)):
        i,live,_,_=min(frames,key=lambda f:abs(f[1]-t))
        with frame_image(i) as src:
            thumb=src.convert('RGB').resize((480,270),Image.Resampling.LANCZOS)
        if flip:
            thumb=thumb.transpose(Image.Transpose.FLIP_TOP_BOTTOM)
        draw=ImageDraw.Draw(thumb)
        draw.text((9,248),f'{live:.2f} s',fill='white',stroke_width=2,stroke_fill='black')
        sheet.paste(thumb,((pos%4)*480,(pos//4)*270))
    sheet.save(out/'contact.jpg',quality=95)
    video=out/'Tracen-Ondo-Full-Live.mp4'
    if capture is not None:
        capture.release()
        source=['-i',str(picture)]
        # A flipped GPU readback requires a real pixel transform, not a rotation tag.
        encode=['-vf','vflip','-c:v','libx264','-threads','4','-preset','veryfast','-crf','16',
                '-maxrate','15M','-bufsize','30M','-pix_fmt','yuv420p'] if flip else ['-c:v','copy']
    else:
        source=['-f','concat','-safe','0','-i',str(manifest)]
        encode=['-vf',('vflip,' if flip else '')+'fps=30','-c:v','libx264','-preset','veryfast','-threads','4','-crf','16','-pix_fmt','yuv420p']
    cmd=['ffmpeg','-nostdin','-loglevel','error',*source,
         '-f','f32le','-ar',str(rate),'-ac',str(channels),'-i',str(root/'mix.f32'),
         '-af',f'atrim=start={max(0,trim):.9f},asetpts=PTS-STARTPTS,adelay={round(max(0,-trim)*rate)}S:all=1',
         '-t',str(duration),*encode,'-c:a','aac','-b:a','192k','-movflags','+faststart','-n',str(video)]
    result=dict(cleanupVerified=cleanup_verified,observations=len(rows),wristPoses=wrists,visibleSkins=visible,gameFrames=len(frames),
                fixedRate=fps if fixed else None,facialSamples=face_stats,localJointPoses=movement,
                insetTime=shot[1],insetNearWhiteFraction=inset_white,tailMidJoint=tail_stats,
                pngLumaError=mae.tolist(),flip=flip,allVisible=sum(r['visible']==visible for r in rows),
                firstFrame=frames[0][1],lastFrame=frames[-1][1],maxGap=max(gaps),medianGap=statistics.median(gaps),
                absoluteClockErrorSeconds=np.percentile(drift,[50,95,100]).tolist(),audioOrigin=trim,
                mixDuration=len(audio)/rate,mixPeak=float(np.abs(audio).max()),duration=duration)
    print(result,flush=True)
    subprocess.run(cmd,check=True)
    streams=json.loads(subprocess.check_output(['ffprobe','-v','error','-show_streams','-of','json',str(video)]))['streams']
    assert [s['codec_name'] for s in streams]==['h264','aac']
    if fixed:
        assert int(streams[0]['nb_frames'])==len(frames) and streams[0]['avg_frame_rate']=='30/1'
    assert all(abs(float(s['start_time']))<.001 and abs(float(s['duration'])-duration)<.05 for s in streams)
    result.update(streams=streams,encoder=cmd)
    (out/'review.json').write_text(json.dumps(result,indent=2),encoding='utf-8')
    print(video)


if __name__=='__main__':
    parser=argparse.ArgumentParser(description=__doc__)
    parser.add_argument('run',type=Path)
    parser.add_argument('output',type=Path)
    args=parser.parse_args()
    review(args.run.resolve(strict=True),args.output.resolve())
