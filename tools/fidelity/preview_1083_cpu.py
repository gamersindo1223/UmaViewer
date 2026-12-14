"""Low-memory, unlit 1083 contact preview. Input: a private imported lineup project, not the open viewer."""
import argparse
import gc
import json
import os
from pathlib import Path
import re
import runpy
import subprocess
import sys

# Avoid per-core BLAS scratch arenas on low-commit machines.
os.environ.update(OPENBLAS_NUM_THREADS='1', OMP_NUM_THREADS='1', NUMBA_NUM_THREADS='1')
import numpy as np
from numba import njit
from PIL import Image
from scipy.spatial.transform import Rotation
import UnityPy
from UnityPy.helpers.MeshHelper import MeshHandler
import yaml

HERE = Path(__file__).resolve().parent
render = runpy.run_path(str(HERE/'render_1083.py'))
base = render['base']
memory = runpy.run_path(str(HERE/'check_offline_pose.py'))['memory_mib']


def check_memory():
    free = memory()
    if min(free)<2048:
        raise MemoryError(f'2 GiB floor: {free}')
    return free


def matrix(t,q,s):
    mat = np.eye(4)
    mat[:3,:3] = Rotation.from_quat(list(q.values())).as_matrix()*list(s.values())
    mat[:3,3] = list(t.values())
    return mat


def mesh_data(mesh):
    h = MeshHandler(mesh)
    h.process()
    xyz = np.array(h.m_Vertices)
    uv = np.array(h.m_UV0)[:,:2]
    triangles = np.concatenate(h.get_triangles()).astype(np.int32)
    if not (0<=triangles.min() and triangles.max()<len(xyz)==len(uv)):
        raise ValueError('Invalid triangle indices')
    return h,xyz,uv,triangles


@njit
def draw(rgb,depth,xyz,uv,triangles,texture,alpha):
    h,w = depth.shape
    th,tw = texture.shape[:2]
    for a,b,c in triangles:
        x0,y0,z0 = xyz[a]
        x1,y1,z1 = xyz[b]
        x2,y2,z2 = xyz[c]
        if min(z0,z1,z2)<.05:
            continue
        det=(x1-x0)*(y2-y0)-(x2-x0)*(y1-y0)
        if abs(det)<1e-8:
            continue
        for y in range(max(0,int(min(y0,y1,y2))),min(h,int(max(y0,y1,y2))+1)):
            for x in range(max(0,int(min(x0,x1,x2))),min(w,int(max(x0,x1,x2))+1)):
                u=((x-x0)*(y2-y0)-(x2-x0)*(y-y0))/det
                v=((x1-x0)*(y-y0)-(x-x0)*(y1-y0))/det
                if min(u,v,1-u-v)<0:
                    continue
                f,g,k = (1-u-v)/z0,u/z1,v/z2
                z=1/(f+g+k)
                if z>=depth[y,x]:
                    continue
                i=int(((uv[a,0]*f+uv[b,0]*g+uv[c,0]*k)*z%1)*tw)%tw
                j=th-1-int(((uv[a,1]*f+uv[b,1]*g+uv[c,1]*k)*z%1)*th)%th
                if alpha and texture[j,i,3]<26:
                    continue
                depth[y,x]=z
                for channel in range(3):
                    rgb[y,x,channel]=texture[j,i,channel]


def screen(points):
    x,y,z = points.T
    d = 6-z
    # Fixed front camera, tilted down toward the front platform.
    return np.column_stack((640-1390*x/d,360-1390*(y-.92-.08*z)/d,d))


def stage(spec,origin):
    rgb=np.full((720,1280,3),[19,28,53],np.uint8)
    depth=np.full((720,1280),np.inf)
    env=UnityPy.load(Path(spec['atlas']).read_bytes())
    atlas=np.asarray(next(o.read() for o in env.objects if o.type.name=='Texture2D').image.convert('RGBA'))
    scene=UnityPy.load(Path(spec['stage']).read_bytes())
    for o in scene.objects:
        if o.type.name!='MeshFilter':
            continue
        f=o.read()
        go=f.m_GameObject.read()
        if go.m_Name not in spec['parts']:
            continue
        _,p,uv,tri=mesh_data(f.m_Mesh.read())
        t=go.m_Component[0].component
        while t.path_id:
            tr=t.read()
            r=tr.m_LocalRotation
            p=Rotation.from_quat([r.x,r.y,r.z,r.w]).apply(p*vec(tr.m_LocalScale))+vec(tr.m_LocalPosition)
            t=tr.m_Father
        draw(rgb,depth,screen(p-origin),uv,tri,atlas,False)
    return rgb,depth


