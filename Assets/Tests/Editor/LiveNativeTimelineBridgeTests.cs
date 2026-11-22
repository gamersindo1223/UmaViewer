using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using Gallop.Live.Cutt;
using NUnit.Framework;
using UnityEngine;
using Object = UnityEngine.Object;

namespace UmaViewer.Fidelity.Tests
{
    public sealed class LiveNativeTimelineBridgeTests
    {
        [Test]
        public void NativeBgColorOneEmitsFullInfoForUnknownStageNamesWithoutRendererLookup()
        {
            var root = new GameObject("native colour bridge"); root.SetActive(false);
            var control = root.AddComponent<LiveTimelineControl>();
            var sheet = ScriptableObject.CreateInstance<LiveTimelineWorkSheet>();
            try
            {
                int[] layers = new int[25]; for (int i = 0; i < layers.Length; i++) layers[i] = i;
                control.NativeLayers = new Gallop.Live.LiveNativeModelLayerMap(layers, new[] { 1, 15, 16 });
                var group = new LiveTimelineBgColor1Data { name = "authored_stage_label_not_in_legacy_map", keys = new LiveTimelineKeyBgColor1DataList() };
                group.keys.Add(new LiveTimelineKeyBgColor1Data { frame = 0 });
                sheet.bgColor1List = new List<LiveTimelineBgColor1Data> { group };
                int calls = 0; control.OnUpdateBgColor1 += (ref BgColor1UpdateInfo info) => calls++;
                typeof(LiveTimelineControl).GetMethod("AlterUpdate_BgColor1", BindingFlags.NonPublic | BindingFlags.Instance).Invoke(control, new object[] { sheet, 0f });
                Assert.That(calls, Is.EqualTo(1));
            }
            finally { Object.DestroyImmediate(root); Object.DestroyImmediate(sheet); }
        }
        [Test]
        public void NativeEnvironmentAndParticleParameterFieldsRetainAllAuthoredValues()
        {
            var key = JsonUtility.FromJson<LiveTimelineKeyStageEnvironmentData>("{\"isValidMirror\":true,\"CharacterMirrorHead\":1048576,\"waterVOffset\":0.125,\"BaseFov\":47,\"ShiftPower\":0.4,\"IsShiftY\":true}");
            Assert.That((int)key.CharacterMirrorHead, Is.EqualTo(1048576)); Assert.That(key.waterVOffset, Is.EqualTo(.125f));
            Assert.That(key.BaseFov, Is.EqualTo(47)); Assert.That(key.IsShiftY, Is.True);
            var particle = JsonUtility.FromJson<ParticleParam>("{\"IsUpdateMainSimulationSpace\":true,\"IsSetAllMainSimulationSpace\":true,\"MainSimulationSpace\":1,\"EmissionRateOverTimeMultiplier\":7,\"ShapeScale\":{\"x\":2,\"y\":3,\"z\":4},\"IsUpdateRandomSeed\":true,\"RandomSeed\":1234}");
            Assert.That(particle.MainSimulationSpace, Is.EqualTo(ParticleParam.SimulationSpace.World));
            Assert.That(particle.IsSetAllMainSimulationSpace && particle.IsUpdateRandomSeed, Is.True);
            Assert.That(particle.ShapeScale, Is.EqualTo(new Vector3(2, 3, 4))); Assert.That(particle.RandomSeed, Is.EqualTo(1234));
        }
        [Test]
        public void NativeBridgeSourceOrdersWorksheetRegistrationAndEyePoseAndRetainsClockOwnership()
        {
            string path = Path.Combine(Application.dataPath, "Scripts/umamusume/Gallop/Live/Cutt/LiveTimelineControl.cs");
            string code = File.ReadAllText(path);
            Assert.That(code.IndexOf("PrepareNativeWorksheet(CurrentWorksheet)", StringComparison.Ordinal), Is.LessThan(code.IndexOf("MonitorSession?.EvaluateControls", StringComparison.Ordinal)));
            Assert.That(code, Does.Contain("value.LocalScale = previous.Value.LocalScale"));
            Assert.That(code, Does.Contain("OnUpdateNativeEyeCameraScale?.Invoke(actor, pose.Scale)"));
            Assert.That(code, Does.Contain("sequence.Sample(frame, liveTime, kTargetFpsF, sheet.timescaleKeys)"));
        }
    }
}
