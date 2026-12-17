"""One local Full Live rehearsal through the feature Editor's real roster and Play controls."""
import argparse
from contextlib import ExitStack
import ctypes
import hashlib
import json
import os
from pathlib import Path
import runpy
import shutil
import subprocess
import sys
import threading
import time

HERE = Path(__file__).resolve().parent
ROOT = HERE.parents[1]
MCP = runpy.run_path(str(HERE/'unity_mcp.py'))['UnityMcp']
memory = runpy.run_path(str(HERE/'check_offline_pose.py'))['memory_mib']
SCENE = 'Assets/Scenes/Version2.unity'
FLAG = 'UmaViewer.LocalRehearsal'


def digest(path):
    with path.open('rb') as f:
        return hashlib.file_digest(f,'sha256').hexdigest()


def lock(stack,path):
    win = ctypes.windll.kernel32
    win.CreateFileW.restype = ctypes.c_void_p
    handle = win.CreateFileW(str(path),0x80000000,1,None,3,0x80,None)
    if handle==ctypes.c_void_p(-1).value:
        raise ctypes.WinError()
    stack.callback(win.CloseHandle,ctypes.c_void_p(handle))


def code(body,timeout=55):
    prefix = 'if (UnityEngine.Application.dataPath.Replace((char)92,(char)47) != '+json.dumps((ROOT/'Assets').as_posix())+') return "foreign project";\n'
    value=MCP(timeout=timeout).execute(prefix+body)['data']['result']
    if value=='foreign project':
        raise RuntimeError(value)
    return value


def reconnect(body,timeout=100):
    # Only observations and idempotent cleanup can be replayed after a domain reload.
    deadline=time.monotonic()+timeout
    while True:
        try:
            return code(body,20)
        except Exception as error:
            transient=isinstance(error,OSError) or any(s in str(error).lower() for s in
                ('disconnect','not available','no_unity_session','not ready','did not respond','timed out','timeouterror','reloading'))
            if not transient or time.monotonic()>=deadline:
                raise
            time.sleep(2)


