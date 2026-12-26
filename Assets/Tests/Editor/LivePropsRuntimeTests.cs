using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Gallop;
using Gallop.Live;
using Gallop.Live.Cutt;
using NUnit.Framework;
using UnityEngine;
using Object = UnityEngine.Object;

namespace UmaViewer.Fidelity.Tests
{
    public sealed class LivePropsRuntimeTests
    {
        readonly List<Object> owned = new List<Object>();
        readonly List<IDisposable> owners = new List<IDisposable>();
        T Keep<T>(T obj) where T : Object { owned.Add(obj); return obj; }
        static void Field(object obj, string name, object value)
        {
            var field = obj.GetType().GetField(name, BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);
            Assert.That(field, Is.Not.Null, name); field.SetValue(obj, value);
        }
        Transform Node(string name, Transform parent, Vector3? position = null)
        {
            var node = new GameObject(name).transform; node.SetParent(parent, false);
            if (position.HasValue) node.localPosition = position.Value;
            return node;
        }
        Material Surface()
        {
            var shader = Shader.Find("Hidden/UmaViewerTests/LivePropsProperties");
            Assert.That(shader, Is.Not.Null, "Test-only native props property surface must import before running.");
            return Keep(new Material(shader) { name = "authored_props_surface" });
        }
        GameObject PropPrefab(string name, Material material, bool adjustment = false)
        {
            var root = Keep(new GameObject(name));
            var renderer = Node("M_ToonProp", root.transform).gameObject.AddComponent<MeshRenderer>();
            renderer.sharedMaterial = material;
            var data = root.AddComponent<Props>();
            Node("tip", root.transform, Vector3.up);
            if (adjustment)
            {
                var node = Node("authored_adjustment", root.transform);
                Field(data, "_adjustmentDataArray", new[] { new Props.AdjustmentData { Transform = node,
                    TargetOffset = new Vector3(.2f, -.1f, .3f), OffsetRange = new Vector3(.1f, .7f, .2f), TransformRate = new Vector3(2, .5f, 3) } });
            }
            return root;
        }
        UmaContainerCharacter Model(Transform actor, string name, float headHeight = 2f)
        {
            var go = Node(name, actor).gameObject; var container = go.AddComponent<UmaContainerCharacter>();
            container.ExternalAnimationClock = true; container.CharaEntry = new CharaEntry { Id = 1001 };
            container.CharaData = LiveModelPlanTests.Chara(); container.cySpringDataContainers = new List<CySpringDataContainer>();
            container.Position = Node("Position", go.transform);
            var hip = Node("Hip", container.Position); Node("Waist", hip, new Vector3(0, 1, 0));
            var chest = Node("Chest", hip, new Vector3(0, 1.5f, 0));
            container.HeadBone = Node("Head", hip, new Vector3(0, headHeight, 0)).gameObject;
            Node("Hand_Attach_L", chest); Node("Hand_Attach_R", chest);
            Node("Wrist_L", chest); Node("Wrist_R", chest);
            Node("Elbow_L", chest); Node("Elbow_R", chest);
            return container;
        }
        (LiveTimelineCharaLocator locator, LiveActiveOutfitOwner owner) Actor(bool two = true)
        {
            var root = Keep(new GameObject("actor"));
            var data = new LiveModelDataSource(new[] { LiveModelPlanTests.Dress(), LiveModelPlanTests.Dress(8) },
                new[] { LiveModelPlanTests.Chara() }, LiveModelPlanTests.BaseAssets());
            var plan = LiveNativeModelResolver.Resolve(LiveModelPlanTests.Selection(second: two ? 8 : -1), data);
            var loaded = new List<LiveLoadedModelParts>();
            foreach (var model in plan.Models)
            {
                var container = Model(root.transform, "model_" + model.DressIndex, 2 + .2f * model.DressIndex);
                loaded.Add(new LiveLoadedModelParts(model, container, new List<LiveLoadedModelResource>(), new Dictionary<string, Texture>(), null));
            }
            var owner = root.AddComponent<LiveActiveOutfitOwner>();
            owner.Initialize(plan, loaded, part => { }, part => { }); owners.Add(owner);
            var locator = new LiveTimelineCharaLocator(root.transform, owner); owners.Add(locator);
            return (locator, owner);
        }
        static LiveTimelinePropsSettings.PropsDataGroup Group(string name, int? dress = null)
        {
            return new LiveTimelinePropsSettings.PropsDataGroup { propsName = name, attachJointNames = new[] { "Mic_Attach_00", "Hand_Attach_L", "Chest", "Elbow_L" },
                propsConditionGroup = dress.HasValue ? new[] { new LiveTimelinePropsSettings.PropsConditionGroup
                { satisfiesAllConditions = true, propsConditionData = new[] { new LiveTimelinePropsSettings.PropsConditionData
                { Type = LiveTimelinePropsSettings.PropsConditionType.DressId, Value = dress.Value } } } } : null };
        }
        LiveTimelineData Timeline(params LiveTimelinePropsSettings.PropsDataGroup[] groups)
        {
            var data = Keep(ScriptableObject.CreateInstance<LiveTimelineData>());
            data.propsSettings = new LiveTimelinePropsSettings { propsDataGroup = groups };
            data.worksheetList = new List<LiveTimelineWorkSheet>(); return data;
        }
        PropsManager Manager((LiveTimelineCharaLocator locator, LiveActiveOutfitOwner owner) actor, Dictionary<string, GameObject> prefabs)
        {
            var assets = prefabs.Keys.ToDictionary(key => key, key => new UmaDatabaseEntry { Name = key, Type = UmaFileType._3d_cutt });
            var manager = new PropsManager(); owners.Add(manager);
            manager.Initialize(new[] { actor.locator }, new[] { actor.owner }, assets, entry => new Object[] { prefabs[entry.Name] });
            return manager;
        }
        static PropsUpdateInfo Visible(int index = -1) => new PropsUpdateInfo { TimelineNameHash = PropsManager.PROPS_TIMELINE_NAME_HASH_FLAGS,
            propsID = index, settingFlags = 0, renderEnable = true, materialValueSet = new PropMaterialValueSet
            { Color = Color.white, ToonDarkColor = Color.red, ToonBrightColor = Color.blue, EmissiveColor = Color.white,
                EmissiveScrollEnergyScale = 1, EmissiveScrollTimeScale = 1 } };
        [TearDown]
        public void TearDown()
        {
            for (int i = owners.Count - 1; i >= 0; i--) owners[i]?.Dispose(); owners.Clear();
            for (int i = owned.Count - 1; i >= 0; i--) if (owned[i] != null) Object.DestroyImmediate(owned[i]); owned.Clear();
        }

