"""One local Full Live rehearsal through the feature Editor's real roster and Play controls."""
import argparse
from contextlib import ExitStack
import ctypes
import hashlib
import json
import os
from pathlib import Path
import runpy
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


READY = '''
var s=UnityEngine.SceneManagement.SceneManager.GetActiveScene();
return new {scene=s.path, dirty=s.isDirty, count=UnityEngine.SceneManagement.SceneManager.sceneCount,
    playing=UnityEditor.EditorApplication.isPlayingOrWillChangePlaymode, armed=Config.LocalRehearsal,
    auto=System.IO.File.Exists(UmaViewerMain.DebugLiveIdPath) || UmaViewerMain.DebugAutoLoadMusicId!=0,
    reload=UnityEditor.EditorSettings.enterPlayModeOptionsEnabled,
    scan=System.Environment.GetEnvironmentVariable(UmaViewerStartupOptions.DataOnlyEnvironment)=="1"};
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
if(ui.isRecordVMD || !ui.isRequireStage || ui.ModelSettings.IsHeadFix || ui.LiveMode!=1) return "need full mode, stage on, head lock and VMD off";
var show=typeof(UmaViewerUI).GetMethod("ShowLiveSelectPanel",System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance);
show.Invoke(ui,new object[]{song});
var recommended=ui.LiveSelectList.content.Find("UseNativeRecommendedRoster").GetComponent<UnityEngine.UI.Button>();
if(!recommended.interactable) return "recommended cast unavailable";
recommended.onClick.Invoke();
var panel=ui.LiveSelectPannel.transform;
var tab=panel.Find("LiveModelsTab").GetComponent<UnityEngine.UI.Button>();
tab.onClick.Invoke();
var grid=panel.Find("LiveModels");
var controls=grid.GetComponentsInChildren<UnityEngine.UI.Dropdown>();
if(controls.Length!=18) return "missing slot controls: "+controls.Length;
var last=controls[17];last.value=1;
if(last.value!=1 || ui.LiveMode!=1) return "role change failed";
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
return new {labels=labels,roles=controls.Length,stage=ui.isRequireStage};
'''
PLAY = '''
if(!Config.LocalRehearsal || !UnityEditor.EditorApplication.isPlaying) return "not armed";
var ui=UmaViewerUI.Instance;
ui.LiveSelectPannel.transform.Find("LiveModelsTab").GetComponent<UnityEngine.UI.Button>().onClick.Invoke();
// Keep observation on the game thread. Asset loading can outlast the MCP WebSocket heartbeat.
float next=0, nextImage=0;
bool started=false;
UnityEditor.EditorApplication.CallbackFunction observe=null;
observe=()=>{
try {
if(!UnityEditor.EditorApplication.isPlaying || !Config.LocalRehearsal){UnityEditor.EditorApplication.update-=observe;return;}
var d=Gallop.Live.Director.instance;
if(!d || !d._isLiveSetup) return;
if(!started) started=Gallop.Live.LiveRehearsalCapture.Begin(d,OUTDIR);
if(d._liveCurrentTime<next) return;
next=d._liveCurrentTime+.5f;
var names=new System.Collections.Generic.List<string>();
var wrists=new System.Collections.Generic.List<string>();
var gates=new System.Collections.Generic.List<int>();
var visible=new System.Collections.Generic.List<int>();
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
    foreach(var bone in model.GetComponentsInChildren<UnityEngine.Transform>(true))
        if(bone.name=="Bip001 L Hand" || bone.name=="Left_Wrist" || bone.name=="Wrist_L") wrists.Add(pivot.transform.InverseTransformPoint(bone.position).ToString("F4"));
}
var music=d.liveMusic.sourceList[0];
var frame=UnityEngine.Time.frameCount;
bool capture=d._liveCurrentTime>=nextImage;
if(capture){
    UnityEngine.ScreenCapture.CaptureScreenshot(OUTDIR+"/live-"+frame+".png");
    nextImage=d._liveCurrentTime+3;
}
var sample=new {frame=frame,capture=capture,song=d.live.MusicId,roles=d.NativeActors.Count,stage=d.RequireStage,live=d._liveCurrentTime,audio=music.time,playing=music.isPlaying,vocals=d.liveVocal.Count,names=names,wrists=wrists,gates=gates,visible=visible};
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
    if min(memory())<3072:
        raise MemoryError(memory())
    # Compile the MCP expressions without running their Play-only branches.
    def invoke(text):
        return code(text.replace('OUTDIR',json.dumps(out.as_posix())))
    for action in (PREPARE,PLAY):
        if invoke(action) not in ('waiting','not armed'):
            raise RuntimeError('Unexpected preflight')
    out.mkdir(parents=True)
    done=threading.Event()
    low=threading.Event()
    minimum=memory()
    def monitor():
        while not done.wait(.5):
            minimum[:]=list(map(min,minimum,memory()))
            if min(minimum)<2048:
                low.set()
                code('if(Config.LocalRehearsal) UnityEditor.EditorApplication.isPlaying=false;return true;')
                return
    with ExitStack() as stack:
        configs=[ROOT/'Config.json',args.original.resolve(strict=True)/'Config.json']
        for file in configs:
            lock(stack,file)
        data=Path(json.loads(configs[0].read_text('utf-8-sig'))['MainPath']).resolve(strict=True)
        protected=configs+[data/'master/master.mdb',data/'meta',ROOT/SCENE]
        protected+=list((ROOT/'Assets/Scripts').rglob('*.cs'))+list((ROOT/'Assets/Editor').rglob('*.cs'))
        frozen={p:digest(p) for p in protected}
        initial=console()
        samples=[]
        if min(memory())<3072 or code(READY)!=before:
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
                try:
                    ui=invoke(PREPARE)
                except (OSError,TimeoutError):
                    if code('return UmaViewerUI.Instance && UmaViewerUI.Instance.LiveSelectPannel.activeSelf;'):
                        raise
                    continue
                if ui!='waiting':
                    break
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
            end=time.monotonic()+420
            path=out/'live.jsonl'
            while not low.is_set() and time.monotonic()<end:
                time.sleep(2)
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
                if sample['live']>=args.seconds:
                    time.sleep(1)
                    break
            if low.is_set() or len(samples)<2 or samples[-1]['live']<args.seconds:
                raise RuntimeError('Playback incomplete')
        finally:
            done.set()
            thread.join(timeout=60)
            code('if(Config.LocalRehearsal && UnityEditor.EditorApplication.isPlayingOrWillChangePlaymode) UnityEditor.EditorApplication.isPlaying=false;return true;',100)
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
            code(f'UnityEditor.SessionState.EraseBool("{FLAG}");return true;')
            restored=code(READY)==before
            changed=[str(p) for p,h in frozen.items() if not p.is_file() or digest(p)!=h]
            result=dict(unchanged=not changed,changed=changed,restored=restored,minimumMiB=minimum,samples=len(samples))
            (out/'cleanup.json').write_text(json.dumps(result,indent=2))
            print('Cleanup',result,flush=True)
            (out/'console.json').write_text(json.dumps(dict(before=initial,after=console()),indent=2),encoding='utf-8')
            if not restored or changed:
                raise RuntimeError('Check restoration receipt')


if __name__=='__main__':
    parser=argparse.ArgumentParser(description=__doc__)
    parser.add_argument('original',type=Path)
    parser.add_argument('output',type=Path)
    parser.add_argument('--seconds',type=int,default=140,choices=range(8,147))
    run(parser.parse_args())
