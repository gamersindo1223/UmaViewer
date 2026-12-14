"""Evaluate eyelid occlusion on the imported face mesh, independent of animation weights."""
import argparse
import os
from pathlib import Path
import runpy

os.environ['OPENBLAS_NUM_THREADS']='1'
import numpy as np
from PIL import Image
import UnityPy
from UnityPy.helpers.MeshHelper import MeshHandler


def check(project,out):
    UnityPy.config.FALLBACK_UNITY_VERSION=(project/'ProjectSettings/ProjectVersion.txt').read_text().splitlines()[0].split()[-1]
    draw=runpy.run_path(str(Path(__file__).with_name('preview_1083_cpu.py')))['draw']
    for asset in (project/'Library/Artifacts').glob('*/*'):
        if asset.is_symlink() or not 1024**2<asset.stat().st_size<32*1024**2:
            continue
        data=asset.read_bytes()
        if b'Ellen_Face' not in data or b'Fac_Eye_Close' not in data:
            continue
        env=UnityPy.load(data)
        meshes=[obj.read() for obj in env.objects if obj.type.name=='Mesh']
        face=next((m for m in meshes if m.m_Name=='Ellen_Face'),None)
        if face:
            break
    else:
        raise FileNotFoundError('No imported Ellen face in the supplied private project')
    h=MeshHandler(face)
    h.process()
    xyz=np.array(h.m_Vertices)
    uv=np.array(h.m_UV0)
    triangles=np.concatenate(h.get_triangles()).astype(np.int32)
    names=[ch.name for ch in face.m_Shapes.channels]
    tex=np.asarray(Image.open(project/'Assets/ExternalModels/Live1083/Ellen_Face.png').convert('RGBA'))
    # Unity skin indices correspond to the generated prefab's Skn_L_Pupil and Skn_R_Pupil.
    pupil=np.isin(np.array(h.m_BoneIndices),[4,5]) & (np.array(h.m_BoneWeights)>.5)
    pupil=pupil.any(axis=1)
    assert pupil.any() and len(names)==46
    center=xyz[pupil].mean(axis=0)
    out.mkdir(parents=True,exist_ok=False)
    sheet=Image.new('RGB',(3*640,2*320))
    for col,shape in enumerate(['neutral','Fac_Eye_Close','Fac_Eye_L_Wink']):
        coords=xyz.copy()
        if shape!='neutral':
            channel=face.m_Shapes.channels[names.index(shape)]
            s=face.m_Shapes.shapes[channel.frameIndex]
            for v in face.m_Shapes.vertices[s.firstVertex:s.firstVertex+s.vertexCount]:
                coords[v.index]+=[v.vertex.x,v.vertex.y,v.vertex.z]
        for row,angle in enumerate([0,35]):
            x,y,z=(coords-center).T
            c,s=np.cos(np.deg2rad(angle)),np.sin(np.deg2rad(angle))
            # FBX bind space is Z up, -Y forward; project in the same direction as the preview.
            p=np.column_stack((320-4100*(x*c+y*s),160-4100*z,1+y*c-x*s))
            rgb=np.full((320,640,3),32,np.uint8)
            depth=np.full((320,640),np.inf)
            draw(rgb,depth,p,uv,triangles,tex,False)
            sheet.paste(Image.fromarray(rgb),(col*640,row*320))
            face_only=triangles[~pupil[triangles].any(axis=1)]
            other=np.full_like(depth,np.inf)
            draw(rgb,other,p,uv,face_only,tex,False)
            visible=depth<other
            counts=(int(visible[:,:320].sum()),int(visible[:,320:].sum()))
            print(shape,angle,'exposed pupil pixels',*counts)
            expected={'neutral':(True,True),'Fac_Eye_Close':(False,False),'Fac_Eye_L_Wink':(True,False)}
            assert tuple(map(bool,counts))==expected[shape],(angle,shape,counts)
    sheet.save(out/'eyes.png')


if __name__=='__main__':
    parser=argparse.ArgumentParser(description=__doc__)
    parser.add_argument('project',type=Path)
    parser.add_argument('output',type=Path)
    args=parser.parse_args()
    check(args.project.resolve(strict=True),args.output.resolve())
