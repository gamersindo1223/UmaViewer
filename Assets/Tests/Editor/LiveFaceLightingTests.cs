using System.Collections.Generic;
using System.Reflection;
using Gallop.Live;
using Gallop.Live.Cutt;
using NUnit.Framework;
using UnityEngine;
using Mode = Gallop.Live.Cutt.LiveTimelineDefine.FacialToonLightType;

public class LiveFaceLightingTests
{
    [Test]
    public void MotionGroupTargetsAllAuthoredSlotsRatherThanTheGroupOrdinal()
    {
        var settings = new LiveTimelineCharacterSettings { motionSequenceIndices = new[] { 2, 0, 1, 2, 0 } };
        Assert.That(settings.GetCharacterFlagFromMotionSequenceIndex(0), Is.EqualTo((1 << 1) | (1 << 4)));
        Assert.That(settings.GetCharacterFlagFromMotionSequenceIndex(2), Is.EqualTo((1 << 0) | (1 << 3)));
        Assert.That(settings.GetCharacterFlagFromMotionSequenceIndex(7), Is.Zero);
    }

    [Test]
    public void SerializedFaceGroupNamesAreRetainedInNativeOrder()
    {
        var keys = new LiveTimelineFacialToonData
        {
            centerKeys = new LiveTimelineKeyFacialToonDataList(), left1Keys = new LiveTimelineKeyFacialToonDataList(),
            motion19Keys = new LiveTimelineKeyFacialToonDataList()
        };
        var lists = keys.GetKeyListArray();
        Assert.That(lists.Length, Is.EqualTo(20));
        Assert.That(lists[0], Is.SameAs(keys.centerKeys));
        Assert.That(lists[1], Is.SameAs(keys.left1Keys));
        Assert.That(lists[19], Is.SameAs(keys.motion19Keys));
    }

    [Test]
    public void InterpolationPreservesCurrentLightModeAndUnwrappedAngles()
    {
        var current = new LiveTimelineKeyFacialToonData { CylinderBlend = 0.2f, EyeSaturation = 0.4f,
            OriginalDirectionalLightDir = new Vector3(350, 20, 0), UseOriginalDirectionalLight = Mode.Original };
        var next = new LiveTimelineKeyFacialToonData { CylinderBlend = 0.8f, EyeSaturation = 1f,
            OriginalDirectionalLightDir = new Vector3(10, 60, 20), UseOriginalDirectionalLight = Mode.FaceTrace };
        var result = LiveTimelineControl.InterpolateFacialToon(current, next, 0.5f);
        Assert.That(result.CylinderBlend, Is.EqualTo(0.5f));
        Assert.That(result.EyeSaturation, Is.EqualTo(0.7f));
        Assert.That(result.OriginalDirectionalLightDir, Is.EqualTo(new Vector3(180, 40, 10)));
        Assert.That(result.UseOriginalDirectionalLight, Is.EqualTo(Mode.Original));
    }

    [Test]
    public void LiveAngleUsesForwardWithoutCutInHalfTurn()
    {
        Vector3 result = LiveFaceLighting.ResolveDirection(Mode.Original, Vector3.zero, Quaternion.Euler(30, 90, 0), Vector3.left);
        Assert.That(Vector3.Distance(result, Vector3.forward), Is.LessThan(0.00001f));
    }

    [Test]
    public void FaceTraceTransformsTheAuthoredDirectionByHeadRotation()
    {
        Quaternion rotation = Quaternion.Euler(20, 60, -10);
        Vector3 angles = new Vector3(35, 70, 15);
        Vector3 expected = rotation * (Quaternion.Euler(angles) * Vector3.forward);
        Assert.That(Vector3.Distance(LiveFaceLighting.ResolveDirection(Mode.FaceTrace, angles, rotation, Vector3.back), expected), Is.LessThan(0.00001f));
    }

    [Test]
    public void OffModeUsesTheBodyDirectionAsFallback()
    {
        Vector3 direction = new Vector3(0.2f, 0.8f, -0.4f);
        Assert.That(LiveFaceLighting.ResolveDirection(Mode.Off, new Vector3(20, 70, 50), Quaternion.identity, direction), Is.EqualTo(direction));
    }

