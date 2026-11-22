using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Gallop.Live;
using Gallop.Live.Cutt;
using NUnit.Framework;
using UnityEngine;
using Object=UnityEngine.Object;

public sealed class LiveMonitorCameraTests
{
    [Serializable]private sealed class LegacyKeyHolder { public LiveTimelineKeyCameraPositionData key; }
    [Serializable]private sealed class MonitorKeyHolder { public LiveTimelineKeyMonitorCameraPositionData key; }
    [Test]
    public void NativeMonitorCullingFieldSerializesOnceWithoutChangingLegacyBase()
    {
        var legacy=JsonUtility.FromJson<LegacyKeyHolder>("{\"key\":{\"cullingMask\":123,\"cullingLayer\":8}}");
        Assert.That((int)legacy.key.cullingMask,Is.EqualTo(123));
        var holder=JsonUtility.FromJson<MonitorKeyHolder>("{\"key\":{\"cullingMask\":127,\"cullingLayer\":8,\"attribute\":0,\"enable\":true,\"fov\":30}}");
        Assert.That((int)holder.key.cullingMask,Is.EqualTo(127));
        holder.key.ApplyNativeCullingMigration();
        Assert.That((int)holder.key.cullingLayer,Is.EqualTo(127));
        Assert.That((int)holder.key.attribute,Is.EqualTo(unchecked((int)0x80020000)));
        holder.key.cullingMask=(LiveCameraCullingLayer)4;holder.key.ApplyNativeCullingMigration();
        Assert.That((int)holder.key.cullingLayer,Is.EqualTo(127));
        var json=JsonUtility.ToJson(holder);
        Assert.That(json.Split(new[]{"\"cullingMask\""},StringSplitOptions.None).Length-1,Is.EqualTo(1));
        Assert.That((int)legacy.key.cullingMask,Is.EqualTo(123),"Existing serialized main/inset key remains untouched.");
    }
    [Test]
    public void OrdinalCameraRoutingAndFractionalPoseDoNotReuseMainCameraContext()
    {
        var root=new GameObject("monitor pose");var one=new GameObject("first");var two=new GameObject("second");
        var sheet=ScriptableObject.CreateInstance<LiveTimelineWorkSheet>();
        try
        {
            var control=root.AddComponent<LiveTimelineControl>();
            var cameras=new[]{one.AddComponent<Camera>(),two.AddComponent<Camera>()};
            sheet.monitorCameraPosKeys=new List<LiveTimelineMonitorCameraPositionData>();
            sheet.monitorCameraLookAtKeys=new List<LiveTimelineMonitorCameraLookAtData>();
            for(int i=0;i<2;i++)
            {
                var position=new LiveTimelineMonitorCameraPositionData{name="deliberately same label"};
                position.keys.Add(new LiveTimelineKeyMonitorCameraPositionData{frame=0,enable=true,position=new Vector3(i*10,0,0),nearClip=1,farClip=100,fov=20,attribute=(LiveTimelineKeyAttribute)int.MinValue});
                position.keys.Add(new LiveTimelineKeyMonitorCameraPositionData{frame=60,enable=true,position=new Vector3(i*10+6,0,0),nearClip=2,farClip=200,fov=40,interpolateType=LiveCameraInterpolateType.Linear,attribute=(LiveTimelineKeyAttribute)int.MinValue});
                var look=new LiveTimelineMonitorCameraLookAtData{name="other label"};
                look.keys.Add(new LiveTimelineKeyMonitorCameraLookAtData{frame=0,position=new Vector3(i*10,0,10)});
                sheet.monitorCameraPosKeys.Add(position);sheet.monitorCameraLookAtKeys.Add(look);
            }
            var evaluator=new LiveMonitorCameraEvaluator(control,cameras);
            evaluator.Evaluate(sheet,30,29,30.5f/60,1,TimelinePlayerMode.Default,new LiveMonitorUsageState(2),true);
            Assert.That(cameras[0].transform.position.x,Is.EqualTo(3.05f).Within(1e-5));
            Assert.That(cameras[1].transform.position.x,Is.EqualTo(13.05f).Within(1e-5));
            Assert.That(cameras[0].fieldOfView,Is.EqualTo(30),"FOV uses integer-frame interpolation, unlike pose.");
            Assert.That(cameras[0].nearClipPlane,Is.EqualTo(1),"Near/far hold current key.");
            Assert.That(cameras[1].gameObject.activeSelf,Is.True);
        }
        finally{Object.DestroyImmediate(root);Object.DestroyImmediate(one);Object.DestroyImmediate(two);Object.DestroyImmediate(sheet);}
    }
    [Test]
    public void MonitorCameraSettingsDisablePostProcessingAndMsaaWithoutMainOwner()
    {
        var go=new GameObject("monitor settings");
        try
        {
            var camera=go.AddComponent<Camera>();
            new LiveMonitorCameraSettings{Near=1,Far=100,Fov=20,Rect=new Rect(0,0,1,1),LocalScale=Vector3.one,LocalRotation=Quaternion.identity}.Apply(camera);
            Assert.That(camera.allowMSAA,Is.False);
            var extra=go.GetComponent<UnityEngine.Rendering.Universal.UniversalAdditionalCameraData>();
            Assert.That(extra.renderPostProcessing,Is.False);Assert.That(extra.requiresDepthTexture,Is.False);
        }
        finally{Object.DestroyImmediate(go);}
    }
}
