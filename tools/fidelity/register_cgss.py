"""Register one supplied CGSS v1 FBX in the connected feature Editor. No song assignments."""
import argparse
import json
from pathlib import Path
import re
import runpy
import shutil
import subprocess
import sys

live = runpy.run_path(str(Path(__file__).with_name('rehearse_live.py')))
root, code = live['ROOT'], live['code']


def register(source, model, inspect):
    if not sys.flags.isolated or not sys.dont_write_bytecode or not (root/'.git').is_file():
        raise ValueError('Run python -I -B from the feature worktree')
    if not re.fullmatch('[a-zA-Z0-9_-]{1,96}', model) or not source.name.endswith('.fbx'):
        raise ValueError('Expected a local model ID and a .fbx file')
    folder = root/'Assets/ExternalModels'/model
    library = root/'Assets/Resources/UmaViewerExternal'
    targets = [library/'Models'/(model+'.prefab'), library/'Unified'/(model+'.prefab'), library/'Profiles'/(model+'.json')]
    if any(p.exists() for p in targets) or folder.resolve()!=folder or library.resolve()!=library:
        raise ValueError('Expected a new model in a private local folder')
    for path in [folder/(model+'.fbx'), *targets]:
        subprocess.run(['git','-c','safe.directory='+root.as_posix(),'-C',root,'check-ignore','-q',path.relative_to(root)],check=True)
    meta = source.with_suffix('.cgss.json')
    doc = json.loads(meta.read_text('utf-8-sig'))
    if doc['schema']!='cgss-model-metadata-v1':
        raise ValueError('Expected CGSS v1 metadata')
    images = {m[k] for m in doc['materials'] for k in ('mainTex','specTex','envTex','controlMap','outlineTex') if m.get(k)}
    if not images or any(not re.fullmatch(r'[a-zA-Z0-9_-]+\.png', name) for name in images):
        raise ValueError('Expected adjacent PNGs')
    files = {name:source.parent/name for name in images}
    files.update({model+'.fbx':source, model+'.cgss.json':meta})
    if any(not p.is_file() or p.is_symlink() or p.resolve().parent!=source.parent.resolve() for p in files.values()):
        raise ValueError('Expected regular local assets')
    if live['MCP']().resource('mcpforunity://instances')['instance_count']!=1:
        raise RuntimeError('Expected one connected feature Editor')
    ready = code(live['READY'])
    if ready!={'scene':live['SCENE'],'dirty':False,'count':1,'playing':False,'armed':False,'auto':False,'reload':False,'scan':False}:
        raise RuntimeError(ready)
    if not folder.exists():
        folder.mkdir()
        for name, src in files.items():
            with src.open('rb') as reader, (folder/name).open('xb') as writer:
                shutil.copyfileobj(reader, writer)
    if any((folder/name).is_symlink() or live['digest'](folder/name)!=live['digest'](src) for name,src in files.items()):
        raise ValueError('Private input differs; use a new ID')
    catalog = library/'catalog.json'
    before = live['digest'](catalog) if catalog.exists() else None
    controls = {m['controlMap'] for m in doc['materials'] if m.get('controlMap')}
    result = code('''
if(UnityEditor.EditorApplication.isPlayingOrWillChangePlaymode) return "not in Edit mode";
string id=MODEL_ID;
string path="Assets/ExternalModels/"+id+"/"+id+".fbx";
UnityEditor.AssetDatabase.Refresh(UnityEditor.ImportAssetOptions.ForceSynchronousImport);
foreach(var name in new string[]{CONTROL_MAPS}){
    var texture=(UnityEditor.TextureImporter)UnityEditor.AssetImporter.GetAtPath("Assets/ExternalModels/"+id+"/"+name);
    if(texture.sRGBTexture){texture.sRGBTexture=false;texture.SaveAndReimport();}
}
var importer=(UnityEditor.ModelImporter)UnityEditor.AssetImporter.GetAtPath(path);
if(!importer.isReadable || importer.importAnimation || importer.animationType!=UnityEditor.ModelImporterAnimationType.Generic){
    importer.isReadable=true;
    importer.importAnimation=false;
    importer.animationType=UnityEditor.ModelImporterAnimationType.Generic;
    importer.materialImportMode=UnityEditor.ModelImporterMaterialImportMode.ImportStandard;
    importer.materialLocation=UnityEditor.ModelImporterMaterialLocation.InPrefab;
    importer.SaveAndReimport();
}
var source=UnityEditor.AssetDatabase.LoadAssetAtPath<UnityEngine.GameObject>(path);
var parts=new System.Collections.Generic.List<string>();
foreach(var skin in source.GetComponentsInChildren<UnityEngine.SkinnedMeshRenderer>(true)){
    var names=new System.Collections.Generic.List<string>();
    foreach(var mat in skin.sharedMaterials)names.Add(mat?mat.name:"missing");
    parts.Add(skin.name+":"+string.Join(",",names));
}
var bones=new System.Collections.Generic.List<string>();
foreach(var t in source.GetComponentsInChildren<UnityEngine.Transform>(true)){
    if(System.Array.IndexOf(new[]{"Root","Hip","Waist","Head","Chest","Neck","Ankle_L","Toe_L"},t.name)>=0)
        bones.Add(t.name+":"+t.parent.name+":"+t.position.ToString("F4"));
}
if(REGISTER){
    var selection=UnityEditor.Selection.objects;
    try{
        UnityEditor.Selection.activeObject=source;
        if(!UnityEditor.EditorApplication.ExecuteMenuItem("Tools/Live/Offline models/Register selected CGSS rig (local only)")) return "menu unavailable";
    }finally{UnityEditor.Selection.objects=selection;}
}
return new {parts=parts,bones=bones};
'''.replace('REGISTER',json.dumps(not inspect)).replace('MODEL_ID',json.dumps(model))
   .replace('CONTROL_MAPS',','.join(map(json.dumps,sorted(controls)))),120)
    print(result)
    if not isinstance(result,dict) or not result['parts'] or code(live['READY'])!=ready:
        raise RuntimeError('Unexpected importer or scene state')
    if before is not None and live['digest'](catalog)!=before:
        raise RuntimeError('Song catalog changed')
    if not inspect and not (targets[0].is_file() and targets[2].is_file()):
        raise RuntimeError('Registration did not complete; check the Editor console')


if __name__=='__main__':
    parser=argparse.ArgumentParser(description=__doc__)
    parser.add_argument('fbx',type=Path)
    parser.add_argument('model')
    parser.add_argument('--inspect',action='store_true',help='prepare and inspect the private copy without publishing a profile')
    args=parser.parse_args()
    register(args.fbx,args.model,args.inspect)