    [Test]
    public void LaterGlobalUpdatesCannotOverwriteAuthoredFaceDirection()
    {
        using (var fixture = new MaterialFixture())
        {
            var state = fixture.State;
            state.SetFacialToon(new FacialToonDataUpdateInfo { UseOriginalDirectionalLight = Mode.Original,
                OriginalDirectionalLightDir = new Vector3(20, 40, 0), CylinderBlend = 0.65f, NosePretenseThreshold = 0.2f }, null);
            Vector3 expected = Quaternion.Euler(20, 40, 0) * Vector3.forward;
            state.SetGlobalDirection(Vector3.left, null);
            state.SetGlobalDirection(Vector3.down, null);
            Assert.That(Vector3.Distance(fixture.Material.GetVector("_OriginalDirectionalLightDir"), expected), Is.LessThan(0.00001f));
            Assert.That(fixture.Material.GetFloat("_UseOriginalDirectionalLight"), Is.EqualTo(1f));
            Assert.That(fixture.Material.GetFloat("_CylinderBlend"), Is.EqualTo(0.65f));
            Assert.That(fixture.Material.GetFloat("_NoseVisibility"), Is.EqualTo(1f));
        }
    }

    [Test]
    public void OffModeWithoutGlobalDirectionDisablesOverrideAndLaterGlobalRestoresIt()
    {
        using (var fixture = new MaterialFixture())
        {
            fixture.State.SetFacialToon(new FacialToonDataUpdateInfo { UseOriginalDirectionalLight = Mode.Off }, null);
            Assert.That(fixture.Material.GetFloat("_UseOriginalDirectionalLight"), Is.Zero);
            fixture.State.SetGlobalDirection(Vector3.up, null);
            Assert.That(fixture.Material.GetFloat("_UseOriginalDirectionalLight"), Is.EqualTo(1f));
            Assert.That((Vector3)fixture.Material.GetVector("_OriginalDirectionalLightDir"), Is.EqualTo(Vector3.up));
        }
    }

    [Test]
    public void MissingFaceTrackDoesNotZeroAuthoredMaterialShaping()
    {
        using (var fixture = new MaterialFixture())
        {
            fixture.Material.SetFloat("_CylinderBlend", 0.42f);
            fixture.State.SetGlobalDirection(Vector3.left, null);
            Assert.That(fixture.Material.GetFloat("_CylinderBlend"), Is.EqualTo(0.42f));
        }
    }

    [Test]
    public void DispatcherUsesAuthoredGroupMappingAndHoldsMissingTracks()
    {
        var go = new GameObject("FacialToon dispatch test"); go.SetActive(false);
        var data = ScriptableObject.CreateInstance<LiveTimelineData>();
        var sheet = ScriptableObject.CreateInstance<LiveTimelineWorkSheet>();
        try
        {
            var control = go.AddComponent<LiveTimelineControl>();
            control.data = data;
            data.characterSettings = new LiveTimelineCharacterSettings { motionSequenceIndices = new[] { 1, 0, 1 } };
            sheet.facialToonSet = new LiveTimelineFacialToonData { left1Keys = new LiveTimelineKeyFacialToonDataList() };
            sheet.facialToonSet.left1Keys.Add(new LiveTimelineKeyFacialToonData { frame = 0, CylinderBlend = 0.2f, UseOriginalDirectionalLight = Mode.Original });
            sheet.facialToonSet.left1Keys.Add(new LiveTimelineKeyFacialToonData { frame = 10, CylinderBlend = 0.8f, interpolateType = LiveCameraInterpolateType.Linear });
            var received = new List<FacialToonDataUpdateInfo>();
            control.OnUpdateFacialToon += delegate (ref FacialToonDataUpdateInfo info) { received.Add(info); };
            var method = typeof(LiveTimelineControl).GetMethod("AlterUpdate_FacialToon", BindingFlags.Instance | BindingFlags.NonPublic);
            Assert.That(method, Is.Not.Null);
            method.Invoke(control, new object[] { sheet, 5 });
            Assert.That(received.Count, Is.EqualTo(1));
            Assert.That(received[0].CharacterPos, Is.EqualTo(5));
            Assert.That(received[0].CylinderBlend, Is.EqualTo(0.5f));
            method.Invoke(control, new object[] { sheet, 0 });
            Assert.That(received[1].CylinderBlend, Is.EqualTo(0.2f));
        }
        finally { Object.DestroyImmediate(go); Object.DestroyImmediate(sheet); Object.DestroyImmediate(data); }
    }

    private sealed class MaterialFixture : System.IDisposable
    {
        private readonly GameObject _go;
        public readonly Material Material;
        public readonly LiveFaceLighting State = new LiveFaceLighting();

        public MaterialFixture()
        {
            var shader = Shader.Find("Gallop/3D/Chara/ToonFace/FidelityTest");
            Assert.That(shader, Is.Not.Null);
            Material = new Material(shader);
            _go = new GameObject("Face material ownership test");
            var renderer = _go.AddComponent<MeshRenderer>();
            renderer.sharedMaterial = Material;
            State.Bind(new[] { renderer });
        }

        public void Dispose() { Object.DestroyImmediate(_go); Object.DestroyImmediate(Material); }
    }
}
