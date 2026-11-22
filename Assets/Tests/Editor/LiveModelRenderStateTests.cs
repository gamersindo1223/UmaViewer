using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using Gallop.Live;
using Gallop.Live.Cutt;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.Rendering;
using Object = UnityEngine.Object;

namespace UmaViewer.Fidelity.Tests
{
    public class LiveModelRenderStateTests
    {
        readonly List<Object> owned = new List<Object>();
        LiveLoadedModelParts parts;
        LiveNativeModelRenderState state;
        T Own<T>(T value) where T : Object { owned.Add(value); return value; }
        [TearDown] public void TearDown()
        {
            state?.Dispose(); state = null; parts?.Dispose(); parts = null;
            for (int i = owned.Count - 1; i >= 0; i--) if (owned[i] != null) Object.DestroyImmediate(owned[i]);
            owned.Clear();
        }
        static string[] Names()
        {
            var names = Enumerable.Repeat(string.Empty, 32).ToArray();
            // Deliberately not the installed numeric positions: the reader must read names,
            // not bake today's CHAR13/Character3D_0=27/Character3D_1=28/NotReflect26.
            names[5] = "CHAR"; names[9] = "Character3D_0"; names[12] = "Character3D_1"; names[17] = "Character3D_NotReflect";
            var other = new[] { "Default", "BG", "EFFECT", "Water", "CircleProfile", "Ignore Raycast", "3D", "TransparentFX", "TouchEffect",
                "NO_VISIBLE", "UI", "3D_UI", "Background3D_NotReflect", "CardShader", "SystemUI", "BG_UI", "CharaMini", "Loading", "StoryStill",
                "Background3D_OnlyReflect", "SoftwareCursor" };
            int next = 0;
            for (int i = 0; i < names.Length && next < other.Length; i++) if (names[i].Length == 0) names[i] = other[next++];
            return names;
        }
        static byte[] TagManager(string[] names)
        {
            using (var stream = new MemoryStream())
            using (var writer = new BinaryWriter(stream, Encoding.UTF8, true))
            {
                void Text(string text)
                {
                    byte[] bytes = Encoding.UTF8.GetBytes(text); writer.Write(bytes.Length); writer.Write(bytes);
                    while ((stream.Position & 3) != 0) writer.Write((byte)0);
                }
                writer.Write(1); Text("fixture tag"); writer.Write(names.Length); foreach (string name in names) Text(name);
                writer.Write(0); return stream.ToArray();
            }
        }
        [Test]
        public void NativeLayerMapReadsNumericSlotsFromAuthoredNamesAndAppliesMirrorHeadRule()
        {
            var map = LiveNativeModelLayerMap.FromTagManager(TagManager(Names()));
            Assert.That(map.Resolve(-1, false, true, true, false), Is.EqualTo(5));
            Assert.That(map.Resolve(0, false, true, true, false), Is.EqualTo(5));
            Assert.That(map.Resolve(1, false, true, true, false), Is.EqualTo(9));
            Assert.That(map.Resolve(2, false, true, true, false), Is.EqualTo(12));
            Assert.That(map.Resolve(3, false, true, true, false), Is.EqualTo(5));
            Assert.That(map.Resolve(1, true, true, false, false), Is.EqualTo(17));
            Assert.That(map.Resolve(1, false, true, false, false), Is.EqualTo(9));
            Assert.That(map.Resolve(1, false, false, false, true), Is.EqualTo(9));
            Assert.That(map.Resolve(1, false, false, true, false), Is.EqualTo(17));
            Assert.That(map.ResolveGraphicLayer(18), Is.EqualTo(Array.IndexOf(Names(), "SystemUI")));
            Assert.That(map.SystemUiCullingMask, Is.EqualTo(1 << Array.IndexOf(Names(), "SystemUI")));
            Assert.That(map.CharacterCullingMask, Is.EqualTo((1 << 5) | (1 << 9) | (1 << 12)));
            Assert.That(map.GraphicMask(1, 2, 7), Is.EqualTo((1 << 5) | (1 << Array.IndexOf(Names(), "BG")) | (1 << Array.IndexOf(Names(), "3D"))));
        }
        [Test]
        public void NativeLayerMapRejectsMissingDuplicateAndTruncatedNamesWithoutGuessing()
        {
            var names = Names(); names[3] = "CHAR";
            Assert.Throws<InvalidDataException>(() => LiveNativeModelLayerMap.FromNativeLayerNames(names));
            names = Names(); names[5] = "A";
            Assert.Throws<InvalidDataException>(() => LiveNativeModelLayerMap.FromNativeLayerNames(names));
            Assert.Throws<EndOfStreamException>(() => LiveNativeModelLayerMap.FromTagManager(TagManager(Names()).Take(15).ToArray()));
            Assert.Throws<ArgumentException>(() => new LiveNativeModelLayerMap(new int[25], new[] { 1, 15 }));
        }
        Renderer Renderer(string name, Transform parent, string material)
        {
            var renderer = Own(new GameObject(name)).AddComponent<MeshRenderer>(); renderer.transform.SetParent(parent, false);
            renderer.sharedMaterial = Own(new Material(Shader.Find("Hidden/UmaViewer/Tests/LiveBodyTextures")) { name = material });
            renderer.gameObject.layer = 3; renderer.shadowCastingMode = ShadowCastingMode.TwoSided; return renderer;
        }
        [TestCase(false, false)]
        [TestCase(true, false)]
        [TestCase(false, true)]
        public void MirrorPolicyRestorePreservesFormationCastersAndForeignWriters(bool foreignLayer, bool foreignPolicy)
        {
            var plan = LiveNativeModelResolver.Resolve(LiveModelPlanTests.Selection(), new LiveModelDataSource(
                new[] { LiveModelPlanTests.Dress() }, new[] { LiveModelPlanTests.Chara() }, LiveModelPlanTests.BaseAssets())).Models[0];
            var container = Own(new GameObject("Mirror policy model")).AddComponent<UmaContainerCharacter>();
            var body = Renderer("M_Body", container.transform, "mtl_bdy0006_00");
            var head = Renderer("M_Face", container.transform, "face");
            parts = new LiveLoadedModelParts(plan, container, new List<LiveLoadedModelResource> {
                new LiveLoadedModelResource(new UmaDatabaseEntry { Name = plan.AssetKey(LiveModelResourceRole.Body) }, LiveModelResourceRole.Body, body.gameObject),
                new LiveLoadedModelResource(new UmaDatabaseEntry { Name = plan.AssetKey(LiveModelResourceRole.Head) }, LiveModelResourceRole.Head, head.gameObject)
            }, new Dictionary<string, Texture>(), () => { });
            state = new LiveNativeModelRenderState(parts);
            state.ConfigureLayers(LiveNativeModelLayerMap.FromNativeLayerNames(Names()));
            var previous = state.CaptureMirrorPolicy();
            Assert.That(previous.HasMirror, Is.False);
            state.SetMirrorVisibility(false, false, false);
            var applied = state.CaptureMirrorPolicy();
            Assert.That(body.gameObject.layer, Is.EqualTo(17));
            Assert.That(head.gameObject.layer, Is.EqualTo(17));
            state.SetLiveLayerIndex(2);
            state.SetCastShadow(true);
            var bodyShadow = body.shadowCastingMode;
            var headShadow = head.shadowCastingMode;
            if (foreignLayer) body.gameObject.layer = 7;
            if (foreignPolicy) state.SetMirrorVisibility(true, false, true);
            var expected = state.CaptureMirrorPolicy();
            Assert.That(state.TryRestoreMirrorPolicy(applied, previous), Is.EqualTo(!foreignPolicy));
            Assert.That(state.CaptureMirrorPolicy(), Is.EqualTo(foreignPolicy ? expected : previous));
            Assert.That(body.gameObject.layer, Is.EqualTo(foreignLayer ? 7 : 12));
            Assert.That(head.gameObject.layer, Is.EqualTo(12));
            Assert.That(body.shadowCastingMode, Is.EqualTo(bodyShadow));
            Assert.That(head.shadowCastingMode, Is.EqualTo(headShadow));
            Assert.That(state.ResolveLayer(), Is.EqualTo(12), "The intervening formation layer is not part of a mirror-policy token.");
        }

