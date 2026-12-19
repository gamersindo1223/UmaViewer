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
BROWSE = (HERE/'offline_rig/BrowserChecks.cs.txt').read_text(encoding='utf-8')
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
var browser=ui.CustomModels.transform;
var world=GameObject.Find("CustomModelViewport");
if(!world || !world.GetComponentsInChildren<Renderer>().Any(p=>p.enabled&&p.isVisible))return "no visible custom renderer";
var modelId=world.transform.GetChild(0).name;
var game=browser.Find("Games/List/Viewport/Content").Cast<Transform>().Single(t=>t.GetComponent<UmaUIContainer>().ToggleImage.enabled).name;
var chosen=browser.Find("ActiveModel").GetComponent<UnityEngine.UI.Text>().text.Substring("Active: ".Length);
// GraphicRaycaster ignores newly created graphics until they have a rendered depth.
var group=browser.Find("Games/List/Viewport/Content/"+game);
var character=browser.Find("Characters/List/Viewport/Content/"+modelId);
var hitTests=new System.Collections.Generic.List<string>();
foreach(var item in new[]{group.GetComponent<UmaUIContainer>().Button,character.GetComponent<UmaUIContainer>().Button,group.Find("Favorite").GetComponent<UnityEngine.UI.Button>()}){
    var rect=(RectTransform)item.transform;
    var ev=UnityEngine.EventSystems.EventSystem.current;
    var pointer=new UnityEngine.EventSystems.PointerEventData(ev){position=UnityEngine.RectTransformUtility.WorldToScreenPoint(null,rect.TransformPoint(rect.rect.center))};
    var hits=new System.Collections.Generic.List<UnityEngine.EventSystems.RaycastResult>();
    ev.RaycastAll(pointer,hits);
    string hit=hits.Count==0?"no hit":UnityEditor.AnimationUtility.CalculateTransformPath(hits[0].gameObject.transform,ui.canvasScaler.transform);
    hitTests.Add(hit);
    if(hits.Count==0 || hits[0].gameObject.GetComponentInParent<UnityEngine.UI.Button>()!=item)return "blocked strip: "+item.transform.parent.name+" at "+pointer.position+" hit "+hit;
}
browser.Find("Type/Unload").GetComponent<UnityEngine.UI.Button>().onClick.Invoke();
if(world.activeSelf || browser.Find("ActiveModel").gameObject.activeSelf)return "unload failed";
var tabs=ui.canvasScaler.transform.Find("UI/TopBar/Scroll View/Viewport/Content");
tabs.Find("Shows").GetComponent<UnityEngine.UI.Button>().onClick.Invoke();
ui.LiveMode=1;
typeof(UmaViewerUI).GetMethod("ShowLiveSelectPanel",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic).Invoke(ui,new object[]{song});
if(ui.LiveMode!=1 || ui.CustomModels.gameObject.activeSelf || !ui.LiveSelectPannel.activeInHierarchy)return "Full Live handoff failed";
var recommended=ui.LiveSelectList.content.Find("UseNativeRecommendedRoster").GetComponent<UnityEngine.UI.Button>();
if(!recommended.interactable || recommended.GetComponentInChildren<UnityEngine.UI.Text>().text!="Use recommended")return "recommended cast unavailable or mislabeled";
recommended.onClick.Invoke();
var panel=ui.LiveSelectPannel.transform;
var tab=panel.Find("LiveModelsTab").GetComponent<UnityEngine.UI.Button>();
var castAction=tab.GetComponentInChildren<UnityEngine.UI.Text>();
if(!tab.isActiveAndEnabled || castAction.text!="Use custom cast")return "wrong initial action: "+castAction.text;
tab.onClick.Invoke();
var grid=panel.Find("LiveModels");
if(!grid.gameObject.activeInHierarchy || !browser.gameObject.activeInHierarchy)return "modal browser failed";
tabs.Find("Custom Models").GetComponent<UnityEngine.UI.Button>().onClick.Invoke();
if(!browser.gameObject.activeInHierarchy)return "top tab failed to focus";
var tint=grid.Find("CustomStageTint").GetComponent<UnityEngine.UI.Dropdown>();
var shadows=grid.Find("CustomShadows").GetComponent<UnityEngine.UI.Button>();
if(!shadows.isActiveAndEnabled)return "missing shading tab";
if(Gallop.Live.OfflineLiveVisual.Shadows)shadows.onClick.Invoke();
if(Gallop.Live.OfflineLiveVisual.Shadows)return "shadow toggle did not disable";
if(!SHADOWS_OFF)shadows.onClick.Invoke();
if(Gallop.Live.OfflineLiveVisual.Shadows==SHADOWS_OFF)return "shadow setting failed";
var controls=grid.GetComponentsInChildren<UnityEngine.UI.Button>().Where(b=>b.name.StartsWith("ModelSlot")).ToArray();
if(controls.Length!=18)return "missing slot controls: "+controls.Length;
tint.value=TINT_INDEX;
if(ui.LiveMode!=1 || Gallop.Live.OfflineLiveVisual.StageTint!=TINT_INDEX/4f)return "tint selection failed";
var target=grid.Find("Target").GetComponent<UnityEngine.UI.Text>();
bool Count(int n)=>target.text.EndsWith(n+"/18 Custom") && castAction.text=="Use native cast";
if(!Count(3))return "wrong initial assignments";
controls[16].onClick.Invoke();
if(!target.text.Contains("Slot 17"))return "slot targeting failed";
var row=browser.Find("Games/List/Viewport/Content/"+game).GetComponent<UmaUIContainer>();
row.Button.onClick.Invoke();
var selected=browser.Find("Characters/List/Viewport/Content/"+modelId).GetComponent<UmaUIContainer>();
selected.Button.onClick.Invoke();
if(!target.text.Contains("Slot 18") || !Count(4) || !controls[16].transform.Find("Label").GetComponent<UnityEngine.UI.Text>().text.Contains(chosen))return "assignment or advance failed";
selected.Button.onClick.Invoke();
if(!Count(5) || !target.text.Contains("Slot 01"))return "role 18 wrap failed";
controls[16].transform.Find("Remove").GetComponent<UnityEngine.UI.Button>().onClick.Invoke();
if(!Count(4) || controls[16].transform.Find("Remove").gameObject.activeSelf)return "remove failed";
var cat=(Gallop.Live.OfflineCatalog)typeof(Gallop.Live.OfflineLiveVisual).GetMethod("LocalCatalog",System.Reflection.BindingFlags.Static|System.Reflection.BindingFlags.NonPublic).Invoke(null,null);
var selectors=ui.LiveSelectList.content.GetComponentsInChildren<LiveCharacterSelect>();
var plans=selectors.Select(s=>s.ActorPlan).ToArray();
var nativeList=ui.LiveSelectList.GetComponent<CanvasGroup>();
var draft=Enumerable.Range(1,18).Select(i=>cat.Select(i,1083)?.model).ToArray();
for(int n=0;n<2;n++){
    tab.onClick.Invoke();
    if(castAction.text!="Use custom cast" || grid.gameObject.activeSelf || browser.gameObject.activeSelf || !nativeList.blocksRaycasts || !nativeList.interactable || nativeList.alpha!=1 || Enumerable.Range(1,18).Any(i=>cat.Select(i,1083)!=null))return "native cast was not restored";
    tab.onClick.Invoke();
    if(!Count(4) || !grid.gameObject.activeInHierarchy || !browser.gameObject.activeInHierarchy || nativeList.blocksRaycasts || !draft.SequenceEqual(Enumerable.Range(1,18).Select(i=>cat.Select(i,1083)?.model)) || !plans.SequenceEqual(selectors.Select(s=>s.ActorPlan)))return "custom selections lost on toggle";
}
grid.Find("NativeModels").GetComponent<UnityEngine.UI.Button>().onClick.Invoke();
if(!Count(0))return "clear all failed";
grid.Find("ResetModels").GetComponent<UnityEngine.UI.Button>().onClick.Invoke();
var labels=controls.Where(b=>b.transform.Find("Remove").gameObject.activeSelf).Select(b=>b.transform.Find("Label").GetComponent<UnityEngine.UI.Text>().text).ToList();
if(!Count(3) || labels.Count!=3 || cat.Select(1,1083)?.model!="Ellen" || cat.Select(2,1083)?.model!="Miku" || cat.Select(3,1083)?.model!="MioHonda" || cat.Select(18,1083)!=null)return "unexpected defaults: "+string.Join(",",labels);
var reference=typeof(UmaViewerUI).GetField("currentNativeReference",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic).GetValue(ui);
if(reference==null) return "recommended roster not applied";
object outfits=null;
if(CHECK_OUTFITS && !string.IsNullOrWhiteSpace(c.external_game_datapath["cgss"])){
    var cast=ui.LiveSelectList.content.GetComponentsInChildren<LiveCharacterSelect>();
    var native=cast.Select(m=>m.ActorPlan).ToArray();
    var list=browser.Find("Characters/List/Viewport/Content");
    var mio=list.Find("MioHonda");
    if(!mio || mio.GetComponent<UmaUIContainer>().Name!="[0234] Mio Honda" || list.Cast<Transform>().Count(t=>t.GetComponent<UmaUIContainer>().Name.StartsWith("[0234] "))!=1)return "Mio grouping failed";
    var sync=browser.Find("Characters/CgssFaceSync").GetComponent<UnityEngine.UI.Button>();
    if(!sync.isActiveAndEnabled || !Gallop.Live.OfflineLiveVisual.CgssFaceSync || !sync.GetComponentInChildren<UnityEngine.UI.Text>().text.EndsWith(": On"))return "CGSS sync must start on";
    sync.onClick.Invoke();
    if(Gallop.Live.OfflineLiveVisual.CgssFaceSync || !sync.GetComponentInChildren<UnityEngine.UI.Text>().text.EndsWith(": Off"))return "CGSS disable failed";
    sync.onClick.Invoke();
    if(!Gallop.Live.OfflineLiveVisual.CgssFaceSync)return "CGSS toggle failed";
    var initial=cat.Select(3,1083);
    var outfit=controls[2].transform.Find("Outfit").GetComponent<UnityEngine.UI.Button>();
    if(!outfit.isActiveAndEnabled)return "missing slot outfit control";
    outfit.onClick.Invoke();
    var dress=list.Find("local_cgss_cgss_0234_3001");
    if(!dress || !list.Find("local_cgss_cgss_0234_0002") || list.Find("local_cgss_cgss_0270_3606"))return "incorrect Mio outfit choices";
    var name=dress.GetComponent<UmaUIContainer>().Name;
    int total=list.childCount;
    dress.GetComponent<UmaUIContainer>().Button.onClick.Invoke();
    var pick=cat.Select(3,1083);
    if(pick?.model!="local_cgss_cgss_0234_3001" || !target.text.Contains("Slot 04") || !Count(3))return "slot outfit failed: "+browser.Find("Characters/Heading").GetComponent<UnityEngine.UI.Text>().text;
    controls[16].onClick.Invoke();
    list.Find("MioHonda/Outfits").GetComponent<UnityEngine.UI.Button>().onClick.Invoke();
    list.Find("local_cgss_cgss_0234_0002").GetComponent<UmaUIContainer>().Button.onClick.Invoke();
    if(cat.Select(17,1083)?.model!="local_cgss_cgss_0234_0002" || cat.Select(3,1083)!=pick || !native.SequenceEqual(cast.Select(m=>m.ActorPlan)))return "independent costumes or native cast failed";
    var flags=System.Reflection.BindingFlags.NonPublic;
    var driver=typeof(Gallop.Live.OfflineLiveVisual).Assembly.GetType("Gallop.Live.CgssLiveFace");
    foreach(var profile in new[]{initial,pick}){
        var copy=UnityEngine.Object.Instantiate(Gallop.Live.OfflineLiveVisual.LoadPrefab(profile));
        copy.SetActive(false);
        var input=UnityEngine.ScriptableObject.CreateInstance<Gallop.FaceDrivenKeyTarget>();
        try{
            var binding=driver.GetMethod("TryBind",flags|System.Reflection.BindingFlags.Static).Invoke(null,new object[]{copy.transform,profile});
            if(binding==null)return "CGSS bind failed: "+profile.model;
            var apply=driver.GetMethod("Apply",flags|System.Reflection.BindingFlags.Instance);
            Vector3[] Sample(){
                apply.Invoke(binding,new object[]{input});
                var bones=copy.GetComponentsInChildren<Transform>(true);
                return new[]{"Eye_up_01_L","Eye_up_01_R","Mouth_bottom_01_C"}.Select(n=>bones.Single(t=>t.name==n).localPosition).ToArray();
            }
            var rest=Sample();
            input.EyeMorphs.Add(new Gallop.FacialMorph{direction=true,index=(int)Gallop.Live.Cutt.LiveTimelineDefine.FacialEyeId.CloseA,presentedWeight=1});
            var wink=Sample();
            input.MouthMorphs.Add(new Gallop.FacialMorph{index=(int)Gallop.Live.Cutt.LiveTimelineDefine.FacialMouthId.TalkA_A_L,presentedWeight=1});
            var both=Sample();
            if(rest[0]==wink[0] || rest[1]!=wink[1] || rest[2]!=wink[2] || both[0]!=wink[0] || both[1]!=wink[1] || both[2]==rest[2])return "CGSS face layers not independent";
            input.EyeMorphs.Clear();input.MouthMorphs.Clear();
            if(!rest.SequenceEqual(Sample()))return "CGSS neutral not restored";
        }finally{UnityEngine.Object.Destroy(copy);UnityEngine.Object.Destroy(input);}
    }
    sync.onClick.Invoke();
    if(Gallop.Live.OfflineLiveVisual.CgssFaceSync)return "CGSS toggle stuck";
    outfits=new {idol="0234",count=total,personal=name,shared=cat.Select(17,1083).model,unchangedCast=native.Length,faceLayers=true};
    controls[16].transform.Find("Remove").GetComponent<UnityEngine.UI.Button>().onClick.Invoke();
    grid.Find("ResetModels").GetComponent<UnityEngine.UI.Button>().onClick.Invoke();
    if(cat.Select(3,1083)?.model!="MioHonda" || cat.Select(17,1083)!=null)return "outfit reset failed";
    outfit.onClick.Invoke();
}
UnityEngine.Canvas.ForceUpdateCanvases();
UnityEngine.ScreenCapture.CaptureScreenshot(OUTDIR+"/models.png");
var result=new {labels=labels,hitTests=hitTests,roles=controls.Length,castRoundTrips=2,outfits=outfits,stage=ui.isRequireStage,tint=Gallop.Live.OfflineLiveVisual.StageTint,shadows=Gallop.Live.OfflineLiveVisual.Shadows};
System.IO.File.WriteAllText(OUTDIR+"/cast-ready.json",Newtonsoft.Json.JsonConvert.SerializeObject(result));
return result;
'''
PLAY = '''
if(!Config.LocalRehearsal || !UnityEditor.EditorApplication.isPlaying) return "not armed";
var ui=UmaViewerUI.Instance;
if(!ui.LiveSelectPannel.transform.Find("LiveModels").gameObject.activeInHierarchy)return "custom cast not active";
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