def vec(v):
    return [v.x,v.y,v.z]


def motion(spec,index,frames):
    keys=spec['tracks'][index]['thisList']
    scales=spec['timescales']['thisList']
    names=[]
    times=[]
    # LiveNativeMotionClock: first inclusive interval; integrate non-default rates from the head.
    for frame in frames:
        key=next(k for k in keys if k['frame']<=frame<=k['frame']+k['playFrameLength'])
        names.append(key['clip'])
        start=key['frame']
        t=np.float32((key['motionHeadFrame']+(frame-start)*key['playSpeed'])*np.float32(1/60))
        if not key['IsTimescaleDisabled'] and any(start<=s['frame']<=frame and s['Timescale']!=1 for s in scales):
            t=np.float32(key['motionHeadFrame'])*np.float32(1/60)
            for f in range(start,frame):
                speed=next((s['Timescale'] for s in reversed(scales) if s['frame']<=f),1.)
                t+=np.float32(key['playSpeed']/60)*np.float32(speed)
        times.append(t)
    names,times=np.array(names),np.array(times)
    result={}
    for name in dict.fromkeys(names):
        key=next(k for k in keys if k['clip']==name)
        mask=names==name
        batch,reference=sample_clip(spec,key,times[mask])
        for bone,value in batch.items():
            if bone not in result:
                result[bone]=np.empty((len(frames),*value.shape[1:]))
            result[bone][mask]=value
        gc.collect()
        check_memory()
    return result,reference,result.pop('Root'),names,times


def sample_clip(spec,key,times):
    env=UnityPy.load(Path(key['file']).read_bytes())
    clip,=[o.read() for o in env.objects if o.type.name=='AnimationClip']
    assert clip.m_Name==key['clip']
    def interpolate(curve,rot=False):
        keys=curve.curve.m_Curve
        t=[k.time for k in keys]
        values=np.array([vec(k.value)+([k.value.w] if rot else []) for k in keys])
        if rot:
            sign=np.where((values[:-1]*values[1:]).sum(1)<0,-1,1)
            values[1:]*=np.cumprod(sign)[:,None]
        return np.column_stack([np.interp(times,t,x) for x in values.T])
    hip=interpolate(next(c for c in clip.m_PositionCurves if c.path=='Position/Hip'))
    root=interpolate(next(c for c in clip.m_PositionCurves if c.path=='Position'))
    curves={c.path:c for c in clip.m_RotationCurves}
    rest={'':np.eye(4)}
    pose={'':np.broadcast_to(np.eye(4),(len(times),4,4))}
    wanted={b['path'] for b in spec['bones'] if b['path'].split('/')[-1].split('_')[0] in
            ('Hip','Waist','Neck','Head','Chest','Arm','Elbow','Wrist','Thigh','Knee','Ankle','Toe','Shoulder')}
    for b in spec['bones']:
        path=b['path']
        if not any(k==path or k.startswith(path+'/') for k in wanted):
            continue
        parent=path.rpartition('/')[0]
        local=matrix(b['p'],b['q'],b['s'])
        rest[path]=rest[parent]@local
        batch=np.repeat(local[None],len(times),axis=0)
        if path in curves:
            batch[:,:3,:3]=Rotation.from_quat(interpolate(curves[path],True)).as_matrix()*list(b['s'].values())
        if path=='Position/Hip':
            batch[:,:3,3]=hip
        pose[path]=pose[parent]@batch
    delta={p.split('/')[-1]:pose[p][:,:3,:3]@np.linalg.inv(rest[p][:3,:3]) for p in wanted}
    delta['HipOffset']=hip-np.array(list(next(b['p']for b in spec['bones'] if b['path']=='Position/Hip').values()))
    delta['Root']=root
    return delta,{k.split('/')[-1]:v[:3,3] for k,v in rest.items()}


def imported_meshes(project,workspace):
    version=(project/'ProjectSettings/ProjectVersion.txt').read_text().splitlines()[0].split()[-1]
    UnityPy.config.FALLBACK_UNITY_VERSION=version
    result={}
    for file in (project/'Library/Artifacts').glob('*/*'):
        if not 450000<file.stat().st_size<32*2**20 or file.is_symlink():
            continue
        env=UnityPy.load(file.read_bytes())
        for obj in env.objects:
            if obj.type.name=='Mesh':
                result[obj.path_id]=obj.read()
    for label in ['3d_chara_head_0234_hq','3d_md_body0001_1_0_1_hq']:
        env=UnityPy.load(base['safe_source'](workspace,'Aidoru/work/assets/every/'+label+'.unity3d').read_bytes())
        for obj in env.objects:
            if obj.type.name=='Mesh':
                mesh=obj.read()
                result[mesh.m_Name]=mesh
    return result


