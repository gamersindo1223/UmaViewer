using System;
using System.Collections.Generic;
using Gallop.Live;
using Gallop.Live.Cutt;
using Gallop.RenderPipeline;
using NUnit.Framework;
using UnityEngine;
using Object=UnityEngine.Object;

public sealed class LiveNativePostExtensionTimelineTests
{
    [Test]
    public void MissingInsetCurrentExitsOnlyFamilyAndNativeUngatedLateTracksStillEvaluate()
    {
        var owner=new GameObject("Extension timeline owner");var main=new GameObject("Extension main",typeof(Camera));var inset=new GameObject("Extension inset",typeof(Camera));var sheet=ScriptableObject.CreateInstance<LiveTimelineWorkSheet>();
        try
        {
            var quality=LiveNativeQualityContext.NativeDefault(new Vector2Int(1920,1080),false,false,false);
            using(var registry=new LiveCameraPostRegistry(owner,quality.PostQuality))
            {
                registry.Bind(main.GetComponent<Camera>(),LivePostCameraRole.Main);registry.Bind(inset.GetComponent<Camera>(),LivePostCameraRole.Inset,4);
                using(var session=LiveNativePostExtensionSession.Bind(registry,()=>main.GetComponent<Camera>(),null,quality))
                {
                    sheet.MultiCameraTransmittedLightDataList=new List<LiveTimelineMultiCameraTransmittedLightData>{
                        new LiveTimelineMultiCameraTransmittedLightData {MultiCameraNo=4,keys=new LiveTimelineKeyMultiCameraTransmittedLightDataList {thisList=new List<LiveTimelineKeyMultiCameraTransmittedLightData>()}},
                        new LiveTimelineMultiCameraTransmittedLightData {MultiCameraNo=4,keys=new LiveTimelineKeyMultiCameraTransmittedLightDataList {thisList=new List<LiveTimelineKeyMultiCameraTransmittedLightData>{new LiveTimelineKeyMultiCameraTransmittedLightData {attribute=(LiveTimelineKeyAttribute)65536,Intensity=9}}}}
                    };
                    sheet.VortexKeys=new LiveTimelineKeyVortexDataList {thisList=new List<LiveTimelineKeyVortexData>{new LiveTimelineKeyVortexData {IsEnable=true,RotVolume=.3f}}};
                    sheet.ToneCurveKeys=new LiveTimelineKeyToneCurveDataList {thisList=new List<LiveTimelineKeyToneCurveData>{new LiveTimelineKeyToneCurveData {IsEnable=true}}};
                    sheet.ExposureKeys=new LiveTimelineKeyExposureDataList {thisList=new List<LiveTimelineKeyExposureData>{new LiveTimelineKeyExposureData {IsEnable=true,Gain=2}}};
                    session.UpdateLate(sheet,0,TimelinePlayerMode.Default,true);
                    session.TryGet(inset.GetComponent<Camera>(),out var b);session.TryGet(main.GetComponent<Camera>(),out var a);
                    Assert.That(b.TransmittedLight.Enabled,Is.False);Assert.That(a.Vortex.Enabled,Is.True);
                    Assert.That(a.ToneCurve.Enabled,Is.False,"matching native callback writes only stack local");Assert.That(a.Exposure.Enabled,Is.False);
                    Assert.That(session.EvaluatedToneCurveCallbacks,Is.EqualTo(1));Assert.That(session.EvaluatedExposureCallbacks,Is.EqualTo(1));
                }
            }
        }
        finally{Object.DestroyImmediate(sheet);Object.DestroyImmediate(inset);Object.DestroyImmediate(main);Object.DestroyImmediate(owner);}
    }
    [Test]
    public void SparseDuplicateInsetTargetsApplyInSourceOrderAndUnrelatedCameraDoesNotChange()
    {
        var owner=new GameObject("Extension duplicate owner");var main=new GameObject("Extension main",typeof(Camera));var inset=new GameObject("Extension inset",typeof(Camera));var sheet=ScriptableObject.CreateInstance<LiveTimelineWorkSheet>();
        try
        {
            var quality=LiveNativeQualityContext.NativeDefault(new Vector2Int(1920,1080),false,false,false);
            using(var registry=new LiveCameraPostRegistry(owner,quality.PostQuality))
            {
                registry.Bind(main.GetComponent<Camera>(),LivePostCameraRole.Main);registry.Bind(inset.GetComponent<Camera>(),LivePostCameraRole.Inset,7);
                using(var session=LiveNativePostExtensionSession.Bind(registry,()=>main.GetComponent<Camera>(),null,quality))
                {
                    sheet.MultiCameraTransmittedLightDataList=new List<LiveTimelineMultiCameraTransmittedLightData>();
                    foreach(float intensity in new[]{.3f,.9f})sheet.MultiCameraTransmittedLightDataList.Add(new LiveTimelineMultiCameraTransmittedLightData {MultiCameraNo=7,keys=new LiveTimelineKeyMultiCameraTransmittedLightDataList {thisList=new List<LiveTimelineKeyMultiCameraTransmittedLightData>{new LiveTimelineKeyMultiCameraTransmittedLightData {attribute=(LiveTimelineKeyAttribute)65536,Intensity=intensity}}}});
                    session.UpdateLate(sheet,0,TimelinePlayerMode.Default,true);session.TryGet(inset.GetComponent<Camera>(),out var b);session.TryGet(main.GetComponent<Camera>(),out var a);
                    Assert.That(b.TransmittedLight.Intensity,Is.EqualTo(.9f));Assert.That(b.TransmittedLight.Enabled,Is.True);Assert.That(a.TransmittedLight.Enabled,Is.False);
                }
            }
        }
        finally{Object.DestroyImmediate(sheet);Object.DestroyImmediate(inset);Object.DestroyImmediate(main);Object.DestroyImmediate(owner);}
    }
}