READY = '''
var s=UnityEngine.SceneManagement.SceneManager.GetActiveScene();
return new {scene=s.path, dirty=s.isDirty, count=UnityEngine.SceneManagement.SceneManager.sceneCount,
    playing=UnityEditor.EditorApplication.isPlayingOrWillChangePlaymode, armed=Config.LocalRehearsal,
    auto=System.IO.File.Exists(UmaViewerMain.DebugLiveIdPath) || UmaViewerMain.DebugAutoLoadMusicId!=0,
    reload=UnityEditor.EditorSettings.enterPlayModeOptionsEnabled,
    scan=System.Environment.GetEnvironmentVariable(UmaViewerStartupOptions.DataOnlyEnvironment)=="1"};
'''
BROWSE = '''
if(!UnityEditor.EditorApplication.isPlaying || !Config.LocalRehearsal) return "waiting";
var ui=UmaViewerUI.Instance;
var tabs=ui.canvasScaler.transform.Find("UI/TopBar/Scroll View/Viewport/Content");
var top=tabs.Find("Custom Models");
if(!top || top.GetSiblingIndex()!=tabs.Find("Characters").GetSiblingIndex()+1)return "missing top-level tab";
top.GetComponent<UnityEngine.UI.Button>().onClick.Invoke();
var browser=ui.CustomModels;
if(!browser || !browser.isActiveAndEnabled || !ui.TogglablePanels.Contains(browser.gameObject))return "browser did not open";
foreach(var panel in ui.TogglablePanels)if(panel!=browser.gameObject && panel.activeSelf)return "overlapping viewer tabs";
var models=browser.transform.Find("Library/List/Viewport/Content");
var extras=UnityEngine.Resources.LoadAll<UnityEngine.TextAsset>("UmaViewerExternal/Profiles");
string id=extras.Length>0?extras[0].name:"Miku";
var row=models.Find(id);
if(!row || models.childCount<3)return "missing local model: "+id;
var search=browser.transform.Find("Library/Search").GetComponent<UnityEngine.UI.InputField>();
search.text=id;
if(!row.gameObject.activeInHierarchy)return "search hid matching model";
foreach(UnityEngine.Transform other in models)if(other!=row && other.gameObject.activeSelf && !other.name.Contains(id))return "model search failed";
search.text="";
row.GetComponentInChildren<UnityEngine.UI.Button>(true).onClick.Invoke();
var preview=browser.transform.Find("Model/Frame/Preview").GetComponent<UnityEngine.UI.RawImage>();
if(!preview.enabled || !preview.texture)return "preview unavailable";
var live=browser.transform.Find("Full Live");
live.Find("Search").GetComponent<UnityEngine.UI.InputField>().text="1083";
var song=live.Find("List/Viewport/Content/1083").GetComponentInChildren<UnityEngine.UI.Button>(true);
if(!song.isActiveAndEnabled)return "song search failed";
song.onClick.Invoke();
var role=live.Find("Role").GetComponent<UnityEngine.UI.Dropdown>();
if(role.options.Count!=18)return "wrong role count";
role.value=17;
if(!live.Find("Assign").GetComponent<UnityEngine.UI.Button>().interactable)return "assignment unavailable";
UnityEngine.Canvas.ForceUpdateCanvases();
UnityEngine.ScreenCapture.CaptureScreenshot(OUTDIR+"/library.png");
return new {id=id,models=models.childCount,profiles=extras.Length,role=role.value+1};
'''
PREPARE = '''
if(!UnityEditor.EditorApplication.isPlaying || !Config.LocalRehearsal) return "waiting";
var app=UmaViewerMain.Instance;
if(!app || !app.InitializationComplete) return "waiting";
var c=Config.Instance;
if(c.DownloadMissingResources || c.WorkMode!=WorkMode.Default || c.Language!=Language.Jp || c.LiveSubtitleLanguage!=Language.Jp || c.Region!=Region.Jp) return "non-local config";
var song=app.Lives.Find(e=>e.MusicId==1083);
if(song==null || song.MemberCount!=18) return "1083 missing";
var ui=UmaViewerUI.Instance;
if(ui.isRecordVMD || ui.ModelSettings.IsHeadFix) return "head lock and VMD must be off";
ui.isRequireStage=true;
var chosen=ui.CustomModels.transform.Find("Model/Label").GetComponent<UnityEngine.UI.Text>().text;
ui.CustomModels.transform.Find("Full Live/Assign").GetComponent<UnityEngine.UI.Button>().onClick.Invoke();
if(ui.LiveMode!=1 || ui.CustomModels.gameObject.activeSelf || !ui.LiveSelectPannel.activeInHierarchy)return "Full Live handoff failed";
var recommended=ui.LiveSelectList.content.Find("UseNativeRecommendedRoster").GetComponent<UnityEngine.UI.Button>();
if(!recommended.interactable) return "recommended cast unavailable";
recommended.onClick.Invoke();
var panel=ui.LiveSelectPannel.transform;
var tab=panel.Find("LiveModelsTab").GetComponent<UnityEngine.UI.Button>();
if (!tab.isActiveAndEnabled || !tab.GetComponentInChildren<UnityEngine.UI.Text>().text.Contains("Advanced")) return "missing Advanced toggle";
tab.onClick.Invoke();
var grid=panel.Find("LiveModels");
var advanced=panel.Find("LiveAdvanced");
if(!advanced.Find("Sources/GamePath").gameObject.activeInHierarchy || !advanced.Find("Sources/GameName").gameObject.activeInHierarchy)return "missing game source fields";
advanced.Find("Shading").GetComponent<UnityEngine.UI.Button>().onClick.Invoke();
var tint=advanced.Find("Lighting/CustomStageTint").GetComponent<UnityEngine.UI.Dropdown>();
var shadows=advanced.Find("Lighting/CustomShadows").GetComponent<UnityEngine.UI.Button>();
if(!shadows.isActiveAndEnabled)return "missing shading tab";
if(Gallop.Live.OfflineLiveVisual.Shadows)shadows.onClick.Invoke();
if(Gallop.Live.OfflineLiveVisual.Shadows)return "shadow toggle did not disable";
if(!SHADOWS_OFF)shadows.onClick.Invoke();
if(Gallop.Live.OfflineLiveVisual.Shadows==SHADOWS_OFF)return "shadow setting failed";
var roles=new System.Collections.Generic.List<UnityEngine.UI.Dropdown>();
foreach(var control in grid.GetComponentsInChildren<UnityEngine.UI.Dropdown>())
    if(control!=tint)roles.Add(control);
var controls=roles.ToArray();
if(controls.Length!=18) return "missing slot controls: "+controls.Length;
tint.value=TINT_INDEX;
if(ui.LiveMode!=1 || Gallop.Live.OfflineLiveVisual.StageTint!=TINT_INDEX/4f)return "tint selection failed";
var last=controls[17];
if(last.value==0 || last.captionText.text!="18  "+chosen)return "browser assignment lost: "+last.captionText.text;
int other=last.value==1?2:1;
last.value=other;
if(last.value!=other || ui.LiveMode!=1) return "role change failed";
grid.Find("NativeModels").GetComponent<UnityEngine.UI.Button>().onClick.Invoke();
foreach(var d in controls) if(d.value!=0) return "native reset failed";
grid.Find("ResetModels").GetComponent<UnityEngine.UI.Button>().onClick.Invoke();
var labels=new System.Collections.Generic.List<string>();
foreach(var d in controls) if(d.value!=0) labels.Add(d.captionText.text);
if(labels.Count!=3 || !labels[0].Contains("Ellen") || !labels[1].Contains("Miku") || !labels[2].Contains("MioHonda")) return "unexpected defaults: "+string.Join(",",labels);
var reference=typeof(UmaViewerUI).GetField("currentNativeReference",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic).GetValue(ui);
if(reference==null) return "recommended roster not applied";
UnityEngine.Canvas.ForceUpdateCanvases();
UnityEngine.ScreenCapture.CaptureScreenshot(OUTDIR+"/models.png");
return new {labels=labels,roles=controls.Length,stage=ui.isRequireStage,tint=Gallop.Live.OfflineLiveVisual.StageTint,shadows=Gallop.Live.OfflineLiveVisual.Shadows};
'''
PLAY = '''
if(!Config.LocalRehearsal || !UnityEditor.EditorApplication.isPlaying) return "not armed";
var ui=UmaViewerUI.Instance;
ui.LiveSelectPannel.transform.Find("LiveModelsTab").GetComponent<UnityEngine.UI.Button>().onClick.Invoke();
// Keep observation on the game thread. Asset loading can outlast the MCP WebSocket heartbeat.
float next=0, nextImage=0;
bool started=NO_LISTENER;
Gallop.Live.LiveRehearsalCapture.FixedOutput=FIXED_OUTPUT;
Gallop.Live.LiveRehearsalCapture.FixedEncoder=FIXED_ENCODER;
Gallop.Live.LiveRehearsalCapture.FixedSamples=FIXED_SAMPLES;
UnityEngine.SkinnedMeshRenderer face=null;
UnityEngine.Transform eyeL=null,eyeR=null;
int close=-1, winkL=-1, winkR=-1, mouth=-1, lastFaceFrame=-1;
var faceLog=new System.Text.StringBuilder();
var sekaiLog=new System.Text.StringBuilder();
UnityEngine.SkinnedMeshRenderer sekai=null;
var vowelIds=new int[5];
int blinkId=-1, lastVowelFrame=-1;
UnityEngine.Transform sekaiHead=null;
UnityEngine.Vector3 lipCenter=UnityEngine.Vector3.zero;
var samplers=new System.Collections.Generic.Dictionary<string,UnityEngine.Profiling.Recorder>();
if(BENCHMARK) System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(Gallop.Live.Director).TypeHandle);
if(BENCHMARK) foreach(var marker in new[]{"PlayerLoop","EditorLoop","Gfx.WaitForPresentOnGfxThread","Gfx.WaitForGfxCommandsFromMainThread","Camera.Render","Update.ScriptRunBehaviourUpdate","PreLateUpdate.ScriptRunBehaviourLateUpdate","PostLateUpdate.UpdateAllSkinnedMeshes","Live.Timeline","Live.LateTimeline","Live.Spring","Live.Publish","Live.Characters"}){
    var rec=UnityEngine.Profiling.Recorder.Get(marker);
    if(rec.isValid){rec.enabled=true;samplers[marker]=rec;}
}
UnityEditor.EditorApplication.CallbackFunction observe=null;
observe=()=>{
try {
if(!UnityEditor.EditorApplication.isPlaying || !Config.LocalRehearsal){UnityEditor.EditorApplication.update-=observe;return;}
var d=Gallop.Live.Director.instance;
if(!d || !d._isLiveSetup) return;
if(!started) started=Gallop.Live.LiveRehearsalCapture.Begin(d,OUTDIR);
SHOT_CHECK
if(!face){
    var pivot=UnityEngine.GameObject.Find("OfflineVisual_1");
    if(pivot) foreach(var skin in pivot.GetComponentsInChildren<UnityEngine.SkinnedMeshRenderer>()){
        var mesh=skin.sharedMesh;
        close=mesh.GetBlendShapeIndex("Fac_Eye_Close");
        if(close<0) continue;
        face=skin;
        foreach(var bone in skin.bones){if(bone.name=="Skn_L_Pupil")eyeL=bone; if(bone.name=="Skn_R_Pupil")eyeR=bone;}
        winkL=mesh.GetBlendShapeIndex("Fac_Eye_L_Wink");winkR=mesh.GetBlendShapeIndex("Fac_Eye_R_Wink");
        mouth=mesh.GetBlendShapeIndex("Fac_Mth_AaTalk");break;
    }
}
if(face && face.gameObject.activeInHierarchy && lastFaceFrame!=UnityEngine.Time.frameCount){
    lastFaceFrame=UnityEngine.Time.frameCount;
    var line=string.Format(System.Globalization.CultureInfo.InvariantCulture,"{0},{1:R},{2:R},{3:R},{4:R},{5:R},{6},{7:R}",lastFaceFrame,d._liveCurrentTime,face.GetBlendShapeWeight(close),face.GetBlendShapeWeight(winkL),face.GetBlendShapeWeight(winkR),face.GetBlendShapeWeight(mouth),face.isVisible,UnityEngine.Time.realtimeSinceStartup);
    if(!BENCHMARK && eyeL && eyeR){
        var cam=Gallop.Live.LiveCaptureUtility.FindLiveCamera();
        if(cam){
            var left=cam.WorldToViewportPoint(eyeL.position); var right=cam.WorldToViewportPoint(eyeR.position);
            var middle=(left+right)*.5f;
            line+=string.Format(System.Globalization.CultureInfo.InvariantCulture,",{0:R},{1:R},{2:R},{3:R}",middle.x,1-middle.y,middle.z,UnityEngine.Mathf.Abs(left.x-right.x));
        }
    }
    faceLog.AppendLine(line);
}
if(!sekai){
    var pivot=UnityEngine.GameObject.Find("OfflineVisual_2");
    if(pivot)foreach(var skin in pivot.GetComponentsInChildren<UnityEngine.SkinnedMeshRenderer>()){
        var mesh=skin.sharedMesh;
        if(mesh.GetBlendShapeIndex("BS_mouth.mouth_a")<0)continue;
        sekai=skin;
        for(int j=0;j<5;j++)vowelIds[j]=mesh.GetBlendShapeIndex("BS_mouth.mouth_"+"aiueo"[j]);
        blinkId=mesh.GetBlendShapeIndex("BS_eye.eye_close");
        int headIndex=System.Array.FindIndex(skin.bones,b=>b.name=="Head");
        sekaiHead=skin.bones[headIndex];
        var deltas=new UnityEngine.Vector3[mesh.vertexCount];
        mesh.GetBlendShapeFrameVertices(vowelIds[0],0,deltas,null,null);
        var vertices=mesh.vertices;
        float total=0;
        for(int j=0;j<vertices.Length;j++){var w=deltas[j].sqrMagnitude;lipCenter+=vertices[j]*w;total+=w;}
        if(total<=0)throw new System.Exception("No mouth deltas");
        lipCenter=mesh.bindposes[headIndex].MultiplyPoint3x4(lipCenter/total);
        break;
    }
}
if(sekai && sekai.gameObject.activeInHierarchy && lastVowelFrame!=UnityEngine.Time.frameCount){
    lastVowelFrame=UnityEngine.Time.frameCount;
    var cam=Gallop.Live.LiveCaptureUtility.FindLiveCamera();
    var point=cam?cam.WorldToViewportPoint(sekaiHead.TransformPoint(lipCenter)):UnityEngine.Vector3.zero;
    var center=cam?cam.WorldToViewportPoint(sekai.bounds.center):UnityEngine.Vector3.zero;
    var edge=cam?cam.WorldToViewportPoint(sekai.bounds.center+cam.transform.right*sekai.bounds.extents.x):center;
    sekaiLog.AppendFormat(System.Globalization.CultureInfo.InvariantCulture,"{0},{1:R},{2},{3:R},{4:R},{5:R},{6:R},{7:R}",lastVowelFrame,d._liveCurrentTime,sekai.isVisible,point.x,1-point.y,point.z,edge.x-center.x,sekai.GetBlendShapeWeight(blinkId));
    foreach(var id in vowelIds)sekaiLog.AppendFormat(System.Globalization.CultureInfo.InvariantCulture,",{0:R}",sekai.GetBlendShapeWeight(id));
    sekaiLog.AppendLine();
}
if(d._liveCurrentTime<next) return;
if(sekaiLog.Length>0){System.IO.File.AppendAllText(OUTDIR+"/sekai.csv",sekaiLog.ToString());sekaiLog.Clear();}
System.IO.File.AppendAllText(OUTDIR+"/face.csv",faceLog.ToString());
faceLog.Clear();
next=d._liveCurrentTime+.5f;
var names=new System.Collections.Generic.List<string>();
var wrists=new System.Collections.Generic.List<string>();
var gates=new System.Collections.Generic.List<int>();
var visible=new System.Collections.Generic.List<int>();
var joints=new System.Collections.Generic.List<string>();
for(int i=0;i<d.NativeActors.Count;i++){
    var actor=d.NativeActors[i];
    int drawn=0;
    foreach(var r in actor.CurrentModel.AllRenderers) if(r && !r.forceRenderingOff) drawn++;
    gates.Add(actor.Visible?drawn:-1);
    var swap=actor.GetComponent<Gallop.Live.OfflineLiveVisual>();
    if(!swap || !swap.isActiveAndEnabled)continue;
    var pivot=UnityEngine.GameObject.Find("OfflineVisual_"+(i+1));
    if(!pivot){ names.Add((i+1)+":hidden");visible.Add(0);continue; }
    var model=pivot.transform.GetChild(0);
    int count=0;
    foreach(var r in model.GetComponentsInChildren<UnityEngine.Renderer>()) if(r.enabled && r.isVisible && !r.forceRenderingOff)count++;
    visible.Add(count);
    names.Add((i+1)+":"+model.name);
    foreach(var bone in model.GetComponentsInChildren<UnityEngine.Transform>(true)){
        string key=bone.name;
        if(key=="Bip001 L Hand" || key=="Left_Wrist" || key=="Wrist_L") wrists.Add(pivot.transform.InverseTransformPoint(bone.position).ToString("F4"));
        if(key=="Bip001 L Finger11" || key=="Left_Index_02" || key=="Index_02_L" || key=="Bip001 Spine1" || key=="Spine" || key=="Skn_Tail_03" || key=="Ctr_L_HairA_01" || key=="EX_Left_BS_hair_02" || key=="Hair_back_01_L")
            joints.Add(i+":"+key+":"+bone.localRotation.ToString("F5"));
    }
}
var music=d.liveMusic.sourceList[0];
var frame=UnityEngine.Time.frameCount;
bool capture=!BENCHMARK && d._liveCurrentTime>=nextImage;
if(capture){
    UnityEngine.ScreenCapture.CaptureScreenshot(OUTDIR+"/live-"+frame+".png");
    nextImage=d._liveCurrentTime+3;
}
var costs=new System.Collections.Generic.Dictionary<string,double>();
foreach(var p in samplers) costs[p.Key]=p.Value.elapsedNanoseconds/1000000.0;
var sample=new {frame=frame,wall=UnityEngine.Time.realtimeSinceStartup,ms=costs,scale=d.NativeQuality.FlexibleResolutionScale,msaa=d.NativeQuality.IsMsaa,capture=capture,song=d.live.MusicId,roles=d.NativeActors.Count,stage=d.RequireStage,live=d._liveCurrentTime,audio=music.time,playing=music.isPlaying,vocals=d.liveVocal.Count,names=names,wrists=wrists,gates=gates,visible=visible,joints=joints};
System.IO.File.AppendAllText(OUTDIR+"/live.jsonl",Newtonsoft.Json.JsonConvert.SerializeObject(sample)+System.Environment.NewLine);
} catch(System.Exception ex){
    UnityEditor.EditorApplication.update-=observe;
    System.IO.File.WriteAllText(OUTDIR+"/observer.txt",ex.GetType().Name+": "+ex.Message);
}
};
UnityEditor.EditorApplication.update+=observe;
ui.PlayLive();
return ui.LiveTime?"loading":"play rejected";
'''