        [Test]
        public void OrdinaryCreationUsesBothDressContextsAndSwitchesGateWithoutRebuildingProps()
        {
            var actor = Actor(); var material = Surface(); var a = Group("101", 7); var b = Group("102", 8); var common = Group("103");
            var prefabs = new Dictionary<string, GameObject>
            {
                { LivePropContext.AssetKey(a, 1), PropPrefab("dress_a", material) },
                { LivePropContext.AssetKey(b, 1), PropPrefab("dress_b", material) },
                { LivePropContext.AssetKey(common, 1), PropPrefab("common", material) }
            };
            var manager = Manager(actor, prefabs); var work = new List<PropsManager.PropsStageObjectWork>();
            manager.StageObjectsCreated += item => work.Add(item);
            manager.CreateAllProps(Timeline(a, b, common));
            Assert.That(manager.GetPropsCount(0, 0), Is.EqualTo(2)); Assert.That(manager.GetPropsCount(0, 1), Is.EqualTo(2));
            Assert.That(manager.TryGetProps(0, 0, 0, out var first), Is.True); Assert.That(manager.TryGetProps(0, 1, 0, out var second), Is.True);
            Assert.That(first.name, Is.EqualTo("dress_a")); Assert.That(second.name, Is.EqualTo("dress_b"));
            manager.ApplyPropsUpdateInfo(Visible());
            Assert.That(first.Renderers[0].forceRenderingOff, Is.False); Assert.That(second.Renderers[0].forceRenderingOff, Is.True);
            actor.owner.SetActiveModel(1);
            Assert.That(manager.TryGetProps(0, 0, out var current), Is.True); Assert.That(current, Is.SameAs(second));
            Assert.That(first.Renderers[0].forceRenderingOff, Is.True); Assert.That(second.Renderers[0].forceRenderingOff, Is.False);
            Assert.That(work.Count, Is.EqualTo(4)); Assert.That(work.Select(w => w.SourceGroupIndex), Is.EqualTo(new[] { 0, 2, 1, 2 }));
            Assert.That(work.All(w => w.BlinkObjectId == 100 && w.NameSuffixToken == "_0"), Is.True);
            var leased = second.Renderers[0].sharedMaterial;
            Assert.That(leased, Is.Not.SameAs(material));
            int removed = 0; manager.StageObjectsRemoving += item => { Assert.That(item.Prop, Is.Not.Null); removed++; };
            manager.Dispose(); Assert.That(removed, Is.EqualTo(4)); Assert.That(leased == null, Is.True);
            Assert.That(material, Is.Not.Null); Assert.That(actor.owner.CurrentModel, Is.Not.Null);
        }
        [Test]
        public void DisabledVariationReservesIndexAndDuplicateCreationDoesNotLeak()
        {
            var actor = Actor(false); var a = Group("201"); var b = Group("202"); var material = Surface();
            var manager = Manager(actor, new Dictionary<string, GameObject> { { LivePropContext.AssetKey(b, 1), PropPrefab("present", material) } });
            manager.IsVariationEnabled = id => id == 0;
            var data = Timeline(a, b); var sheet = Keep(ScriptableObject.CreateInstance<LiveTimelineWorkSheet>());
            sheet.propsList = new List<LiveTimelinePropsData> { new LiveTimelinePropsData { ApplyVariation = true, VariationId = 9, keys = new LiveTimelineKeyPropsDataList() } };
            sheet.propsList[0].keys.Add(new LiveTimelineKeyPropsData { frame = 0, propsID = 0, settingFlags = 1 }); data.worksheetList.Add(sheet);
            manager.CreateAllProps(data);
            Assert.That(manager.GetPropsCount(0, 0), Is.EqualTo(2)); Assert.That(manager.TryGetProps(0, 0, out _), Is.False);
            Assert.That(manager.TryGetProps(0, 1, out var prop), Is.True);
            manager.CreateAllProps(data);
            Assert.That(prop == null, Is.True); Assert.That(manager.GetPropsCount(0, 0), Is.EqualTo(2));
            int calls = 0; manager.TargetPropsAction(-1, -8, (p, actorIndex, index) => calls++);
            Assert.That(calls, Is.EqualTo(1), "Native negative mask/id selects all nonempty slots.");
        }
        [TestCase(false)]
        [TestCase(true)]
        public void PreflightUsesExpandedSlotsReservedDressesAndOnlySelectedPropResources(bool spring)
        {
            var member = new LiveCharacterLoad(0, new CharaEntry { Id = 1001 }, Actor().owner.Plan);
            var primary = Group("primary", 7); var rich = Group("secondary", 8);
            rich.isCharaProps = rich.IsToonProp = rich.IsRichProp = rich.isUseGenderDiffPropsId = true;
            rich.charaPropsMajorId = 10; rich.MaleCharaPropsMajorId = 42; rich.MaleCharaPropsMinorId = 3;
            rich.hasShadow = rich.IsFlareCollisionEnabled = true;
            var data = Timeline(Group("nonmatching", 9), Group("disabled"), primary, rich);
            var sheet = Keep(ScriptableObject.CreateInstance<LiveTimelineWorkSheet>());
            sheet.propsList = new List<LiveTimelinePropsData>(); data.worksheetList.Add(sheet);
            void Variation(int id, int mask, int slot)
            {
                var track = new LiveTimelinePropsData { ApplyVariation = true, VariationId = id, keys = new LiveTimelineKeyPropsDataList() };
                track.keys.Add(new LiveTimelineKeyPropsData { propsID = slot, settingFlags = mask });
                sheet.propsList.Add(track);
            }
            // Only actor 1's second matching slot survives, independently for each dress.
            Variation(9, 3, 0); Variation(9, 3, 1); Variation(4, 2, 1);
            var selected = new LivePropDescriptor(rich, 1);
            var expected = new List<string> { LivePropContext.AssetKey(primary, 1), selected.AssetKey,
                PropsManager.NativeShadowAssetKey, selected.FlareCollisionParamPath };
            if (spring) expected.Add(selected.ClothAssetKey);
            var catalog = expected.ToDictionary(key => key, key => new UmaDatabaseEntry { Name = key, Type = UmaFileType._3d_cutt });
            var plan = LiveResourceResolver.Resolve(LiveSettingsParser.Parse("id,type,param1\n1,0,fixture\n"), 1,
                new LiveResourceIndex(catalog.Keys), new LiveResourceContext(false, liveVariationId: 4));
            var prefab = Keep(new GameObject("selected"));
            if (spring) prefab.AddComponent<AssetHolder>()._assetTableValue = new AssetTableValue
                { list = new List<StringValuePair> { new StringValuePair { Key = "use_cyspring", Value = 1 } } };
            var required = new List<string>();
            var preflight = typeof(PropsManager).Assembly.GetType("Gallop.Live.LiveBundlePreflight")
                .GetMethod("RequireProps", BindingFlags.Static | BindingFlags.NonPublic);
            void Check() => preflight.Invoke(null, new object[] { data, plan, new[] { member, member }, catalog,
                (Action<string>)required.Add, (Func<UmaDatabaseEntry, IEnumerable<Object>>)(_ => new Object[] { prefab }), null });
            Check();
            Assert.That(required, Is.EquivalentTo(expected));
            catalog.Remove(selected.AssetKey);
            string wrong = LivePropContext.AssetKey(rich, 0);
            catalog.Add(wrong, new UmaDatabaseEntry { Name = wrong, Type = UmaFileType._3d_cutt });
            Assert.That(Assert.Throws<TargetInvocationException>(Check).InnerException.Message, Does.Contain(selected.AssetKey));
        }
        [Test]
        public void NativeAttachScalesPositionCopiesWorldPositionOnceAndSupportsPropNodes()
        {
            var actor = Actor(false); var a = Group("301"); var material = Surface();
            var manager = Manager(actor, new Dictionary<string, GameObject> { { LivePropContext.AssetKey(a, 1), PropPrefab("mount", material, true) } });
            manager.CreateAllProps(Timeline(a, a)); manager.TryGetProps(0, 0, out var prop); manager.TryGetProps(0, 1, out var target);
            var pose = actor.locator.CurrentPose;
            pose.LeftHandAttach.localScale = new Vector3(2, 3, 4);
            prop.ChangeAttach("Hand_Attach_L", "Chest", new Vector3(2, 3, 4), Quaternion.identity, Vector3.one, false);
            manager.PrepareFrame(1, 0); manager.ApplyAfterAnimation(1); manager.AlterLateUpdatePost();
            var cached = pose.Chest.position;
            Assert.That(Vector3.Distance(prop.transform.position, cached + new Vector3(2, 3, 4)), Is.LessThan(1e-5f));
            pose.Chest.position += Vector3.up * 3;
            manager.PrepareFrame(2, 0); manager.ApplyAfterAnimation(2);
            Assert.That(Vector3.Distance(prop.transform.position, cached + new Vector3(2, 3, 4)), Is.LessThan(1e-5f), "Native copy-position is a snapshot, not a continuous follow.");
            prop.ChangeAttach_ToProp(1, "tip", Vector3.zero, Quaternion.identity, Vector3.one, false);
            prop.AlterLateUpdate(); Assert.That(prop.transform.parent, Is.EqualTo(target.transform.Find("tip")));
            Assert.Throws<InvalidOperationException>(() => target.ChangeAttach_ToProp(0, "tip", Vector3.zero, Quaternion.identity, Vector3.one, false));
            var adjustment = prop.transform.Find("authored_adjustment");
            Assert.That(Vector3.Distance(adjustment.localPosition, new Vector3(.2f, .6f, .3f)), Is.LessThan(1e-5f));
            // Animated head bobbing must not move the stand adjustment up and down.
            pose.Head.localPosition += Vector3.down * 0.4f;
            prop.SetScale();
            Assert.That(Vector3.Distance(adjustment.localPosition, new Vector3(.2f, .6f, .3f)), Is.LessThan(1e-5f));
            // Formation ScaleFactor still adjusts stand height proportionally.
            actor.owner.SetScaleFactor(1.5f);
            prop.SetScale();
            Assert.That(Vector3.Distance(adjustment.localPosition, new Vector3(.2f, 1.1f, .3f)), Is.LessThan(1e-5f));
        }
        [Test]
        public void MissingJointDoesNotSynthesizeFallbackOrAttachToItsOwnNode()
        {
            var actor = Actor(false); var material = Surface();
            var group = Group("401"); group.attachJointNames = new[] { "Mic_Attach_missing" };
            var prefab = PropPrefab("missing_attachment", material); Node("Mic_Attach_missing", prefab.transform);
            var manager = Manager(actor, new Dictionary<string, GameObject> { { LivePropContext.AssetKey(group, 1), prefab } });
            manager.CreateAllProps(Timeline(group)); manager.TryGetProps(0, 0, out var prop);
            Assert.That(prop.transform.parent, Is.Null);
            Assert.That(actor.locator.CurrentPose.Find("Mic_Attach_missing"), Is.Null);
            prop.ChangeAttach("Mic_Attach_missing", "", Vector3.one, Quaternion.identity, Vector3.zero, false);
            Assert.That(prop.transform.parent, Is.Null);
        }
        [Test]
        public void AnimationSamplesOwnedClipAndStopsByKeyFrameNotHeadFrame()
        {
            var actor = Actor(false); var group = Group("501"); var material = Surface();
            var manager = Manager(actor, new Dictionary<string, GameObject> { { LivePropContext.AssetKey(group, 1), PropPrefab("animated", material) } });
            manager.CreateAllProps(Timeline(group)); manager.TryGetProps(0, 0, out var prop);
            var clip = Keep(new AnimationClip { name = "tip-motion", legacy = true });
            clip.SetCurve("tip", typeof(Transform), "localPosition.x", AnimationCurve.Linear(0, 0, 1, 4));
            var info = Visible(); info.isApplyAnimation = true; info.animationClip = clip; info.animationClipName = clip.name; info.startAnimationTime = .25f;
            manager.PrepareFrame(1, 0, true); manager.ApplyPropsUpdateInfo(info); manager.ApplyAfterAnimation(1); manager.AlterLateUpdatePost();
            Assert.That(prop.transform.Find("tip").localPosition.x, Is.EqualTo(1).Within(1e-5f));
            manager.PrepareFrame(2, 0, true); info.startAnimationTime = .75f; manager.ApplyPropsUpdateInfo(info); manager.ApplyAfterAnimation(2);
            Assert.That(prop.transform.Find("tip").localPosition.x, Is.EqualTo(3).Within(1e-5f));
            Assert.That(clip.legacy, Is.True);
            var animation = prop.GetComponent<Animation>();
            Assert.That(animation[clip.name].enabled, Is.False); Assert.That(animation[clip.name].speed, Is.Zero);
        }
        [Test]
        public void NativeElbowHandLinkRestoresHiddenActorFingersBeforeTheNextSample()
        {
            var actor = Actor(false); var pose = actor.locator.CurrentPose; var material = Surface();
            // Bind bones before locator indexing: an existing Wrist child can be supplied
            // explicitly in its stable dictionary for this isolated hand-link fixture.
            var finger = Node("Index_01_L", pose.LeftWrist); var finger2 = Node("Index_02_L", finger);
            pose.Bones.Add(finger.name, finger); pose.Bones.Add(finger2.name, finger2);
            var group = Group("601"); var prefab = PropPrefab("glove", material);
            var propWrist = Node("Wrist_L", prefab.transform); var propFinger = Node("Index_01_L", propWrist); Node("Index_02_L", propFinger);
            var manager = Manager(actor, new Dictionary<string, GameObject> { { LivePropContext.AssetKey(group, 1), prefab } });
            manager.CreateAllProps(Timeline(group)); manager.TryGetProps(0, 0, out var prop);
            manager.PrepareFrame(1, 0); manager.ApplyPropsUpdateInfo(Visible());
            prop.ChangeAttach("Elbow_L", "", Vector3.zero, Quaternion.identity, Vector3.one, true);
            finger.localRotation = Quaternion.Euler(10, 20, 30); manager.ApplyAfterAnimation(1);
            Assert.That(finger.localScale, Is.EqualTo(Vector3.zero));
            Assert.That(prop.TryGetTransform(LiveBgColor2Evaluator.NameHash("Index_01_L"), out var copied), Is.True);
            Assert.That(Quaternion.Angle(copied.localRotation, finger.localRotation), Is.LessThan(.001f));
            manager.PrepareFrame(2, 0); Assert.That(finger.localScale, Is.EqualTo(Vector3.one));
            manager.ApplyAfterAnimation(2); manager.Dispose(); Assert.That(finger.localScale, Is.EqualTo(Vector3.one));
        }
        [Test]
        public void LinkedColorAndLateDirectionalToggleUseActorStateNotGuessedMaterialAverage()
        {
            var actor = Actor(false); var group = Group("701"); var material = Surface();
            var manager = Manager(actor, new Dictionary<string, GameObject> { { LivePropContext.AssetKey(group, 1), PropPrefab("linked", material) } });
            manager.CharacterMaterialStateProvider = index => new PropCharacterMaterialState { Color = Color.green,
                ToonDarkColor = Color.cyan, ToonBrightColor = Color.magenta, UseDirectionalLight = false, DirectionalLightRotation = Quaternion.Euler(5, 35, 10) };
            manager.CreateAllProps(Timeline(group)); manager.TryGetProps(0, 0, out var prop);
            var info = Visible(); info.materialValueSet.LinkColorAttachedCharacter = true; manager.ApplyPropsUpdateInfo(info);
            var bound = prop.Renderers[0].sharedMaterial; Assert.That(bound.GetColor("_AmbientColor"), Is.EqualTo(Color.green));
            var late = new PropsLateUpdateInfo { propsID = -1, materialValueSet = new PropMaterialValueSet
                { UseDirectionalLight = true, DirectionalLightRotation = Quaternion.identity } };
            manager.ApplyPropsLateUpdateInfo(late); Assert.That(bound.GetFloat("_UseOriginalDirectionalLight"), Is.EqualTo(1));
            late.materialValueSet.LinkDirectionalLightAttachedCharacter = true;
            manager.ApplyPropsLateUpdateInfo(late); Assert.That(bound.GetFloat("_UseOriginalDirectionalLight"), Is.Zero);
            Assert.That(material.GetColor("_AmbientColor"), Is.EqualTo(Color.white), "Borrowed source material must never be tinted.");
        }
        [Test]
        public void NativeClothAndEmissiveOwnersFreezeWarmUpAndReleaseWithoutMutatingBundleData()
        {
            var actor = Actor(false); var material = Surface();
            var group = Group("unused"); group.isCharaProps = true; group.IsToonProp = true;
            group.charaPropsMajorId = 42; group.charaPropsMinorId = 1;
            var prefab = PropPrefab("pfb_toon_prop0042_01", material);
            var springRoot = Node("SpringRoot", prefab.transform); Node("SpringTip", springRoot, new Vector3(0, -.4f, 0));
            var data = Keep(ScriptableObject.CreateInstance<CharaShaderEffectData>());
            var parameters = new[] { 1, 1000, 2, 1000, 0, 1000, 0, 0, 0, 0, 0, 0 };
            Field(data, "_settingDataArray", new[] { new CharaShaderEffectData.SettingData
                { Type = CharaShaderEffectData.EffectType.UVScrollEmissive, TargetMaterial = material, ParamArray = parameters, ParamCurveArray = Array.Empty<AnimationCurve>() } });
            var holder = prefab.AddComponent<AssetHolder>();
            holder._assetTable = new AssetTable { list = new List<StringObjectPair> { new StringObjectPair { Key = "chara_shader_effect", Value = data } } };
            holder._assetTableValue = new AssetTableValue { list = new List<StringValuePair> { new StringValuePair { Key = "use_cyspring", Value = 1 } } };
            var clothPrefab = Keep(new GameObject("authored_prop_cloth")); var cloth = clothPrefab.AddComponent<CySpringDataContainer>();
            cloth.springParam = new List<CySpringParamDataElement> { new CySpringParamDataElement
            {
                _boneName = "SpringRoot", _stiffnessForce = 80, _dragForce = 35, _gravity = 100, _collisionRadius = .01f,
                _needSimulateEndBone = true, MoveSpringApplyRate = 1,
                _childElements = new List<CySpringParamDataChildElement> { new CySpringParamDataChildElement
                    { _boneName = "SpringTip", _stiffnessForce = 40, _dragForce = 35, _gravity = 100, MoveSpringApplyRate = 1 } }
            } };
            cloth.collisionParam = new List<CySpringCollisionData>(); cloth.ConnectedBoneList = new List<ConnectedBoneData>();
            var manager = Manager(actor, new Dictionary<string, GameObject>
                { { LivePropContext.AssetKey(group, 1), prefab }, { LivePropContext.ClothAssetKey(group, 1), clothPrefab } });
            manager.CreateAllProps(Timeline(group)); manager.TryGetProps(0, 0, out var prop);
            var runtime = prop.SpringRuntime;
            Assert.That(runtime, Is.Not.Null); Assert.That(runtime.Chains.Count, Is.EqualTo(1));
            Assert.That(prop.GetComponentsInChildren<DynamicBone>(true), Is.Empty);
            var info = Visible(); info.materialValueSet.EmissiveScrollTimeScale = 2; info.materialValueSet.EmissiveScrollEnergyScale = 3;
            manager.PrepareFrame(1, .25f); manager.ApplyPropsUpdateInfo(info); manager.ApplyAfterAnimation(1); manager.AlterLateUpdatePost();
            Assert.That(prop.EmissiveTime, Is.EqualTo(.5f));
            var bound = prop.Renderers[0].sharedMaterial;
            Assert.That(bound.GetVector("_UVEmissiveScroll").x, Is.EqualTo(.5f).Within(1e-6f));
            Assert.That(bound.GetFloat("_UVEmissivePower"), Is.EqualTo(3));
            manager.AlterLateUpdatePost(); Assert.That(prop.EmissiveTime, Is.EqualTo(.5f));
            manager.PrepareFrame(2, 0); manager.ApplyPropsUpdateInfo(info); manager.ApplyAfterAnimation(2); manager.AlterLateUpdatePost();
            Assert.That(prop.EmissiveTime, Is.EqualTo(.5f));
            prop.StopAnimation(17, true); int warm = runtime.ReservedWarmUpFrames;
            prop.StopAnimation(17, true); Assert.That(runtime.ReservedWarmUpFrames, Is.EqualTo(warm));
            Assert.That(warm, Is.GreaterThan(0));
            manager.Dispose(); Assert.That(runtime.IsDisposed, Is.True);
            Assert.That(material.GetVector("_UVEmissiveScroll"), Is.EqualTo(Vector4.zero));
            Assert.That(parameters[1], Is.EqualTo(1000)); Assert.That(cloth.NativeSpring, Is.Null);
        }

