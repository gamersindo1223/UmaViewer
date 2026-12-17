"""Compare dirty Version2 UI components with scene YAML. Read-only; no save, reset or Play."""
import json
import math
from pathlib import Path
import re
import runpy
import sys

import yaml


CHECK = '''
var scene=UnityEngine.SceneManagement.SceneManager.GetActiveScene();
if(scene.path!="Assets/Scenes/Version2.unity" || UnityEditor.EditorApplication.isPlayingOrWillChangePlaymode || UnityEditor.EditorApplication.isCompiling) return "not idle in Version2";
var rows=new System.Collections.Generic.List<object>();
var dirty=new System.Collections.Generic.List<UnityEngine.Component>();
foreach(var root in scene.GetRootGameObjects())foreach(var t in root.GetComponentsInChildren<UnityEngine.Transform>(true)){
    if(UnityEditor.EditorUtility.IsDirty(t.gameObject))return "dirty GameObject: "+t.name;
    foreach(var c in t.GetComponents<UnityEngine.Component>()){
        if(!c || !UnityEditor.EditorUtility.IsDirty(c))continue;
        if(!(c is UnityEngine.RectTransform || c is UnityEngine.Canvas || c is UnityEngine.CanvasRenderer))return "non-layout edit: "+c.GetType().Name;
        dirty.Add(c);
    }
}
var ids=new UnityEditor.GlobalObjectId[dirty.Count];
UnityEditor.GlobalObjectId.GetGlobalObjectIdsSlow(dirty.ToArray(),ids);
for(int i=0;i<dirty.Count;i++){
    var c=dirty[i];var id=ids[i];
    rows.Add(new{id=id.targetObjectId.ToString(),prefab=id.targetPrefabId!=0,name=c.name,values=UnityEditor.EditorJsonUtility.ToJson(c)});
}
return rows;
'''


def matches(value, saved):
    if isinstance(value, dict):
        if 'instanceID' in value:
            return value['instanceID']==0 and saved=={'fileID':0}
        return isinstance(saved,dict) and all(matches(v,saved.get(k)) for k,v in value.items())
    if isinstance(value,(int,float)):
        try:
            return math.isclose(value,float(saved),abs_tol=1e-5,rel_tol=1e-6)
        except (ValueError,TypeError):
            return False
    return str(value)==str(saved)


def main(output):
    runtime=runpy.run_path(str(Path(__file__).with_name('rehearse_live.py')))
    if output.exists() or not output.resolve().is_relative_to(runtime['ROOT'].parents[1]) or output.resolve().is_relative_to(runtime['ROOT']):
        raise ValueError('Expected a fresh output under _work outside the checkout')
    if runtime['MCP']().resource('mcpforunity://instances')['instance_count']!=1:
        raise RuntimeError('Expected one Editor')
    rows=runtime['reconnect'](CHECK)
    if not isinstance(rows,list):
        raise RuntimeError(rows)
    text=(runtime['ROOT']/runtime['SCENE']).read_text('utf-8-sig')
    docs={i:body for i,body in re.findall(r'^--- !u!\d+ &(\d+)\n(.*?)(?=^--- |\Z)',text,re.M|re.S)}
    result={'components':{},'unresolved':[],'differences':[]}
    for row in rows:
        (kind,values),=json.loads(row['values']).items()
        result['components'][kind]=result['components'].get(kind,0)+1
        if row['prefab'] or row['id'] not in docs:
            result['unresolved'].append([row['name'],kind,row['id']])
            continue
        saved=yaml.safe_load(docs[row['id']])[kind]
        for key,value in values.items():
            if not matches(value,saved.get(key)):
                result['differences'].append([row['name'],row['id'],key,saved.get(key),value])
    with output.open('x') as f:
        json.dump(result,f,indent=2)
    print(result['components'],'unresolved',len(result['unresolved']),'differences',len(result['differences']))
    print(result['differences'][:3])


if __name__=='__main__':
    main(Path(sys.argv[1]))