def dancer(local,row,meshes,delta,reference):
    model=row['model']
    text=(local/'Models'/(model+'.prefab')).read_text('utf-8-sig')
    data={int(k):yaml.load(m,Loader=yaml.CSafeLoader) for k,m in re.findall(r'--- !u!\d+ &(-?\d+)\n(.*?)(?=--- !u!|\Z)',text,re.S)}
    ts={k:v['Transform'] for k,v in data.items() if 'Transform' in v}
    def name(t):
        return data[t['m_GameObject']['fileID']]['GameObject']['m_Name']
    def path(i):
        t=ts[i]
        parent=t['m_Father']['fileID']
        return (path(parent)+'/'+name(t)).lstrip('/') if parent else ''
    paths={i:path(i) for i in ts}
    order=sorted(ts,key=lambda i:paths[i].count('/')+bool(paths[i]))
    tr={i:matrix(t['m_LocalPosition'],t['m_LocalRotation'],t['m_LocalScale']) for i,t in ts.items()}
    parent={i:t['m_Father']['fileID'] for i,t in ts.items()}
    mapping={b['target']:b['source'] for b in row['bones']}
    links={i:(name(ts[i]) if row['rig']=='cgss' else mapping.get(paths[i])) for i in order}
    joints={n:i for i,n in links.items() if n in delta}
    assert len(joints)==21,(model,joints.keys())
    # The CGSS head is a second weighted branch. Its local Neck follows the body Neck.
    if row['rig']=='cgss':
        for i in order:
            if links[i]=='Neck' and name(ts[parent[i]])=='Position':
                links[i]=None
    bind={0:np.eye(4)}
    for i in order:
        bind[i]=bind[parent[i]]@tr[i]
    for side in ['_L','_R']:
        for a,b in [('Arm','Elbow'),('Elbow','Wrist'),('Thigh','Knee'),('Knee','Ankle')]:
            a,b=a+side,b+side
            i=joints[a]
            p=bind[i][:3,:3]@tr[joints[b]][:3,3]
            q=reference[b]-reference[a]
            axis=np.cross(p,q)
            if np.linalg.norm(axis)>1e-10:
                bind[i][:3,:3]=Rotation.from_rotvec(axis/np.linalg.norm(axis)*np.arctan2(np.linalg.norm(axis),p@q)).as_matrix()@bind[i][:3,:3]
    shift=joints['Hip'] if row['rig']!='cgss' else parent[joints['Hip']]
    skins=[]
    for record in data.values():
        skin=record.get('SkinnedMeshRenderer')
        if not skin or not skin['m_Enabled']:
            continue
        key=name(skin)
        mesh=meshes[key if row['rig']=='cgss' else skin['m_Mesh']['fileID']]
        h,p,uv,tri=mesh_data(mesh)
        bp=np.array([[[getattr(m,f'e{i}{j}') for j in range(4)]for i in range(4)]for m in mesh.m_BindPose])
        bones=[b['fileID']for b in skin['m_Bones']]
        assert len(bones)==len(bp)
        idx=np.asarray(h.m_BoneIndices,dtype=np.int32)
        # Unity omits the weight channel on rigid, single-index Miku surfaces.
        weights=np.ones(idx.shape) if h.m_BoneWeights is None and idx.shape==(len(p),1) else np.asarray(h.m_BoneWeights)
        assert weights.shape==idx.shape and idx.min()>=0 and idx.max()<len(bp) and np.allclose(weights.sum(1),1,atol=.01)
        coords=np.column_stack((p,np.ones(len(p))))
        weighted=np.einsum('vi,vj->vij',weights,coords)
        if model=='Miku':
            tex='sekai-'+str({'Body_mesh1':0,'Acc_mesh1':1,'Face_0':3,'Face_1':4}.get(key,2))
        else:
            tex={'M_Head':'MioHead_hq','M_Body':'MioBody_hq'}.get(key,key)
        if not re.fullmatch('[A-Za-z0-9_-]+',tex):
            raise ValueError(tex)
        pixels=np.asarray(Image.open(local.parents[1]/'ExternalModels/Live1083'/(tex+'.png')).convert('RGBA'))
        skins.append((bones,bp,idx,weighted,uv,tri,pixels,key in ['Face_0','Face_3','Face_4']))
    def sample(frame):
        world={0:np.eye(4)}
        for i in order:
            w=world[parent[i]]@tr[i]
            if links[i] in delta:
                w[:3,:3]=delta[links[i]][frame]@bind[i][:3,:3]
            if i==shift:
                w[:3,3]+=delta['HipOffset'][frame]
            world[i]=w
        surfaces=[]
        for bones,bp,idx,weighted,uv,tri,pixels,alpha in skins:
            bonespace=np.stack([world[j]for j in bones])@bp
            xyz=np.einsum('vkij,vkj->vi',bonespace[idx,:3,:],weighted)
            surfaces.append((xyz,uv,tri,pixels,alpha))
        return surfaces,world[joints['Wrist_L']][:3,3]
    return sample