        [Test]
        public void RenderStateOwnsNativeCasterSubsetAndRestoresLayersWithoutTouchingProps()
        {
            var plan = LiveNativeModelResolver.Resolve(LiveModelPlanTests.Selection(), new LiveModelDataSource(
                new[] { LiveModelPlanTests.Dress() }, new[] { LiveModelPlanTests.Chara() }, LiveModelPlanTests.BaseAssets())).Models[0];
            var container = Own(new GameObject("Model")).AddComponent<UmaContainerCharacter>();
            var body = Renderer("M_Body", container.transform, "mtl_bdy0006_00");
            var cheek = Renderer("M_Cheek", container.transform, "cheek");
            var propRoot = Own(new GameObject("Prop")); propRoot.transform.SetParent(container.transform, false); propRoot.AddComponent<LiveProp>();
            var prop = Renderer("PropRenderer", propRoot.transform, "prop");
            parts = new LiveLoadedModelParts(plan, container, new List<LiveLoadedModelResource> {
                new LiveLoadedModelResource(new UmaDatabaseEntry { Name = plan.AssetKey(LiveModelResourceRole.Body) }, LiveModelResourceRole.Body, body.gameObject)
            }, new Dictionary<string, Texture>(), () => { });
            state = new LiveNativeModelRenderState(parts); state.ConfigureLayers(LiveNativeModelLayerMap.FromNativeLayerNames(Names()));
            state.ApplyFormation(LiveFormationEvaluator.Evaluate(new LiveTimelineKeyFormationOffsetData { IsLayerIndex = true, LayerIndex = 1 }, null, 0), false);
            Assert.That(body.gameObject.layer, Is.EqualTo(9)); Assert.That(cheek.gameObject.layer, Is.EqualTo(9));
            Assert.That(body.shadowCastingMode, Is.EqualTo(ShadowCastingMode.Off));
            Assert.That(cheek.shadowCastingMode, Is.EqualTo(ShadowCastingMode.TwoSided));
            Assert.That(prop.gameObject.layer, Is.EqualTo(3)); Assert.That(prop.shadowCastingMode, Is.EqualTo(ShadowCastingMode.TwoSided));
            var late = Renderer("LateTear", container.transform, "late"); late.enabled = false;
            parts.RefreshRenderers(); Assert.That(late.gameObject.layer, Is.EqualTo(9)); Assert.That(late.enabled, Is.False);
            body.gameObject.layer = 7; // another explicit owner wins on disposal.
            state.Dispose(); Assert.That(body.gameObject.layer, Is.EqualTo(7));
            Assert.That(cheek.gameObject.layer, Is.EqualTo(3)); Assert.That(late.gameObject.layer, Is.EqualTo(3));
            Assert.That(body.shadowCastingMode, Is.EqualTo(ShadowCastingMode.TwoSided));
        }
    }
}
