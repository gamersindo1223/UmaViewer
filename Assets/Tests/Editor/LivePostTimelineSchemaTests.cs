using System;
using System.Collections.Generic;
using Gallop.Live.Cutt;
using NUnit.Framework;
using UnityEngine;
using Object = UnityEngine.Object;

public sealed class LivePostTimelineSchemaTests
{
    [Test]
    public void WorksheetHasEveryDispatchFieldWithNativeCarrierShape()
    {
        var fields = new Dictionary<string, Type>
        {
            { "colorCorrectionDataLists", typeof(List<LiveTimelineColorCorrectionData>) },
            { "preColorCorrectionDataLists", typeof(List<LiveTimelinePreColorCorrectionData>) },
            { "tiltShiftKeys", typeof(LiveTimelineKeyTiltShiftDataList) },
            { "multiCameraColorCorrectionDataLists", typeof(List<LiveTimelineMultiCameraColorCorrectionData>) },
            { "multiCameraTiltShiftDataLists", typeof(List<LiveTimelineMultiCameraTiltShiftData>) },
            { "globalFogDataLists", typeof(List<LiveTimelineGlobalFogData>) },
            { "postEffectDOFKeys", typeof(LiveTimelineKeyPostEffectDOFDataList) },
            { "postEffectBloomDiffusionKeys", typeof(LiveTimelineKeyPostEffectBloomDiffusionDataList) },
            { "radialBlurKeys", typeof(LiveTimelineKeyRadialBlurDataList) },
            { "postFilmKeys", typeof(LiveTimelineKeyPostFilmDataList) },
            { "postFilm2Keys", typeof(LiveTimelineKeyPostFilmDataList) },
            { "postFilm3Keys", typeof(LiveTimelineKeyPostFilmDataList) },
            { "postFilm1MultiCameraKeys", typeof(List<LiveTimelineMultiCameraPostFilmData>) },
            { "postFilm2MultiCameraKeys", typeof(List<LiveTimelineMultiCameraPostFilmData>) },
            { "postFilm3MultiCameraKeys", typeof(List<LiveTimelineMultiCameraPostFilmData>) },
            { "postEffectDOFMultiCameraKeys", typeof(List<LiveTimelineMultiCameraPostEffectDOFData>) },
            { "postEffectBloomDiffusionMultiCameraKeys", typeof(List<LiveTimelineMultiCameraPostEffectBloomDiffusionData>) },
            { "multiCameraRadialBlurDataLists", typeof(List<LiveTimelineMultiCameraRadialBlurData>) }
        };
        foreach (var item in fields)
        {
            var field = typeof(LiveTimelineWorkSheet).GetField(item.Key);
            Assert.That(field, Is.Not.Null, item.Key);
            Assert.That(field.FieldType, Is.EqualTo(item.Value), item.Key);
        }
        Assert.That(typeof(LiveTimelineKeyColorCorrectionData).BaseType, Is.EqualTo(typeof(LiveTimelineKey)),
            "October TDI28378 is a held key, not interpolated.");
        Assert.That(typeof(LiveTimelineKeyPreColorCorrectionData).BaseType, Is.EqualTo(typeof(LiveTimelineKeyColorCorrectionData)));
    }

    [Test]
    public void JsonKeepsMainColorGroupsPreExclusionsNativeListGatesAndInsetDestination()
    {
        var sheet = ScriptableObject.CreateInstance<LiveTimelineWorkSheet>();
        try
        {
            JsonUtility.FromJsonOverwrite("{\"targetCameraIndex\":3," +
                "\"colorCorrectionDataLists\":[{\"name\":\"ColorCorrection\",\"keys\":{\"_attribute\":1,\"_playMode\":1,\"thisList\":[{\"frame\":12,\"enable\":true,\"saturation\":0.375,\"mode\":1}]}}]," +
                "\"preColorCorrectionDataLists\":[{\"name\":\"PreColorCorrection\",\"keys\":{\"thisList\":[{\"frame\":9,\"enable\":true,\"excludeColorCorrectionCharacterFlags\":1048575,\"excludeColorCorrectionShadowFlags\":65}]}}]," +
                "\"multiCameraColorCorrectionDataLists\":[{\"MultiCameraNo\":4,\"keys\":{\"thisList\":[{\"frame\":7,\"enable\":true,\"saturation\":0.625}]}}]," +
                "\"globalFogDataLists\":[{\"keys\":{\"thisList\":[{\"frame\":6,\"attribute\":65536,\"useRadialDistance\":true,\"BlinkLightNameHash\":37,\"BlinkLightContainerIndex\":2}]}}]}", sheet);
            Assert.That(sheet.targetCameraIndex, Is.EqualTo(3));
            var color = sheet.colorCorrectionDataLists[0];
            Assert.That(color.name, Is.EqualTo("ColorCorrection"));
            Assert.That(color.keys.attribute, Is.EqualTo(LiveTimelineKeyDataListAttr.Disable));
            Assert.That(color.keys.playMode, Is.EqualTo(TimelineKeyPlayMode.LightOnly));
            Assert.That(color.keys.thisList[0].saturation, Is.EqualTo(.375f));
            Assert.That(color.keys.thisList[0].frame, Is.EqualTo(12));
            var pre = sheet.preColorCorrectionDataLists[0].keys.thisList[0];
            Assert.That(pre.excludeColorCorrectionCharacterFlags, Is.EqualTo(1048575u));
            Assert.That(pre.excludeColorCorrectionShadowFlags, Is.EqualTo(65u));
            Assert.That(sheet.multiCameraColorCorrectionDataLists[0].MultiCameraNo, Is.EqualTo(4));
            Assert.That(sheet.multiCameraColorCorrectionDataLists[0].keys.thisList[0].saturation, Is.EqualTo(.625f));
            var fog = sheet.globalFogDataLists[0].keys.thisList[0];
            Assert.That(fog.useRadialDistance, Is.True);
            Assert.That((int)fog.attribute, Is.EqualTo(LiveTimelineKeyGlobalFogData.ATTR_SYNC_BLINKLIGHT));
            Assert.That(fog.BlinkLightNameHash, Is.EqualTo(37));
            Assert.That(fog.BlinkLightContainerIndex, Is.EqualTo(2));
        }
        finally { Object.DestroyImmediate(sheet); }
    }
}