def main():
    parser=argparse.ArgumentParser(description=__doc__)
    for field in ['workspace','models','song','reference','measurement','output']:
        parser.add_argument('--'+field,type=Path,required=True)
    parser.add_argument('--start',type=int,default=0)
    parser.add_argument('--frames',type=int)
    args=parser.parse_args()
    args.height=720
    out=args.output.resolve()
    workspace=args.workspace.resolve(strict=True)
    if not sys.flags.isolated or not sys.dont_write_bytecode or not out.is_relative_to((workspace/'_work').resolve()) or out.is_relative_to(base['PROJECT']) or out.exists():
        parser.error('Use python -I -B, fresh output in _work outside the checkout')
    if min(check_memory())<2304:
        raise MemoryError('Not enough room for CPU preview')
    (out/'Project/Assets/Editor').mkdir(parents=True)
    sources={}
    render['prepare_song'](args,out/'Project',sources)
    spec=json.loads((out/'Project/performance.json').read_text())
    frames=args.start+np.arange(spec['count'])*2
    project=args.models.resolve(strict=True)
    local=project/base['RESOURCES']
    slots=json.loads((local/'catalog.json').read_text())['slots']
    assert [(s['model'],s['slot'],s['musicId'])for s in slots]==[('Ellen',1,1083),('Miku',2,1083),('MioHonda',3,1083)]
    meshes=imported_meshes(project,workspace)
    cast=[]
    for i,row in enumerate(slots):
        delta,ref,root,clip,times=motion(spec,i,frames)
        if not i:
            origin=np.median(root,axis=0)
        cast.append((dancer(local,row,meshes,delta,ref),clip,times))
        gc.collect()
        print(row['model'],np.unique(clip),check_memory(),flush=True)
    del meshes
    gc.collect()
    bg,depth=stage(spec,origin)
    gc.collect()
    print('Stage',origin,check_memory(),flush=True)
    cmd=[spec['encoder'],'-loglevel','error','-f','rawvideo','-pix_fmt','rgb24','-s','1280x720','-r','30','-i','pipe:0',
         '-c:v','libx264','-threads','2','-crf','16','-preset','veryfast','-pix_fmt','yuv420p','-n',str(out/'silent.mp4')]
    with subprocess.Popen(cmd,stdin=subprocess.PIPE) as encoder,(out/'motion.csv').open('w') as log:
        print('frame,slot,clip,time,wrist',file=log)
        for n,frame in enumerate(frames):
            actors=[]
            for i,(sample,clip,times) in enumerate(cast):
                surfaces,wrist=sample(n)
                print(frame,i+1,clip[n],float(times[n]),':'.join(map(str,wrist)),file=log,sep=',')
                low=min(p[:,1].min()for p,*_ in surfaces)
                offset=np.array([[0,0,0],[1.58,0,-.15],[-1.58,0,-.15]])[i]
                offset[1]=-low
                actors.append([(screen(p+offset),*rest) for p,*rest in surfaces])
            def image(hidden=-1):
                rgb,z=bg.copy(),depth.copy()
                for i,parts in enumerate(actors):
                    if i!=hidden:
                        for part in parts:
                            draw(rgb,z,*part)
                return rgb
            rgb=image()
            encoder.stdin.write(rgb.tobytes())
            if n in [0,len(frames)//2,len(frames)-1]:
                Image.fromarray(rgb).save(out/f'{frame}.png')
                for i,row in enumerate(slots):
                    Image.fromarray(image(i)).save(out/f'{frame}-without-{row["model"]}.png')
            if n%30==0:
                print(n,check_memory(),flush=True)
        encoder.stdin.close()
        if encoder.wait()!=0:
            raise RuntimeError('Encoder failed')
    render['finish'](args,out)


if __name__=='__main__':
    main()
