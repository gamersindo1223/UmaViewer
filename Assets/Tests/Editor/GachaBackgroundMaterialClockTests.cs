using System;
using System.Collections.Generic;
using Gallop.CutIn.Cutt;
using NUnit.Framework;
using UnityEngine;
using Object = UnityEngine.Object;

namespace UmaViewer.Fidelity.Tests
{
    public class GachaBackgroundMaterialClockTests
    {
        readonly List<Object> objects = new List<Object>();
        readonly List<GachaPrefabTrack> tracks = new List<GachaPrefabTrack>();
        GameObject New(string name, Transform parent = null)
        {
            var go = new GameObject(name); objects.Add(go);
            if (parent != null) go.transform.SetParent(parent, false);
            return go;
        }
        [TearDown]
        public void Cleanup()
        {
            foreach (var track in tracks)
            {
                if (track.Root != null) Object.DestroyImmediate(track.Root);
                track.Dispose();
            }
            for (int i = objects.Count - 1; i >= 0; i--) if (objects[i] != null) Object.DestroyImmediate(objects[i]);
            tracks.Clear(); objects.Clear();
        }
        Renderer Renderer(GameObject root)
        {
            var material = new Material(Shader.Find("Sprites/Default")); objects.Add(material);
            var renderer = root.AddComponent<MeshRenderer>(); renderer.sharedMaterials = new[] { material, material };
            return renderer;
        }
        static MaterialPropertyBlock Block(Renderer renderer, int slot = -1)
        {
            var block = new MaterialPropertyBlock();
            if (slot < 0) renderer.GetPropertyBlock(block); else renderer.GetPropertyBlock(block, slot);
            return block;
        }
        [Test]
        public void ClockMergesWideAndNonemptySlotsWithoutMutatingMaterialOrShadowingEmptySlot()
        {
            var root = New("Clock"); var renderer = Renderer(root);
            var wide = new MaterialPropertyBlock(); wide.SetFloat("ExistingWide", 7); renderer.SetPropertyBlock(wide);
            var slot = new MaterialPropertyBlock(); slot.SetFloat("ExistingSlot", 9); renderer.SetPropertyBlock(slot, 1);
            var materials = renderer.sharedMaterials;
            using (var clock = new GachaBackgroundMaterialClock(root))
            {
                clock.SetTime(2.063334f);
                Assert.That(Block(renderer).GetFloat("_AppTime"), Is.EqualTo(2.063334f));
                Assert.That(Block(renderer).GetFloat("ExistingWide"), Is.EqualTo(7));
                Assert.That(Block(renderer, 0).isEmpty, Is.True);
                Assert.That(Block(renderer, 1).GetFloat("_AppTime"), Is.EqualTo(2.063334f));
                Assert.That(Block(renderer, 1).GetFloat("ExistingSlot"), Is.EqualTo(9));
                clock.SetTime(.5f);
                Assert.That(Block(renderer, 1).GetFloat("_AppTime"), Is.EqualTo(.5f));
                Assert.That(renderer.sharedMaterials, Is.EqualTo(materials));
                Assert.That(materials[0].HasProperty("_AppTime"), Is.False, "No HasProperty gate on native renderer uniforms.");
            }
            Assert.That(Block(renderer).HasFloat("_AppTime"), Is.False);
            Assert.That(Block(renderer).GetFloat("ExistingWide"), Is.EqualTo(7));
            Assert.That(Block(renderer, 1).HasFloat("_AppTime"), Is.False);
            Assert.That(Block(renderer, 1).GetFloat("ExistingSlot"), Is.EqualTo(9));
        }
        [Test]
        public void CliplessHiddenBackgroundStillGetsRawClockWithoutSeasideBehaviour()
        {
            var source = New("Native clipless source"); Renderer(source);
            var data = new TimelineBackGroundData { _keys = new TimelineKeyBackGroundDataList
            { _prefab = source, thisList = new List<TimelineKeyBackGroundData>
                { new TimelineKeyBackGroundData { _frame = 30, _visible = false, _isValidClip = true } } } };
            var track = new GachaPrefabTrack(data, New("Owner").transform); tracks.Add(track);
            track.Evaluate(.5f);
            Assert.That(track.Root.activeSelf, Is.False);
            Assert.That(Block(track.Root.GetComponent<Renderer>()).GetFloat("_AppTime"), Is.EqualTo(.5f));
            track.Evaluate(6.833335f);
            Assert.That(Block(track.Root.GetComponent<Renderer>()).GetFloat("_AppTime"), Is.EqualTo(6.833335f));
            Assert.That(Block(source.GetComponent<Renderer>()).isEmpty, Is.True);
            track.Reset(); Assert.That(Block(track.Root.GetComponent<Renderer>()).isEmpty, Is.True);
        }
        [Test]
        public void LoopClockIsNotApproximatedWithModuloOrRawTime()
        {
            var source = New("Loop source"); Renderer(source); var warnings = new List<string>();
            var data = new TimelineBackGroundData { _keys = new TimelineKeyBackGroundDataList
            { _prefab = source, thisList = new List<TimelineKeyBackGroundData>
                { new TimelineKeyBackGroundData { _frame = 0, _visible = true, IsTimeAnimationLoop = true } } } };
            var track = new GachaPrefabTrack(data, New("Owner").transform, warn: warnings.Add); tracks.Add(track);
            track.Evaluate(1); track.Evaluate(2);
            Assert.That(warnings.Count, Is.EqualTo(1));
            Assert.That(Block(track.Root.GetComponent<Renderer>()).HasFloat("_AppTime"), Is.False);
        }
        [Test]
        public void LateMaterialOverrideKeepsItsPropertiesWhileReceivingClock()
        {
            var renderer = Renderer(New("Clock"));
            using var clock = new GachaBackgroundMaterialClock(renderer.gameObject);
            clock.SetTime(1);
            var slot = new MaterialPropertyBlock(); slot.SetColor("_Color", Color.cyan); renderer.SetPropertyBlock(slot, 0);
            clock.SetTime(2);
            Assert.That(Block(renderer, 0).GetColor("_Color"), Is.EqualTo(Color.cyan));
            Assert.That(Block(renderer, 0).GetFloat("_AppTime"), Is.EqualTo(2));
            Assert.Throws<ArgumentOutOfRangeException>(() => clock.SetTime(float.NaN));
        }
    }
}
