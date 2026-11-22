using System;
using Gallop.Live.Cutt;
using NUnit.Framework;
using UnityEngine;

public class LiveBgColor2SchemaTests
{
    [Test]
    public void TwoColorGroupUsesTheNativeKeyListOwner()
    {
        var field = typeof(LiveTimelineBgColor2Data).GetField("keys");
        Assert.That(field.FieldType, Is.EqualTo(typeof(LiveTimelineKeyBgColor2DataList)));
        Assert.That(field.FieldType.Assembly.GetName().Name, Is.EqualTo("umamusume"));
    }

    [Test]
    public void AuthoredTwoColorAndBlinkSyncFieldsSurviveWorksheetDeserialization()
    {
        var worksheet = ScriptableObject.CreateInstance<LiveTimelineWorkSheet>();
        var roundtrip = ScriptableObject.CreateInstance<LiveTimelineWorkSheet>();
        try
        {
            JsonUtility.FromJsonOverwrite("{\"bgColor2List\":[{\"name\":\"synthetic_two_color\",\"keys\":{\"thisList\":[{\"frame\":27,"
                + "\"color1\":{\"r\":0.12,\"g\":0.23,\"b\":0.34,\"a\":0.45},"
                + "\"color2\":{\"r\":0.56,\"g\":0.67,\"b\":0.78,\"a\":0.89},\"power\":2.25,"
                + "\"BlinkLightName\":\"synthetic_blink\",\"BlinkLightNameHash\":-731,\"BlinkLightContainerIndex\":3,"
                + "\"BlinkLightBrightnessPower\":1.75,\"IsSyncBlinkLightToColor1\":true,\"IsSyncBlinkLightToColor2\":false,"
                + "\"IsAdjustedBlinkLightColor\":true,\"f32\":-1}]}}]}", worksheet);
            JsonUtility.FromJsonOverwrite(JsonUtility.ToJson(worksheet), roundtrip);
            foreach (var sheet in new[] { worksheet, roundtrip })
            {
                Assert.That(sheet.bgColor2List.Count, Is.EqualTo(1));
                var group = sheet.bgColor2List[0];
                Assert.That(group.name, Is.EqualTo("synthetic_two_color"));
                var key = group.keys.thisList[0];
                Assert.That(key.frame, Is.EqualTo(27));
                Assert.That(key.color1, Is.EqualTo(new Color(.12f, .23f, .34f, .45f)));
                Assert.That(key.color2, Is.EqualTo(new Color(.56f, .67f, .78f, .89f)));
                Assert.That(key.power, Is.EqualTo(2.25f));
                Assert.That(key.BlinkLightName, Is.EqualTo("synthetic_blink"));
                Assert.That(key.BlinkLightNameHash, Is.EqualTo(-731));
                Assert.That(key.BlinkLightContainerIndex, Is.EqualTo(3));
                Assert.That(key.BlinkLightBrightnessPower, Is.EqualTo(1.75f));
                Assert.That(key.IsSyncBlinkLightToColor1, Is.True);
                Assert.That(key.IsSyncBlinkLightToColor2, Is.False);
                Assert.That(key.IsAdjustedBlinkLightColor, Is.True);
            }
        }
        finally { UnityEngine.Object.DestroyImmediate(worksheet); UnityEngine.Object.DestroyImmediate(roundtrip); }
    }
}