def console():
    return MCP(timeout=20).tool('read_console',action='get',types=['error','warning'],count=80,format='plain',include_stacktrace=False)['data']


def run(args):
    out=args.output.resolve()
    if out.exists() or not out.is_relative_to(ROOT.parents[1]) or out.is_relative_to(ROOT):
        raise ValueError('Use a fresh private directory in _work outside the checkout')
    if args.original.resolve()==ROOT or not sys.flags.isolated or not sys.dont_write_bytecode:
        raise ValueError('Use python -I -B on a feature copy only')
    project=MCP().resource('mcpforunity://project/info')['data']
    if Path(project['projectRoot']).resolve()!=ROOT or MCP().resource('mcpforunity://instances')['instance_count']!=1:
        raise RuntimeError('Expected one connected feature Editor')
    before=code(READY)
    if before!={'scene':SCENE,'dirty':False,'count':1,'playing':False,'armed':False,'auto':False,'reload':False,'scan':False}:
        raise RuntimeError(before)
    # This runner reuses the connected Editor. Windows can reclaim resident pages;
    # keep an emergency commit reserve instead of waiting on available RAM.
    if memory()[1]<512:
        raise MemoryError('Windows commit exhausted: '+str(memory()))
    probe=''
    if args.probe:
        if args.auto or not args.fixed or args.seconds>=145:
            raise ValueError('Use --probe only for short fixed diagnostic runs, never the finished video')
        t,x,y=args.probe
        if not (0<=t<args.seconds and 0<=x<=1 and 0<=y<=1):
            raise ValueError('Expected a time within the performance and normalized viewport coordinates')
        body=(HERE/'offline_rig/InspectLiveShot.cs.txt').read_text(encoding='utf-8')
        probe=f'if(d._liveCurrentTime>={t}f && !System.IO.File.Exists(OUTDIR+"/surface.json")){{\n'+body.replace('SHOT_X',f'{x}f').replace('SHOT_Y',f'{y}f')+'\n}'
    encoder=None
    if args.auto:
        exe=Path(shutil.which('ffmpeg')).resolve(strict=True)
        if exe.name.lower()!='ffmpeg.exe' or exe.is_relative_to(ROOT.parents[1]):
            raise ValueError('Use an installed FFmpeg outside the workspace')
        encoder=exe.as_posix()
    # Compile the MCP expressions without running their Play-only branches.
    def invoke(text):
        return code(text.replace('SHOT_CHECK',probe).replace('NO_LISTENER',json.dumps(args.fixed or args.benchmark))
                    .replace('BENCHMARK',json.dumps(args.benchmark))
                    .replace('FIXED_OUTPUT','OUTDIR' if args.fixed else 'null')
                    .replace('FIXED_ENCODER',json.dumps(encoder))
                    .replace('TINT_INDEX',str(args.tint//25))
                    .replace('SHADOWS_OFF',json.dumps(args.shadows_off))
                    .replace('FIXED_SAMPLES','new int[]{'+','.join(map(str,args.frames))+'}' if args.frames else 'null')
                    .replace('OUTDIR',json.dumps(out.as_posix())))
    for action in (BROWSE,PREPARE,PLAY):
        if invoke(action) not in ('waiting','not armed'):
            raise RuntimeError('Unexpected preflight')
    out.mkdir(parents=True)
    done=threading.Event()
    low=threading.Event()
    minimum=memory()
    stop_reason=None
    disk_floor=(128 if args.frames else 256 if args.auto else 1024)*2**20
    if shutil.disk_usage(out).free<disk_floor:
        raise OSError('Insufficient disk reserve for the selected capture mode')
    def monitor():
        nonlocal stop_reason
        while not done.wait(.5):
            minimum[:]=list(map(min,minimum,memory()))
            if minimum[1]<512 or shutil.disk_usage(out).free<disk_floor:
                stop_reason='commit' if minimum[1]<512 else 'disk'
                low.set()
                reconnect('if(Config.LocalRehearsal) UnityEditor.EditorApplication.isPlaying=false;return true;')
                return
    with ExitStack() as stack:
        configs=[ROOT/'Config.json',args.original.resolve(strict=True)/'Config.json']
        for file in configs:
            lock(stack,file)
        data=Path(json.loads(configs[0].read_text('utf-8-sig'))['MainPath']).resolve(strict=True)
        protected=configs+[data/'master/master.mdb',data/'meta',ROOT/SCENE]
        protected+=list((ROOT/'Assets/Scripts').rglob('*.cs'))+list((ROOT/'Assets/Editor').rglob('*.cs'))
        frozen={p:digest(p) for p in protected}
        if args.auto:
            check=code((HERE/'offline_rig/AppearanceChecks.cs.txt').read_text(encoding='utf-8'))
            if not isinstance(check,list) or len(check)!=3:
                raise RuntimeError('Appearance preflight failed: '+str(check))
            (out/'appearance.json').write_text(json.dumps(check,indent=2))
            print('Appearance',check,flush=True)
        initial=console()
        samples=[]
        if memory()[1]<512 or code(READY)!=before:
            raise RuntimeError('Preflight changed')
        thread=threading.Thread(target=monitor,daemon=True)
        thread.start()
        try:
            print('Entering protected feature Play',memory(),flush=True)
            code(f'UnityEditor.SessionState.SetBool("{FLAG}",true);UnityEditor.EditorApplication.isPlaying=true;return true;')
            end=time.monotonic()+150
            while True:
                time.sleep(2)
                if low.is_set() or time.monotonic()>end:
                    raise RuntimeError('Startup stopped: memory or deadline')
                if not reconnect('return Config.LocalRehearsal && UnityEditor.EditorApplication.isPlaying && UmaViewerMain.Instance && UmaViewerMain.Instance.InitializationComplete;'):
                    continue
                library=invoke(BROWSE)
                if library!='waiting':
                    break
            if not isinstance(library,dict) or library['role']!=18:
                raise RuntimeError(library)
            (out/'library.json').write_text(json.dumps(library,indent=2))
            time.sleep(1)
            ui=invoke(PREPARE)
            print('Roster',ui,flush=True)
            if not isinstance(ui,dict):
                raise RuntimeError(ui)
            (out/'ui.json').write_text(json.dumps(ui,indent=2))
            time.sleep(1)
            try:
                status=invoke(PLAY)
            except Exception as error:
                if 'disconnect' not in str(error).lower() and not isinstance(error,TimeoutError):
                    raise
                # Never repeat a Play request after losing its acknowledgement.
                status='loading'
            print('Play',status,flush=True)
            if status!='loading':
                raise RuntimeError(status)
            end=time.monotonic()+(900 if args.fixed else 420)
            path=out/'live.jsonl'
            while not low.is_set() and time.monotonic()<end:
                time.sleep(2)
                if path.exists() and time.time()-path.stat().st_mtime>40:
                    raise RuntimeError('Live clock stopped advancing')
                if args.fixed and (out/'fixed-fps.txt').is_file() and samples:
                    if not path.is_file() or len(path.read_text().splitlines())==len(samples):
                        break
                if (out/'observer.txt').is_file():
                    raise RuntimeError((out/'observer.txt').read_text()[:180])
                if not path.is_file():
                    continue
                data=path.read_text(encoding='utf-8-sig')
                if not data.endswith('\n'):
                    continue
                lines=data.splitlines()
                if len(lines)<=len(samples):
                    continue
                samples.extend(json.loads(line) for line in lines[len(samples):])
                sample=samples[-1]
                if len(samples)<5 or int(sample['live'])%15<2:
                    print('Live',sample['live'],'audio',sample['audio'],sample['names'],flush=True)
                if sample['song']!=1083 or sample['roles']!=18 or not sample['stage']:
                    raise RuntimeError('Incorrect performance')
                if sample['live']>=args.seconds and not (args.fixed and args.seconds==145):
                    time.sleep(1)
                    break
            if low.is_set() or len(samples)<2 or samples[-1]['live']<args.seconds:
                raise RuntimeError('Playback incomplete')
        finally:
            done.set()
            thread.join(timeout=60)
            reconnect('if(Config.LocalRehearsal && UnityEditor.EditorApplication.isPlayingOrWillChangePlaymode) UnityEditor.EditorApplication.isPlaying=false;return true;')
            for attempt in range(45):
                time.sleep(1)
                try:
                    after=code(READY,10)
                    if not after['playing']:
                        break
                except Exception:
                    continue
            else:
                raise RuntimeError('Cannot confirm Edit mode')
            changed=[str(p) for p,h in frozen.items() if not p.is_file() or digest(p)!=h]
            result=dict(unchanged=not changed,changed=changed,restored=False,minimumMiB=minimum,
                        memoryStopped=stop_reason=='commit',stopReason=stop_reason,samples=len(samples))
            # Persist the file check before the reconnect; a lost acknowledgement must not erase it.
            (out/'files.json').write_text(json.dumps(result,indent=2))
            reconnect(f'if(UnityEditor.EditorApplication.isPlayingOrWillChangePlaymode)return false;UnityEditor.SessionState.EraseBool("{FLAG}");return true;')
            restored=reconnect(READY)==before
            result['restored']=restored
            (out/'cleanup.json').write_text(json.dumps(result,indent=2))
            print('Cleanup',result,flush=True)
            (out/'console.json').write_text(json.dumps(dict(before=initial,after=console()),indent=2),encoding='utf-8')
            if not restored or changed:
                raise RuntimeError('Check restoration receipt')


if __name__=='__main__':
    parser=argparse.ArgumentParser(description=__doc__)
    parser.add_argument('original',type=Path,nargs='?')
    parser.add_argument('output',type=Path,nargs='?')
    parser.add_argument('--seconds',type=int,default=140,choices=range(8,147))
    parser.add_argument('--probe',type=float,nargs=3,metavar=('SECONDS','X','Y'),help='inspect geometry at a normalized Game-view point (bottom left origin)')
    parser.add_argument('--tint',type=int,choices=(0,25,50,75,100),default=50,help='Models tab stage tint (%)')
    parser.add_argument('--shadows-off',action='store_true',help='Disable imported model shadows via Custom models')
    parser.add_argument('--frames',type=int,nargs='+',help='only save these 30 Hz frames in a short fixed comparison')
    mode=parser.add_mutually_exclusive_group()
    mode.add_argument('--fixed',action='store_true',help='render each 30 Hz frame and audio block offline')
    mode.add_argument('--benchmark',action='store_true',help='measure ordinary playback without frame capture')
    mode.add_argument('--auto',action='store_true',help='run 1083, verify and encode a fresh 1080p30 recording')
    args=parser.parse_args()
    if args.frames and (not args.fixed or args.seconds>30 or len(args.frames)>12 or
                        any(n<0 or n>=30*args.seconds for n in args.frames)):
        parser.error('Use --fixed --seconds 8..30 and up to 12 valid frame indices')
    if args.auto:
        if not sys.flags.isolated or not sys.dont_write_bytecode or not (ROOT/'.git').is_file():
            parser.error('Use python -I -B from the feature worktree, not the original checkout')
        primary=subprocess.check_output(['git','-c','safe.directory='+ROOT.as_posix(),'-C',str(ROOT),
                                         'rev-parse','--path-format=absolute','--git-common-dir'],text=True).strip()
        args.original=Path(primary).parent.resolve(strict=True)
        args.output=ROOT.parents[1]/'live1083'/time.strftime('automatic-%Y%m%d-%H%M%S')
        args.fixed=True
        args.seconds=145
        # Two bounded H.264 copies, PCM, PNG controls and a final reserve. No per-frame files on exFAT.
        if not all(shutil.which(s) for s in ('ffmpeg','ffprobe')) or shutil.disk_usage(ROOT).free<2**30:
            parser.error('FFmpeg, FFprobe and 1 GiB free disk required')
        import cv2  # Detect missing video decoder before running a full concert.
        print('Output',args.output,'available MiB',memory(),flush=True)
        if args.original==ROOT or not (args.original/'Config.json').is_file():
            parser.error('Original checkout must be separate and have a config to lock')
        if code('return UnityEngine.Screen.width==1920 && UnityEngine.Screen.height==1080 && UnityEngine.SystemInfo.supportsAsyncGPUReadback;') is not True:
            parser.error('The feature Game view must support 1920x1080 asynchronous capture')
    elif args.original is None or args.output is None:
        parser.error('Specify both paths, or use --auto')
    run(args)
    if args.auto:
        if shutil.disk_usage(args.output).free<(args.output/'picture.mp4').stat().st_size+256*2**20:
            raise OSError('Capture preserved; not enough disk for the audio mux and reserve')
        runpy.run_path(str(HERE/'review_rehearsal.py'))['review'](args.output,args.output/'review')
