"""Inspect already-exported model metadata. Never opens game bundles, invokes a converter,
follows filesystem links, decodes textures, requests URIs, or uploads any content.
Usage: python -I -B tools/offline_model_inventory.py EXPORT_ROOT NEW_OUTPUT.json
"""
from pathlib import Path
import json, os, stat, sys, re
KINDS={'.fbx','.glb','.gltf','.vrm','.prefab','.pmx','.blend'}
SKIP={'.git','.venv','venv','node_modules','cache','decoded_cache','__pycache__'}
def linked(p):return p.is_symlink() or bool(getattr(p.lstat(),'st_file_attributes',0)&getattr(stat,'FILE_ATTRIBUTE_REPARSE_POINT',1024))
def describe(p,root):
    size=p.stat().st_size
    row={'path':p.relative_to(root).as_posix(),'bytes':size,'format':p.suffix.lower().lstrip('.'),'evidence':'filename/size only'}
    if row['format']=='fbx':
        with p.open('rb')as f: header=f.read(32)
        row['binary_fbx_header']=header.startswith(b'Kaydara FBX Binary')
    elif row['format']=='gltf' and size<8*1024*1024:
        data=json.loads(p.read_text('utf-8-sig'))
        if not isinstance(data,dict):raise ValueError('Expected glTF object')
        row.update({k:len(data.get(k,[])) for k in ('nodes','meshes','skins','materials','textures','animations')})
        row['mesh_names']=[str(v.get('name',''))[:90] for v in data.get('meshes',[])[:32]]
        row['weighted_primitives']=sum(1 for m in data.get('meshes',[])for p0 in m.get('primitives',[]) if {'JOINTS_0','WEIGHTS_0'}<=set(p0.get('attributes',{})))
        row['evidence']='glTF JSON metadata only; not proof of complete model, axis alignment or a valid rig'
    return row
def inventory(root):
    if not root.is_dir() or linked(root):raise ValueError('Expected a non-link export directory')
    root=root.resolve()
    rows=[];errors=[]
    def fail(exc): errors.append(type(exc).__name__)
    for directory,folders,files in os.walk(root,topdown=True,followlinks=False,onerror=fail):
        parent=Path(directory)
        folders[:]=sorted(x for x in folders if x.lower() not in SKIP and not linked(parent/x))
        for name in sorted(files):
            p=parent/name
            if p.suffix.lower() not in KINDS:continue
            try:
                if linked(p) or not p.is_file() or not p.resolve().is_relative_to(root):continue
                rows.append(describe(p,root))
            except (UnicodeError,ValueError,OSError,TypeError,AttributeError) as exc:
                errors.append([p.relative_to(root).as_posix(),type(exc).__name__])
    return {'root_name':root.name,'excluded_dirs':sorted(SKIP),'models':rows,'errors':errors,
            'scope':'Existing standalone model exports only. No visual, character-identity or playback acceptance.'}
if __name__=='__main__':
    if len(sys.argv)!=3:raise SystemExit(__doc__)
    src=Path(sys.argv[1]);out=Path(sys.argv[2])
    if out.resolve().is_relative_to(src.resolve()):raise SystemExit('Output must be outside the input root')
    info=inventory(src)
    with out.open('x',encoding='utf-8') as f:json.dump(info,f,indent=2,ensure_ascii=False)
    print(len(info['models']),'models;',len(info['errors']),'errors')