        [Test]
        public void ParentConstraintReceiverAppliesBeforeAnimationOnceAndDisablesWithoutDrift()
        {
            var actor = Actor(false); var group = Group("801"); var material = Surface();
            var manager = Manager(actor, new Dictionary<string, GameObject> { { LivePropContext.AssetKey(group, 1), PropPrefab("constraint", material) } });
            manager.CreateAllProps(Timeline(group)); manager.TryGetProps(0, 0, out var prop);
            var a = Node("source_a", actor.locator.ActorRoot, new Vector3(2, 4, 6));
            var b = Node("source_b", actor.locator.ActorRoot, new Vector3(6, 8, 10));
            a.rotation = Quaternion.Euler(0, 30, 0); b.rotation = Quaternion.Euler(0, 90, 0);
            manager.PrepareFrame(1, 0);
            manager.ApplyParentConstraint(0, 0, 0, true, .5f, false, new[] { new LivePropConstraintSource(a, .5f), new LivePropConstraintSource(b, .5f) });
            manager.ApplyBeforeAnimation(1); var first = prop.transform.position;
            Assert.That(Vector3.Distance(first, new Vector3(2, 3, 4)), Is.LessThan(1e-5f));
            Assert.That(Quaternion.Angle(prop.transform.rotation, Quaternion.Euler(0, 30, 0)), Is.LessThan(.001f));
            manager.ApplyBeforeAnimation(1); Assert.That(prop.transform.position, Is.EqualTo(first));
            manager.PrepareFrame(2, 0); Assert.That(prop.transform.position, Is.EqualTo(Vector3.zero));
            manager.ApplyParentConstraint(0, 0, 0, false, 1, false, Array.Empty<LivePropConstraintSource>());
            manager.ApplyBeforeAnimation(2); Assert.That(prop.transform.position, Is.EqualTo(Vector3.zero));
        }
        [Test]
        public void ShadowUsesAuthoredParametersAndQuantizedNativeAlphaWithoutMaterialLeaks()
        {
            var root = Keep(new GameObject("shadow_fixture")); var target = Node("target", root.transform);
            var location = Node("location", root.transform); var go = Node("shadow", root.transform).gameObject;
            var material = Surface(); go.AddComponent<MeshRenderer>().sharedMaterial = material;
            var shadow = go.AddComponent<FakeShadowController>(); owners.Add(shadow);
            target.position = new Vector3(2, 1, 3); shadow.RootTransform = target;
            shadow.LocationTransform = location; shadow.Initialize(); shadow.IsVisible = true;
            shadow.MaxAlpha = .9f; shadow.ShadowPower = .7f; target.position = new Vector3(4, 1.125f, 8);
            shadow.AlterLateUpdate();
            float expected = (int)((.9f - .25f) * .7f * 64) / 64f;
            Assert.That(shadow.Alpha, Is.EqualTo(expected)); Assert.That(shadow.transform.position, Is.EqualTo(new Vector3(4, 0, 8)));
            Assert.That(shadow.Renderer.sortingOrder, Is.EqualTo(100 + (int)(expected * 64)));
            var instance = shadow.Renderer.sharedMaterial; shadow.Dispose();
            Assert.That(instance == null, Is.True); Assert.That(go.GetComponent<Renderer>().sharedMaterial, Is.SameAs(material));
        }
    }
}