def wait_for_png(path, stop, timeout=12):
    # CaptureScreenshot returns before the editor finishes the PNG. Never replay the click.
    end=time.monotonic()+timeout
    while not stop.is_set() and time.monotonic()<end:
        try:
            with path.open('rb') as image:
                if image.read(8)==b'\x89PNG\r\n\x1a\n':
                    image.seek(-12,os.SEEK_END)
                    if image.read()==b'\0\0\0\0IEND\xaeB`\x82':
                        return True
        except OSError:
            pass
        stop.wait(.2)
    return False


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
    def invoke(text, execute=code):
        return execute(text.replace('SHOT_CHECK',probe).replace('NO_LISTENER',json.dumps(args.fixed or args.benchmark))
                    .replace('BENCHMARK',json.dumps(args.benchmark))
                    .replace('CHECK_OUTFITS',json.dumps(args.browser_only))
                    .replace('FIXED_OUTPUT','OUTDIR' if args.fixed else 'null')
                    .replace('FIXED_ENCODER',json.dumps(encoder))
                    .replace('TINT_INDEX',str(args.tint//25))
                    .replace('SHADOWS_OFF',json.dumps(args.shadows_off))
                    .replace('FIXED_SAMPLES','new int[]{'+','.join(map(str,args.frames))+'}' if args.frames else 'null')
                    .replace('OUTDIR',json.dumps(out.as_posix())))
    browse,prepare,play=BROWSE,PREPARE,PLAY
    if getattr(args,'aria',False) or getattr(args,'gmdl',False):
        fixture='Aria1083.cs.txt' if args.aria else 'Gmdl1083.cs.txt'
        select,observe=(HERE/'offline_rig'/fixture).read_text(encoding='utf-8').split('// Observe the selected performer')
        prepare=prepare.replace('UnityEngine.Canvas.ForceUpdateCanvases();',select+'UnityEngine.Canvas.ForceUpdateCanvases();')
        play=play.replace('if(d._liveCurrentTime<next) return;', 'if(d._liveCurrentTime<next) return;'+observe)
    if args.emu_1156:
        check=(HERE/'offline_rig/Emu1156.cs.txt').read_text(encoding='utf-8')
        browse,prepare=(check.replace('STANDALONE',flag) for flag in ('true','false'))
    def select_once(action, receipt):
        try:
            return invoke(action)
        except Exception as exc:
            lost = isinstance(exc,TimeoutError) or any(s in str(exc).lower() for s in ('disconnect','timeouterror','timed out'))
            if not lost:
                raise
            # A synchronous cache scan can outlast the bridge heartbeat. Never repeat a click.
            if not reconnect('return Config.LocalRehearsal && UnityEditor.EditorApplication.isPlaying;') or not (out/receipt).is_file():
                raise
            return json.loads((out/receipt).read_text('utf-8-sig'))

    imports = []
    if args.local_readers:
        test=(HERE/'offline_rig/LocalReaderChecks.cs.txt').read_text(encoding='utf-8')
        cases=runpy.run_path(str(ROOT/'tools/model_import/check.py'))['SAMPLES']
        if args.portraits:
            cases={'honkai': (None,'character_art_theherta_00'),
                   'wuwa': (None,'Aki_Character_Role_FemaleM_LinNai_R2T1LinnaeaMd20011_Model_R2T1LinnaeaMd20011'),
                   'silver-palace': cases['silver-palace'],
                   'zzz': (None,'Avatar_Female_Size01_AriaIdol_Model')}
        for tag,(_,entry) in cases.items():
            if args.games and tag not in args.games:
                continue
            key=hashlib.sha256(entry.encode()).hexdigest()[:24].upper()
            body=test.replace('GAME_KEY',json.dumps(tag)).replace('MODEL_ID',json.dumps(entry)).replace('PACKAGE_ID',json.dumps(key))
            imports.append((tag,body))
        if not imports:
            raise ValueError('Choose zzz, honkai, wuwa or silver-palace')
    if args.game_data:
        base=args.game_data.resolve(strict=True)
        test=(HERE/'offline_rig/GameDataChecks.cs.txt').read_text(encoding='utf-8')
        private=ROOT.parent/'UmaViewerModelData'
        for tag,model,data,assets in [
            ('honkai','kafka','zzz/Star Rail Games',private/'StarRail/cache'),
            ('wuwa','yangyang','zzz/Wuthering Waves Game',private/'WuWa/cache'),
            ('silver-palace','hero_alf','zzz/SilverPalaceGamesGlobal/Silver Palace',private/'SilverPalace/cache'),
            ('pjsk','pjsk_21','ProSek/cache/desktop/data','ProSek/cache/decoded_cache/unityfs'),
            ('cgss','cgss_0270_3606','Aidoru/viewer/Data','Aidoru/cache')]:
            if args.games and tag not in args.games:
                continue
            body=test.replace('GAME_KEY',json.dumps(tag)).replace('MODEL_ID',json.dumps(model))
            body=body.replace('DATA_PATH',json.dumps((base/data).as_posix())).replace('ASSET_PATH',json.dumps((base/assets).as_posix()))
            imports.append((tag,body))
    for action in (browse,prepare,play,*[body.replace('START_IMPORT','false') for _,body in imports[:1]]):
        if invoke(action, reconnect) not in ('waiting','not armed'):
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
                if imports:
                    results={}
                    for tag,body in imports:
                        if low.is_set():
                            raise RuntimeError('Stopped before '+tag)
                        if args.local_readers:
                            start=select_once(body.replace('START_IMPORT','true'),tag+'-selected.json')
                            print('Select',tag,start,flush=True)
                            if not isinstance(start,dict):
                                raise RuntimeError(start)
                            until=time.monotonic()+260
                            while not low.is_set() and time.monotonic()<until:
                                time.sleep(2)
                                result=invoke(body.replace('START_IMPORT','false'))
                                if result!='importing':
                                    break
                            else:
                                raise RuntimeError('Local reader stopped: '+tag)
                            if isinstance(result,dict):
                                result.update(start)
                        else:
                            result=select_once(body,tag+'-selected.json')
                        results[tag]=result
                        print('Import',tag,result,flush=True)
                        (out/'imports.json').write_text(json.dumps(results,indent=2))
                        time.sleep(1)
                        if not low.is_set():
                            code('if(!Config.LocalRehearsal || !UnityEditor.EditorApplication.isPlaying)return false;UmaViewerUI.Instance.CustomModels.transform.Find("Type/Unload").GetComponent<UnityEngine.UI.Button>().onClick.Invoke();return true;')
                    if low.is_set() or any(not isinstance(value,dict) or not wait_for_png(out/(tag+'.png'),low) for tag,value in results.items()):
                        raise RuntimeError('Incomplete model import check')
                    if args.portraits:
                        prepare_icon=(HERE/'offline_rig/PortraitChecks.cs.txt').read_text('utf-8')
                        if invoke(prepare_icon.replace('START_PREVIEW','true'))!='waiting for icon':
                            raise RuntimeError('Missing portrait test row')
                        until=time.monotonic()+170
                        while not low.is_set() and time.monotonic()<until:
                            time.sleep(2)
                            icon=invoke(prepare_icon.replace('START_PREVIEW','false'))
                            if icon=='waiting for icon': continue
                            if not isinstance(icon,dict): raise RuntimeError(icon)
                            time.sleep(2)
                            icon['visible']=invoke('''if(!Config.LocalRehearsal || !UnityEditor.EditorApplication.isPlaying)return -1;
var rows=UmaViewerUI.Instance.CustomModels.transform.Find("Characters/List/Viewport/Content");
ScreenCapture.CaptureScreenshot(OUTDIR+"/portrait.png");
return rows.GetComponentsInChildren<UnityEngine.UI.RawImage>().Count(i=>i.texture && !i.canvasRenderer.cull);''')
                            print('Background portrait',icon,flush=True)
                            (out/'icon.json').write_text(json.dumps(icon,indent=2))
                            if icon['visible']<1 or not wait_for_png(out/'portrait.png',low):
                                raise RuntimeError('Missing visible icons')
                            return
                        raise RuntimeError('Background preview stopped or timed out')
                    if args.local_readers and 'zzz' in results:
                        selected=select_once('''
if(!Config.LocalRehearsal || !UnityEditor.EditorApplication.isPlaying)return "not armed";
var ui=UmaViewerUI.Instance;
var song=UmaViewerMain.Instance.Lives.Single(e=>e.MusicId==1083);
ui.canvasScaler.transform.Find("UI/TopBar/Scroll View/Viewport/Content/Shows").GetComponent<UnityEngine.UI.Button>().onClick.Invoke();
ui.LiveMode=1;
typeof(UmaViewerUI).GetMethod("ShowLiveSelectPanel",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic).Invoke(ui,new object[]{song});
ui.LiveSelectList.content.Find("UseNativeRecommendedRoster").GetComponent<UnityEngine.UI.Button>().onClick.Invoke();
var cast=ui.LiveSelectList.content.GetComponentsInChildren<LiveCharacterSelect>();
var plans=cast.Select(s=>s.ActorPlan).ToArray();
var modal=ui.LiveSelectPannel.transform;
modal.Find("LiveModelsTab").GetComponent<UnityEngine.UI.Button>().onClick.Invoke();
var grid=modal.Find("LiveModels");
var role=grid.GetComponentsInChildren<UnityEngine.UI.Button>().Single(b=>b.name=="ModelSlot18");
role.onClick.Invoke();
var panel=ui.CustomModels.transform;
panel.Find("Games/List/Viewport/Content/ZZZ").GetComponent<UmaUIContainer>().Button.onClick.Invoke();
panel.Find("Characters/Search").GetComponent<UnityEngine.UI.InputField>().text="Yi Xuan";
var row=panel.Find("Characters/List/Viewport/Content/"+SELECTED);
if(!row || !row.gameObject.activeInHierarchy)return "missing cached ZZZ row";
row.GetComponent<UmaUIContainer>().Button.onClick.Invoke();
var label=role.transform.Find("Label").GetComponent<UnityEngine.UI.Text>().text;
if(!label.Contains("[ZZZ] Yi Xuan") || !grid.Find("Target").GetComponent<UnityEngine.UI.Text>().text.Contains("Slot 01") ||
    plans.Length!=18 || plans.Any(p=>p==null) || !plans.SequenceEqual(cast.Select(s=>s.ActorPlan)))return "ZZZ picker assignment failed";
var result=new {slot=18,label=label,unchangedCast=plans.Length};
System.IO.File.WriteAllText(OUTDIR+"/zzz-cast.json",Newtonsoft.Json.JsonConvert.SerializeObject(result));
return result;'''.replace('SELECTED',json.dumps(results['zzz']['model'])),'zzz-cast.json')
                        if not isinstance(selected,dict): raise RuntimeError(selected)
                        print('Live picker',selected,flush=True)
                        time.sleep(1)
                        code('if(!Config.LocalRehearsal || !UnityEditor.EditorApplication.isPlaying)return false; ScreenCapture.CaptureScreenshot('+json.dumps((out/'zzz-picker.png').as_posix())+'); return true;')
                        time.sleep(1)
                    return
                library=select_once(browse,'viewport-ready.json')
                if library!='waiting':
                    break
            if not isinstance(library,dict):
                raise RuntimeError(library)
            (out/'library.json').write_text(json.dumps(library,indent=2))
            time.sleep(1)
            ui=select_once(prepare,'cast-ready.json')
            print('Roster',ui,flush=True)
            if not isinstance(ui,dict):
                raise RuntimeError(ui)
            (out/'ui.json').write_text(json.dumps(ui,indent=2))
            time.sleep(1)
            if args.browser_only:
                if ui.get('outfits'):
                    size=reconnect('''if(!Config.LocalRehearsal || !UnityEditor.EditorApplication.isPlaying)return 0;
var list=UmaViewerUI.Instance.CustomModels.transform.Find("Characters/List/Viewport/Content");
var item=list.Find("local_cgss_cgss_0234_0002");
var icon=item?item.GetComponentInChildren<UnityEngine.UI.RawImage>():null;
return icon && icon.texture?icon.texture.width:0;''')
                    if size<=0: raise RuntimeError('Missing CGSS portrait')
                    print('CGSS portrait width',size,flush=True)
                native=invoke('''if(!Config.LocalRehearsal || !UnityEditor.EditorApplication.isPlaying)return false;
var ui=UmaViewerUI.Instance;
var button=ui.LiveSelectPannel.transform.Find("LiveModelsTab").GetComponent<UnityEngine.UI.Button>();
button.onClick.Invoke();
Canvas.ForceUpdateCanvases();
ui.LiveSelectList.verticalNormalizedPosition=0;
ScreenCapture.CaptureScreenshot(OUTDIR+"/native.png");
return ui.LiveSelectList.GetComponent<CanvasGroup>().blocksRaycasts && button.GetComponentInChildren<UnityEngine.UI.Text>().text=="Use custom cast";''')
                time.sleep(1)
                if not native or low.is_set() or not all((out/name).is_file() for name in ('library.png','models.png','native.png')):
                    raise RuntimeError('Incomplete browser check')
                return
            try:
                status=invoke(play)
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
                if (sample['song'],sample['roles'])!=((1156,10) if args.emu_1156 else (1083,18)) or not sample['stage']:
                    raise RuntimeError('Incorrect performance')
                if sample['live']>=args.seconds and not (args.fixed and args.seconds==145):
                    time.sleep(1)
                    break
            if low.is_set() or len(samples)<2 or samples[-1]['live']<args.seconds:
                raise RuntimeError('Playback incomplete')
            if args.emu_1156:
                visible=[s for s in samples if s['gates'][0]>=0]
                if not visible or any(s['vocals']!=4 or s['gates'][0]!=0 or s['names']!=['1:local_pjsk_pjsk_14(Clone)'] for s in visible):
                    raise RuntimeError('Incorrect Emu or vocal binding')
                if not any(s['visible'][0] and s['playing'] for s in visible) or len({str(s['wrists']) for s in visible})<2:
                    raise RuntimeError('Emu not visible or moving')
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
    parser.add_argument('--games',nargs='+',choices=('zzz','honkai','silver-palace','wuwa','cgss','pjsk'),help='restrict --local-readers or --game-data to these games')
    mode.add_argument('--local-readers',action='store_true',help='test selecting a non-sample model from each installed local catalog')
    mode.add_argument('--game-data',type=Path,metavar='WORKSPACE',help='check local readers and three model exports in guarded Play')
    mode.add_argument('--browser-only',action='store_true',help='check standalone and live selectors, then exit without starting the concert')
    mode.add_argument('--emu-1156',action='store_true',help='test Emu in the viewport and on the recommended 1156 roster')
    mode.add_argument('--benchmark',action='store_true',help='measure ordinary playback without frame capture')
    mode.add_argument('--aria',action='store_true',help='check cached ZZZ Aria lighting and handheld prop on 1083')
    mode.add_argument('--gmdl',action='store_true',help='check cached The Herta, Linnai and Argos together on 1083')
    mode.add_argument('--auto',action='store_true',help='run 1083, verify and encode a fresh 1080p30 recording')
    parser.add_argument('--portraits',action='store_true',help='check The Herta, Linnai, Argos, Aria Idol and a background Corin thumbnail')
    args=parser.parse_args()
    if args.portraits and (not args.local_readers or args.games): parser.error('Use --portraits with --local-readers only')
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
    if args.aria or args.gmdl:
        args.benchmark=True
    run(args)
    if args.gmdl:
        rows=[json.loads(line) for line in (args.output/'gmdl.jsonl').read_text('utf-8-sig').splitlines()]
        for slot in (1,2,3):
            group=[r for r in rows if r['slot']==slot]
            counts={k:len({r[k] for r in group}) for k in ('lit','mouth','rotation')}
            print('Slot',slot,'samples',len(group),'distinct',counts,flush=True)
            assert group and any(r['visible'] for r in group) and min(counts.values())>1, (slot,counts)
            assert all(r['shader']=='UmaViewer/Offline/GMDL' and r['roots'] and not r['gear'] for r in group)
    if args.aria:
        runpy.run_path(str(HERE/'check_zzz_live.py'))['check'](args.output)
    if args.auto:
        if shutil.disk_usage(args.output).free<(args.output/'picture.mp4').stat().st_size+256*2**20:
            raise OSError('Capture preserved; not enough disk for the audio mux and reserve')
        runpy.run_path(str(HERE/'review_rehearsal.py'))['review'](args.output,args.output/'review')
