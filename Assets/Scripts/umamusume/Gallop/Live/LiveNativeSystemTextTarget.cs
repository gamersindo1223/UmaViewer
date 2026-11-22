using System;
using System.Collections.Generic;
using System.Linq;
using Gallop.Live.Cutt;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Gallop.Live
{
    // Transform-only private sampler: no cloned renderers/materials/scripts, automatic Animator,
    // prefab mutation, preview LoadAnimation or global Builder/controller dependency.
    internal sealed class LiveNativeSystemTextSamplingRig : IDisposable
    {
        internal readonly struct Pose
        {
            public readonly Vector3 Position, Scale;
            public readonly Quaternion Rotation;
            public Pose(Transform value) { Position = value.localPosition; Rotation = value.localRotation; Scale = value.localScale; }
            public bool Matches(Transform value) => value != null && value.localPosition == Position && value.localRotation == Rotation && value.localScale == Scale;
            public void Apply(Transform value) { value.localPosition = Position; value.localRotation = Rotation; value.localScale = Scale; }
        }
        readonly LiveNativeSystemTextResources resources;
        readonly Dictionary<Transform, Transform> copies = new Dictionary<Transform, Transform>();
        readonly Dictionary<Transform, Pose> rest = new Dictionary<Transform, Pose>();
        readonly GameObject root;
        public LiveNativeSystemTextSamplingRig(Transform source, LiveNativeSystemTextResources resources,
            IEnumerable<Transform> requiredTransforms = null)
        {
            if (source == null) throw new ArgumentNullException(nameof(source));
            this.resources = resources ?? throw new ArgumentNullException(nameof(resources));
            HashSet<Transform> required = null;
            if (requiredTransforms != null)
            {
                required = new HashSet<Transform> { source };
                foreach (var value in requiredTransforms)
                {
                    if (value == null || !(value == source || value.IsChildOf(source)))
                        throw new ArgumentException("Sampling transforms must belong to the explicit source root.", nameof(requiredTransforms));
                    for (var current = value; current != source; current = current.parent) required.Add(current);
                }
            }
            Transform Copy(Transform original, Transform parent)
            {
                var child = new GameObject(original.name) { hideFlags = HideFlags.HideAndDontSave }.transform;
                child.SetParent(parent, false); new Pose(original).Apply(child);
                copies.Add(original, child); rest.Add(child, new Pose(child));
                for (int i = 0; i < original.childCount; i++)
                {
                    var descendant = original.GetChild(i);
                    if (required == null || required.Contains(descendant)) Copy(descendant, child);
                }
                return child;
            }
            try { root = Copy(source, null).gameObject; root.SetActive(false); }
            catch
            {
                if (copies.TryGetValue(source, out var created)) LiveNativeMotionClipLibrary.DestroyOwned(created.gameObject);
                copies.Clear(); rest.Clear(); throw;
            }
        }
        public Transform CopyOf(Transform original) => original != null && copies.TryGetValue(original, out var copy) ? copy : null;
        public void Sample(AnimationClip clip, float seconds)
        {
            LiveNativeMotionClock.Finite(seconds, nameof(seconds));
            foreach (var pair in rest) pair.Value.Apply(pair.Key);
            if (clip == null) return;
            float time = clip.length > 0f && clip.isLooping ? Mathf.Repeat(seconds, clip.length) : Mathf.Clamp(seconds, 0f, clip.length);
            resources.SamplingClip(clip).SampleAnimation(root, time);
        }
        public void Dispose() { LiveNativeMotionClipLibrary.DestroyOwned(root); copies.Clear(); rest.Clear(); }
    }

    /// <summary>
    /// Actual per-outfit face/ear consumer. It writes the model's isolated facial weights and
    /// stable spring rest nodes; source bundles and shared clips remain immutable.
    /// Tail and eye dependencies are explicit native owners, never inferred scene objects.
    /// </summary>
    public sealed class LiveNativeSystemTextTarget : ILiveNativeSystemTextTarget, ILiveNativeSystemTextTweenTarget
    {
        readonly FaceDrivenKeyTarget face;
        readonly LiveNativeSystemTextResources resources;
        readonly LiveNativeSystemTextEyeTraceBinding eyes;
        readonly LiveNativeSystemTextEyes ownedEyes;
        readonly LiveNativeSystemTextTailTarget tail;
        readonly Func<bool> alive;
        readonly Action publishFace;
        readonly FacialMorph[][] groups;
        readonly Dictionary<FacialMorph, float> savedFace = new Dictionary<FacialMorph, float>();
        readonly Dictionary<FacialMorph, float> faceFrom = new Dictionary<FacialMorph, float>();
        readonly Dictionary<FacialMorph, float> faceTo = new Dictionary<FacialMorph, float>();
        readonly Dictionary<FacialMorph, float> writtenFace = new Dictionary<FacialMorph, float>();
        readonly Dictionary<FacialMorph, float> savedEarWeights = new Dictionary<FacialMorph, float>();
        readonly Dictionary<FacialMorph, Vector3> earFrom = new Dictionary<FacialMorph, Vector3>();
        readonly Dictionary<FacialMorph, Vector3> earCurrent = new Dictionary<FacialMorph, Vector3>();
        readonly Dictionary<Transform, LiveNativeSystemTextSamplingRig.Pose> savedEarPose = new Dictionary<Transform, LiveNativeSystemTextSamplingRig.Pose>();
        readonly Dictionary<ISpringRestPoseNode, (Vector3, Quaternion, Vector3)> savedEarRest = new Dictionary<ISpringRestPoseNode, (Vector3, Quaternion, Vector3)>();
        readonly Dictionary<Transform, LiveNativeSystemTextSamplingRig.Pose> savedEffectLocators = new Dictionary<Transform, LiveNativeSystemTextSamplingRig.Pose>();
        readonly Dictionary<Transform, LiveNativeSystemTextSamplingRig.Pose> writtenEffectLocators = new Dictionary<Transform, LiveNativeSystemTextSamplingRig.Pose>();
        readonly Dictionary<Transform, LiveNativeSystemTextSamplingRig.Pose> writtenEarPose = new Dictionary<Transform, LiveNativeSystemTextSamplingRig.Pose>();
        readonly Dictionary<ISpringRestPoseNode, (Vector3, Quaternion, Vector3)> writtenEarRest = new Dictionary<ISpringRestPoseNode, (Vector3, Quaternion, Vector3)>();
        readonly Dictionary<BindProperty, float> savedEffectValues = new Dictionary<BindProperty, float>();
        readonly Dictionary<BindProperty, float> writtenEffectValues = new Dictionary<BindProperty, float>();
        readonly Dictionary<TearController, FacialOtherMorph> drivenTears = new Dictionary<TearController, FacialOtherMorph>();
        readonly FacialOtherMorph cheek;
        LiveNativeSystemTextSamplingRig faceRig, earRig;
        LiveNativeSystemTextFacePreset preset;
        DrivenKeyAnimation faceAnimation, earAnimation;
        float faceDuration, earDuration, faceStartMotionTime, earStartMotionTime;
        LiveNativeMotionSet faceSet, earSet;
        bool faceSecond, earSecond;
        bool savedAutoBlink, savedDoubleBlink, savedAnimatorControl, begun, disposed, sampleFace, sessionBegun;
        LiveNativeEyeBlink.FacePlayType savedPlayType, writtenPlayType;
        float[] savedCheekValues;
        Texture savedCheekTexture;
        float savedCheekRate;
        bool savedCheekActive, cheekWritten, writtenCheekActive;
        float[] writtenCheekValues;
        Texture writtenCheekTexture;
        float writtenCheekRate;

        public LiveNativeSystemTextEyes Eyes => ownedEyes;
        public LiveNativeSystemTextTailTarget Tail => tail;

        public static LiveNativeSystemTextTarget Create(LiveLoadedModelParts parts,
            LiveNativeSystemTextResources resources, LiveNativeSystemTextTweenSettings settings,
            Func<LiveNativeSystemTextFrame, float> acceptedTweenClock)
        {
            var tail = LiveNativeSystemTextTailTarget.FromModel(parts, resources, settings, acceptedTweenClock);
            try { return new LiveNativeSystemTextTarget(parts.Container, resources, tail); }
            catch (Exception startup)
            {
                try { tail.Dispose(); }
                catch (Exception cleanup) { throw new AggregateException("Native system-text target creation and tail rollback failed.", startup, cleanup); }
                throw;
            }
        }

        public LiveNativeSystemTextTarget(UmaContainerCharacter model, LiveNativeSystemTextResources resources,
            LiveNativeSystemTextTailTarget tail)
            : this(model, resources, null, tail) { }

        public LiveNativeSystemTextTarget(UmaContainerCharacter model, LiveNativeSystemTextResources resources,
            LiveNativeSystemTextEyeTraceBinding eyes, LiveNativeSystemTextTailTarget tail)
            : this(model != null ? model.FaceDrivenKeyTarget : null, resources, eyes, tail,
                () => model != null && model.NativeLiveParts != null && !model.NativeLiveParts.IsDisposed
                    && model.NativeLiveParts.Materials != null && model.NativeLiveParts.Materials.IsAlive)
        { }

        // Injectable publication/lifetime for focused in-memory tests; normal constructor
        // always binds the real model's authoritative facial publication and lifetime.
        public LiveNativeSystemTextTarget(FaceDrivenKeyTarget face, LiveNativeSystemTextResources resources,
            LiveNativeSystemTextEyeTraceBinding eyes, LiveNativeSystemTextTailTarget tail,
            Func<bool> ownerAlive, Action publishFace = null)
        {
            this.face = face ?? throw new ArgumentNullException(nameof(face));
            this.resources = resources ?? throw new ArgumentNullException(nameof(resources));
            ownedEyes = eyes == null ? new LiveNativeSystemTextEyes(face, publishFace) : null;
            this.eyes = eyes ?? ownedEyes.Binding;
            this.tail = tail ?? throw new ArgumentNullException(nameof(tail));
            alive = ownerAlive ?? throw new ArgumentNullException(nameof(ownerAlive));
            this.publishFace = publishFace ?? (() => { face.ChangeMorphEye(); face.ChangeMorphEyebrow(); face.ChangeMorphMouth(); });
            groups = new[] { face.EyeMorphs.Where(m => !m.direction).ToArray(), face.EyeMorphs.Where(m => m.direction).ToArray(),
                face.EyeBrowMorphs.Where(m => !m.direction).ToArray(), face.EyeBrowMorphs.Where(m => m.direction).ToArray(), face.MouthMorphs.ToArray() };
            cheek = face.OtherMorphs.FirstOrDefault(m => m.name == "Cheek_Ctrl"); // Authored locator/role created by native initializer.
        }
        void RequireAlive()
        { if (disposed || !alive()) throw new ObjectDisposedException(nameof(LiveNativeSystemTextTarget)); }
        public void Begin()
        {
            RequireAlive(); if (begun) return;
            foreach (var group in groups) foreach (var morph in group) savedFace[morph] = morph.weight;
            if (!sessionBegun)
            {
                foreach (var morph in face.EarMorphs)
                {
                    savedEarWeights[morph] = morph.weight;
                    earCurrent[morph] = new Vector3(morph.weight, morph.weight, morph.weight);
                }
                foreach (var target in face._earTarget ?? new List<TargetInfomation>())
                    foreach (var group in target._faceGroupInfo)
                        foreach (var trs in group._trsArray)
                        {
                            if (trs.transform != null && !savedEarPose.ContainsKey(trs.transform)) savedEarPose.Add(trs.transform, new LiveNativeSystemTextSamplingRig.Pose(trs.transform));
                            var node = trs.SpringRestPoseNode;
                            if (node != null && !savedEarRest.ContainsKey(node)) savedEarRest.Add(node, (node.RestLocalPosition, node.RestLocalRotation, node.RestLocalScale));
                        }
                sessionBegun = true;
            }
            foreach (var other in face.OtherMorphs)
            {
                if (other.locator != null && !savedEffectLocators.ContainsKey(other.locator))
                    savedEffectLocators.Add(other.locator, new LiveNativeSystemTextSamplingRig.Pose(other.locator));
                foreach (var property in other.BindProperties) savedEffectValues[property] = property.Value;
            }
            foreach (var locator in new[] { face.EyeballCtrl_All_Locator, face.EyeballCtrl_L_Locator, face.EyeballCtrl_R_Locator })
                if (locator != null && !savedEffectLocators.ContainsKey(locator))
                    savedEffectLocators.Add(locator, new LiveNativeSystemTextSamplingRig.Pose(locator));
            if (face.NativeEyeBlink != null)
            {
                savedAutoBlink = face.NativeEyeBlink.AutoBlink; savedDoubleBlink = face.NativeEyeBlink.AutoDoubleBlink;
                savedPlayType = face.NativeEyeBlink.LastFacePlayType;
            }
            if (face.Container != null) savedAnimatorControl = face.Container.isAnimatorControl;
            if (cheek != null)
            {
                savedCheekValues = cheek.BindProperties.Select(p => p.Value).ToArray();
                savedCheekActive = cheek.BindGameObject != null && cheek.BindGameObject.activeSelf;
                var material = cheek.BindProperties.FirstOrDefault()?.BindMaterial;
                if (material != null) { savedCheekTexture = material.GetTexture("_MainTex"); savedCheekRate = material.GetFloat("_CheekRate"); }
            }
            begun = true;
            try
            {
                if (face.Container != null) face.Container.isAnimatorControl = false;
                eyes.Begin(); tail.Begin();
            }
            catch (Exception startup)
            {
                try { Reset(); }
                catch (Exception cleanup) { throw new AggregateException("Native system-text model begin and rollback failed.", startup, cleanup); }
                throw;
            }
        }
        public void StartSubMotion(LiveNativeSystemTextAssets assets, LiveNativeSystemTextFrame frame)
        {
            RequireAlive(); if (!begun) Begin();
            tail.Start(assets.Tail, frame.Selected.TailMotionType, frame);
            if (assets.Ear == null) return; // Native EarIdle is NO PlayEarDrivenKey command.
            earFrom.Clear(); foreach (var pair in earCurrent) earFrom[pair.Key] = pair.Value;
            earAnimation = assets.Ear; earDuration = frame.FacialBlendDuration;
            earStartMotionTime = frame.MotionTime - frame.SelectedSetTime;
            earSet = frame.Selected; earSecond = frame.IsSecond;
            if (earRig == null) earRig = new LiveNativeSystemTextSamplingRig(face.DrivenKeyLocator, resources);
        }
        public void StartFace(LiveNativeSystemTextAssets assets, LiveNativeSystemTextFrame frame)
        {
            RequireAlive(); if (!begun) Begin();
            bool replaceFace = false;
            if (!string.IsNullOrEmpty(frame.Selected.FaceType)) preset = assets.Preset;
            if (preset != null) { faceAnimation = null; replaceFace = true; }
            if (assets.Face != null) { faceAnimation = assets.Face; replaceFace = true; }
            if (replaceFace)
            {
                faceFrom.Clear(); foreach (var group in groups) foreach (var morph in group) faceFrom[morph] = morph.weight;
                // PlayDrivenKey is immediate even for secondary; SetFace uses0.2s.
                faceDuration = faceAnimation != null ? 0f : frame.FacialBlendDuration;
                faceStartMotionTime = frame.MotionTime - frame.SelectedSetTime;
                faceSet = frame.Selected; faceSecond = frame.IsSecond;
                sampleFace = true;
            }
            if (faceAnimation != null && faceRig == null) faceRig = new LiveNativeSystemTextSamplingRig(face.DrivenKeyLocator, resources);
            if (face.NativeEyeBlink != null)
            {
                face.NativeEyeBlink.AutoBlink = false; face.NativeEyeBlink.AutoDoubleBlink = true;
                writtenPlayType = faceAnimation != null ? LiveNativeEyeBlink.FacePlayType.PlayAnim : LiveNativeEyeBlink.FacePlayType.SetFace;
                face.NativeEyeBlink.LastFacePlayType = writtenPlayType;
            }
            eyes.Start(frame);
            SetCheek(frame.CheekVisible, frame.Selected.Cheek);
        }
        public static Vector3 EarLocatorWeights(Vector3 locatorPosition)
            => new Vector3(locatorPosition.x * -100f, locatorPosition.y * 100f, locatorPosition.z * 100f); //0x49C788C..78BD.
        static bool EyeRange(FacialMorph morph) => morph.index == (int)LiveTimelineDefine.FacialEyeId.XRange || morph.index == (int)LiveTimelineDefine.FacialEyeId.YRange;
        public void Sample(LiveNativeSystemTextFrame frame)
        {
            RequireAlive(); if (!sessionBegun) return;
            tail.Sample(frame);
            if (begun && sampleFace)
            {
                faceTo.Clear();
                float faceTime = frame.Selected.Id == faceSet?.Id && frame.IsSecond == faceSecond
                    ? frame.SelectedSetTime : frame.MotionTime - faceStartMotionTime;
                if (faceAnimation != null) faceRig.Sample(faceAnimation.clip, faceTime);
                for (int g = 0; g < groups.Length; g++)
                    foreach (var morph in groups[g])
                    {
                        if (g < 2 && EyeRange(morph)) continue;
                        float value = 0f;
                        if (faceAnimation != null)
                        {
                            var metadata = faceAnimation.animationFaceType;
                            var types = metadata != null && g < metadata.Length ? metadata[g]?.faceType : null;
                            var locator = faceRig.CopyOf(morph.locator);
                            if (types != null && Array.IndexOf(types, morph.index) >= 0 && locator != null)
                                value = locator.localPosition.x * -100f;
                        }
                        else if (preset != null)
                            foreach (var part in preset.Group(g)) if (part.Index == morph.index) value += part.Weight;
                        faceTo[morph] = value > 0f ? value : 0f; // Native strictly-positive blend set; no upper clamp.
                    }
                float ratio = faceDuration > 0f ? Mathf.Clamp01(faceTime / faceDuration) : 1f;
                foreach (var pair in faceTo)
                {
                    pair.Key.weight = Mathf.LerpUnclamped(faceFrom[pair.Key], pair.Value, ratio);
                    writtenFace[pair.Key] = pair.Key.weight;
                }
                if (faceAnimation != null)
                {
                    SetEyeRangesFromRig();
                    // Tear owners read these actual per-instance locator channels later in
                    // the accepted tick. No tear clock is advanced and no common prefab changed.
                    foreach (var other in face.OtherMorphs)
                    {
                        var sampled = faceRig.CopyOf(other.locator);
                        if (sampled == null) continue;
                        // Static tear shares Cheek_Ctrl's position, not its cheek scale.
                        // The static owner consumes x later using its native -100 conversion.
                        if (other == cheek) other.locator.localPosition = sampled.localPosition;
                        else new LiveNativeSystemTextSamplingRig.Pose(sampled).Apply(other.locator);
                        writtenEffectLocators[other.locator] = new LiveNativeSystemTextSamplingRig.Pose(other.locator);
                        var tear = other.BindProperties.FirstOrDefault(p => p.BindTearController?.NativeRuntime != null)?.BindTearController;
                        if (tear != null)
                        {
                            float Value(BindProperty.BindType type)
                            {
                                var property = other.BindProperties.First(p => p.Type == type);
                                property.Value = other.GetLocatorValue(property.Part);
                                writtenEffectValues[property] = property.Value; return property.Value;
                            }
                            tear.ApplyNativeLocator(Value(BindProperty.BindType.TearWeight), Value(BindProperty.BindType.TearSelect),
                                Value(BindProperty.BindType.TearSide), Value(BindProperty.BindType.TearSpeed));
                            drivenTears[tear] = other;
                        }
                    }
                }
                publishFace();
            }
            if (earAnimation != null)
            {
                float time = frame.Selected.Id == earSet?.Id && frame.IsSecond == earSecond
                    ? frame.SelectedSetTime : frame.MotionTime - earStartMotionTime;
                earRig.Sample(earAnimation.clip, time);
                float ratio = earDuration > 0f ? Mathf.Clamp01(time / earDuration) : 1f;
                foreach (var morph in face.EarMorphs)
                {
                    int side = morph.direction ? 1 : 0;
                    var groups = earAnimation.animationEarType;
                    var types = groups != null && side < groups.Length ? groups[side]?.faceType : null;
                    var locator = earRig.CopyOf(morph.locator);
                    Vector3 weight = types != null && Array.IndexOf(types, morph.index) >= 0 && locator != null
                        ? EarLocatorWeights(locator.localPosition) : Vector3.zero;
                    earCurrent[morph] = Vector3.LerpUnclamped(earFrom.TryGetValue(morph, out var old) ? old : Vector3.zero, weight, ratio);
                }
                PublishEars();
            }
            if (begun) { eyes.Sample(frame); ownedEyes?.Sample(); }
        }
        void SetEyeRangesFromRig()
        {
            var all = faceRig.CopyOf(face.EyeballCtrl_All_Locator);
            var left = faceRig.CopyOf(face.EyeballCtrl_L_Locator);
            var right = faceRig.CopyOf(face.EyeballCtrl_R_Locator);
            if (all == null || left == null || right == null) return;
            face.EyeballCtrl_All_Locator.localPosition = all.localPosition;
            face.EyeballCtrl_L_Locator.localPosition = left.localPosition;
            face.EyeballCtrl_R_Locator.localPosition = right.localPosition;
            foreach (var locator in new[] { face.EyeballCtrl_All_Locator, face.EyeballCtrl_L_Locator, face.EyeballCtrl_R_Locator })
                writtenEffectLocators[locator] = new LiveNativeSystemTextSamplingRig.Pose(locator);
            // Same native Maya locator sign convention as the initialized facial consumer.
            if (face.LeftEyeXrange != null) face.LeftEyeXrange.weight = -(left.localPosition.x * -100f + all.localPosition.x * -100f);
            if (face.RightEyeXrange != null) face.RightEyeXrange.weight = -(right.localPosition.x * -100f + all.localPosition.x * -100f);
            if (face.LeftEyeYrange != null) face.LeftEyeYrange.weight = -(left.localPosition.y * -100f + all.localPosition.y * -100f);
            if (face.RightEyeYrange != null) face.RightEyeYrange.weight = right.localPosition.y * -100f + all.localPosition.y * -100f;
        }
        void PublishEars()
        {
            if (face._earTarget == null || face._earTarget.Count == 0) return;
            var baseGroups = face._earTarget[0]._faceGroupInfo;
            for (int side = 0; side < baseGroups.Count; side++)
            {
                var rest = baseGroups[side]._trsArray;
                // EarWeightJob0x49CBE40 consumes three weights in the authored TRS order,
                // restarting at the next side. Never collapse xyz to one scalar or sort names.
                if (rest.Count > 3) throw new InvalidOperationException("Native ear group exceeds its three authored segment weights.");
                for (int segment = 0; segment < rest.Count; segment++)
                {
                    var baseline = rest[segment];
                    Vector3 position = baseline._position, rotation = baseline._rotation, scale = baseline._scale;
                    foreach (var morph in face.EarMorphs)
                    {
                        if (morph.direction != (side != 0) || segment >= morph.trsArray.Count) continue;
                        float weight = earCurrent.TryGetValue(morph, out var value) ? value[segment] : 0f;
                        if (weight <= 0f) continue;
                        var delta = morph.trsArray[segment];
                        position += delta._position * weight; rotation += delta._rotation * weight;
                        if (delta._isValidScaleTransform) scale += delta._scale * weight;
                    }
                    Quaternion quaternion = RotationConvert.fromMaya(rotation);
                    var node = baseline.SpringRestPoseNode;
                    if (node != null && face.Container != null && face.Container.EnablePhysics)
                    {
                        node.RestLocalPosition = position; node.RestLocalRotation = quaternion; node.RestLocalScale = scale;
                        writtenEarRest[node] = (position, quaternion, scale);
                    }
                    if (baseline.transform != null)
                    {
                        baseline.transform.localPosition = position; baseline.transform.localRotation = quaternion; baseline.transform.localScale = scale;
                        writtenEarPose[baseline.transform] = new LiveNativeSystemTextSamplingRig.Pose(baseline.transform);
                    }
                }
            }
        }
        void SetCheek(bool visible, int type)
        {
            if (cheek == null) return;
            // StartSystemTextFacial passes (Cheek==1, Cheek, duration0, false, preset0).
            // The prepared initializer's ordered cheek bindings retain the actual textures.
            for (int i = 0; i < cheek.BindProperties.Count; i++) cheek.BindProperties[i].Value = visible && i == type - 1 ? 1f : 0f;
            var selected = visible && type > 0 && type <= cheek.BindProperties.Count ? cheek.BindProperties[type - 1] : null;
            if (selected?.BindMaterial != null)
            { selected.BindMaterial.SetTexture("_MainTex", selected.BindTexture); selected.BindMaterial.SetFloat(selected.PropertyName, 1f); }
            if (cheek.BindGameObject != null) cheek.BindGameObject.SetActive(visible && selected != null);
            writtenCheekValues = cheek.BindProperties.Select(property => property.Value).ToArray();
            writtenCheekActive = cheek.BindGameObject != null && cheek.BindGameObject.activeSelf;
            var material = cheek.BindProperties.FirstOrDefault()?.BindMaterial;
            if (material != null) { writtenCheekTexture = material.GetTexture("_MainTex"); writtenCheekRate = material.GetFloat("_CheekRate"); }
            cheekWritten = true;
        }
        public void SampleTween(LiveNativeSystemTextFrame frame)
        {
            RequireAlive(); if (begun) tail.SampleTween(frame);
        }
        public void StopFacial()
        {
            if (!begun) return;
            begun = false; sampleFace = false; faceAnimation = null; preset = null;
            var failures = new List<Exception>();
            void Restore(Action action) { try { action(); } catch (Exception cleanup) { failures.Add(cleanup); } }
            Restore(eyes.Stop);
            if (face != null)
            {
                foreach (var pair in savedFace)
                    if (writtenFace.TryGetValue(pair.Key, out float written) && pair.Key.weight == written) pair.Key.weight = pair.Value;
                if (face.NativeEyeBlink != null)
                {
                    if (!face.NativeEyeBlink.AutoBlink) face.NativeEyeBlink.AutoBlink = savedAutoBlink;
                    if (face.NativeEyeBlink.AutoDoubleBlink) face.NativeEyeBlink.AutoDoubleBlink = savedDoubleBlink;
                    if (face.NativeEyeBlink.LastFacePlayType == writtenPlayType)
                    {
                        face.NativeEyeBlink.LastFacePlayType = savedPlayType;
                        Restore(face.NativeEyeBlink.Clear);
                    }
                }
                if (face.Container != null && !face.Container.isAnimatorControl) face.Container.isAnimatorControl = savedAnimatorControl;
                Restore(() => { if (alive()) publishFace(); });
            }
            foreach (var pair in savedEffectLocators)
                if (writtenEffectLocators.TryGetValue(pair.Key, out var written) && written.Matches(pair.Key))
                    Restore(() => pair.Value.Apply(pair.Key));
            foreach (var pair in savedEffectValues)
                if (writtenEffectValues.TryGetValue(pair.Key, out float written) && pair.Key.Value == written) pair.Key.Value = pair.Value;
            foreach (var pair in drivenTears)
                Restore(() =>
                {
                    if (pair.Key == null || pair.Key.NativeRuntime == null || pair.Key.NativeRuntime.IsDisposed) return;
                    // Publish the current (conditionally restored) properties. ClearLocator
                    // would erase the normal effect owner's later binding unconditionally.
                    float Value(BindProperty.BindType type) => pair.Value.BindProperties.First(property => property.Type == type).Value;
                    pair.Key.ApplyNativeLocator(Value(BindProperty.BindType.TearWeight), Value(BindProperty.BindType.TearSelect),
                        Value(BindProperty.BindType.TearSide), Value(BindProperty.BindType.TearSpeed));
                });
            if (cheek != null && savedCheekValues != null && cheekWritten)
                Restore(() =>
                {
                    for (int i = 0; i < cheek.BindProperties.Count && i < savedCheekValues.Length; i++)
                        if (cheek.BindProperties[i].Value == writtenCheekValues[i]) cheek.BindProperties[i].Value = savedCheekValues[i];
                    var material = cheek.BindProperties.FirstOrDefault()?.BindMaterial;
                    if (material != null)
                    {
                        if (material.GetTexture("_MainTex") == writtenCheekTexture) material.SetTexture("_MainTex", savedCheekTexture);
                        if (material.GetFloat("_CheekRate") == writtenCheekRate) material.SetFloat("_CheekRate", savedCheekRate);
                    }
                    if (cheek.BindGameObject != null && cheek.BindGameObject.activeSelf == writtenCheekActive)
                        cheek.BindGameObject.SetActive(savedCheekActive);
                });
            savedFace.Clear(); faceFrom.Clear(); faceTo.Clear(); writtenFace.Clear();
            savedEffectLocators.Clear(); writtenEffectLocators.Clear(); savedEffectValues.Clear(); writtenEffectValues.Clear(); drivenTears.Clear();
            savedCheekValues = writtenCheekValues = null; cheekWritten = false;
            if (failures.Count != 0) throw new AggregateException("Native system-text model facial stop failed.", failures);
        }
        public void Reset()
        {
            if (disposed) return;
            var failures = new List<Exception>();
            void Restore(Action action) { try { action(); } catch (Exception cleanup) { failures.Add(cleanup); } }
            Restore(StopFacial); Restore(tail.Reset);
            foreach (var pair in savedEarPose)
                if (writtenEarPose.TryGetValue(pair.Key, out var written) && written.Matches(pair.Key))
                    Restore(() => pair.Value.Apply(pair.Key));
            foreach (var pair in savedEarRest)
                if (writtenEarRest.TryGetValue(pair.Key, out var written))
                    Restore(() =>
                    {
                        if (pair.Key.RestLocalPosition == written.Item1) pair.Key.RestLocalPosition = pair.Value.Item1;
                        if (pair.Key.RestLocalRotation == written.Item2) pair.Key.RestLocalRotation = pair.Value.Item2;
                        if (pair.Key.RestLocalScale == written.Item3) pair.Key.RestLocalScale = pair.Value.Item3;
                    });
            // Ear weights are borrowed inputs only; this target publishes three native
            // segment/rest values, not morph.weight. Never restore a field it did not write.
            savedEarWeights.Clear(); savedEarPose.Clear(); savedEarRest.Clear(); writtenEarPose.Clear(); writtenEarRest.Clear();
            earFrom.Clear(); earCurrent.Clear(); earAnimation = null;
            sessionBegun = false; faceSet = earSet = null; faceSecond = earSecond = false;
            faceDuration = earDuration = faceStartMotionTime = earStartMotionTime = 0f;
            if (failures.Count != 0) throw new AggregateException("Native system-text model reset failed.", failures);
        }
        public void Dispose()
        {
            if (disposed) return;
            var failures = new List<Exception>();
            void Release(Action action) { try { action(); } catch (Exception cleanup) { failures.Add(cleanup); } }
            Release(Reset); disposed = true;
            Release(() => earRig?.Dispose()); Release(() => faceRig?.Dispose());
            Release(() => ownedEyes?.Dispose()); Release(tail.Dispose);
            faceRig = earRig = null;
            if (failures.Count != 0) throw new AggregateException("Native system-text model teardown failed.", failures);
        }
    }
}
