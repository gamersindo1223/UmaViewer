using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using Gallop;
using Gallop.CutIn.Cutt;
using Mono.Data.Sqlite;
using UnityEngine;

// Order: ApplyTimeline(native facial fixed time) -> AdvanceAnimation(model delta) ->
// BeforeDrivenKeys(Unity delta) -> driven keys/presentation -> AfterDrivenKeys.
// Timeline writes precede eye Update/completion and AfterUpdate0x4B15790's model clock.
// Selection happens AFTER publishing this frame (EyeHighlightController0x4B15390).
// Rewinds require Reset plus replay of locator edges; a held locator is not an event.
public sealed class GachaEyeHighlight : IDisposable
{
    // StaticVariableDefine.CG3D.EyeHighlightController .cctor0x5156280:
    // public id 1 -> state 1/eye01/isLoopAnim; id 2 -> state 0/eye00/EyeOpeningOnly.
    public enum AnimationId { NoAnim = 0, Teary = 1, Twinkle = 2 }
    public enum TimeComparison { GreaterThan = 0, ApproximatelyGreaterThan = 1 }

    static readonly string[] Keys =
    {
        "eye_base_info_l", "eye_big_info_l", "eye_small_info_l", "eye_base_info_r",
        "eye_big_info_r", "eye_small_info_r", "eye_kira_info"
    };

    sealed class Part
    {
        public readonly Transform Target;
        public readonly Vector3 Position, Scale;
        public readonly Quaternion Rotation;
        public Transform Sample;
        public Vector3 AnimationPosition, AnimationScale;
        public Vector4 Animated, Final;
        Vector3 heldPosition, heldScale;
        Quaternion heldRotation;
        bool hasHeldDrivenPose;

        public Part(Transform target)
        {
            Target = target; Position = target.localPosition;
            Scale = target.localScale; Rotation = target.localRotation;
            Reset();
        }

        public void WriteDefault(Transform target)
        {
            target.localPosition = Position; target.localScale = Scale; target.localRotation = Rotation;
        }

        public void Reset()
        {
            AnimationPosition = Position; AnimationScale = Scale;
            Animated = Final = MakeParameter(Position, Scale);
            hasHeldDrivenPose = false;
            if (Target != null) WriteDefault(Target);
            if (Sample != null) WriteDefault(Sample);
        }

        public void Before(bool interpolate, float ratio, bool animated)
        {
            if (animated)
            {
                Target.localPosition = Sample.localPosition;
                Target.localScale = Sample.localScale;
                Target.localRotation = Sample.localRotation;
            }
            else WriteDefault(Target);
            // Part.BeforeApplyDrivenKey0x4B17890: last NON-interpolated animation-only
            // pose, not last frame's blended/driven pose. Rotation is position.z.
            if (interpolate)
            {
                Target.localPosition = Vector3.Lerp(AnimationPosition, Target.localPosition, ratio);
                Target.localScale = Vector3.Lerp(AnimationScale, Target.localScale, ratio);
            }
            else
            {
                AnimationPosition = Target.localPosition; AnimationScale = Target.localScale;
            }
            Animated = MakeParameter(Target.localPosition, Target.localScale);
        }

        public void ReapplyHeldDrivenKeys()
        {
            if (!hasHeldDrivenPose) return;
            // FaceDrivenKeyTarget.ChangeMorph -> FacialReset assigns the base pose,
            // then ProcessMorph adds authored deltas. Its final result is ABSOLUTE,
            // not a delta from Before's eye animation/interpolation pose.
            Target.localPosition = heldPosition;
            Target.localScale = heldScale;
            Target.localRotation = heldRotation;
        }

        public void After(bool interpolate)
        {
            // Capture the actual raw Transform input to Part.AfterApplyDrivenKey0x4B177C0,
            // BEFORE material mixing. Final contains animation z/w and is not a driven pose.
            // Never feed it (or the last interpolation result) back as an animation baseline.
            heldPosition = Target.localPosition; heldScale = Target.localScale;
            heldRotation = Target.localRotation; hasHeldDrivenPose = true;
            var driven = MakeParameter(heldPosition, heldScale);
            // Part.AfterApplyDrivenKey0x4B177C0 suppresses enlargement DURING interpolation.
            // Refresh only the scale baseline; the position baseline stays animation-only.
            if (!interpolate && Target.localScale.x > AnimationScale.x)
            {
                AnimationScale = Target.localScale; Animated = driven;
            }
            Final = new Vector4(driven.x, driven.y, Animated.z, Animated.w);
        }
    }

    readonly Part[] parts = new Part[Keys.Length];
    readonly List<(Renderer renderer, int slot, MaterialPropertyBlock saved)> materials
        = new List<(Renderer, int, MaterialPropertyBlock)>();
    readonly Vector4[] main = new Vector4[2], high1 = new Vector4[3], high2 = new Vector4[2];
    readonly MaterialPropertyBlock properties = new MaterialPropertyBlock();
    readonly Dictionary<int, Vector2> interpolation = new Dictionary<int, Vector2>();
    readonly AnimationClip[] clips = new AnimationClip[3];
    readonly HashSet<string> warnings = new HashSet<string>();
    readonly AssetHolder holder;
    readonly Action<string> warn;
    readonly Transform control;
    GameObject samplingRoot;
    GachaClipSampler sampler;
    AnimationClip evaluatedClip;
    int locatorType;
    float requestPlayTime, interpolateElapsed;
    TimeComparison interpolateComparison;
    bool disposed;

    public bool IsAvailable { get; }
    public bool AnimationsPrepared => sampler != null;
    public AnimationId CurrentAnimation { get; private set; }
    public float AnimationTime { get; private set; }
    public float PlaySpeed { get; private set; } = 1f;
    public bool IsPaused { get; set; }
    public bool IsInterpolating { get; private set; }
    public float InterpolationDuration { get; private set; }
    public float InterpolationRatio => InterpolationDuration > 0 ? interpolateElapsed / InterpolationDuration : 1f;
    public TimeComparison ComparisonType { get; set; }
    // IsSuppressEyeBlink0x4B165E0 checks EyeOpeningOnly, not Teary's loop flag.
    public bool SuppressEyeBlink => CurrentAnimation == AnimationId.Twinkle;

    public GachaEyeHighlight(UmaContainerCharacter character, Action<string> warn = null)
        : this(character != null && character.Head != null ? character.Head.GetComponent<AssetHolder>() : null,
            character != null && character.FaceDrivenKeyTarget?.DrivenKeyLocator != null
                ? GachaAttachmentRegistry.Find(character.FaceDrivenKeyTarget.DrivenKeyLocator, "Cheek_Ctrl") : null,
            character != null ? character.GetComponentsInChildren<Renderer>(true) : Array.Empty<Renderer>(), warn) { }

    // Explicit bindings also permit a parameter-only rig without a loaded eye shader.
    public GachaEyeHighlight(AssetHolder holder, Transform control, IEnumerable<Renderer> renderers,
        Action<string> warn = null)
    {
        this.holder = holder; this.control = control; this.warn = warn;
        if (holder?._assetTable?.list == null) return;
        for (int i = 0; i < Keys.Length; i++)
        {
            var value = holder._assetTable[Keys[i]];
            var node = value is GameObject go ? go.transform : value as Transform;
            if (node == null) return;
            parts[i] = new Part(node);
        }
        // MergeModel moves head renderers under the surviving body skeleton.
        foreach (var renderer in renderers ?? Enumerable.Empty<Renderer>())
        {
            if (renderer == null) continue;
            var shared = renderer.sharedMaterials;
            for (int i = 0; i < shared.Length; i++)
                if (shared[i] != null && shared[i].HasProperty("_EyePupliScale"))
                {
                    var saved = new MaterialPropertyBlock(); renderer.GetPropertyBlock(saved, i);
                    materials.Add((renderer, i, saved));
                }
        }
        IsAvailable = true;
    }

    public static Vector4 MakeParameter(Vector3 position, Vector3 scale)
        => new Vector4(position.x * 100f, -position.y * 100f,
            position.z * 1.7453292608261108f, scale.x); // MakeMaterialParameter0x4B17C00; bits0x3FDF66F3.

    public static Vector4 PreserveAnimationScale(Vector4 animation, Vector4 driven, bool interpolating = false)
    {
        if (!interpolating && driven.w > animation.w) animation = driven;
        return new Vector4(driven.x, driven.y, animation.z, animation.w);
    }

    public Vector4 GetParameter(string assetHolderKey)
    {
        int index = Array.IndexOf(Keys, assetHolderKey);
        if (index < 0) throw new ArgumentException("Unknown eye AssetHolder key.", nameof(assetHolderKey));
        return parts[index]?.Final ?? Vector4.zero;
    }

    public static string ClipKey(AnimationId animation)
    {
        switch (animation)
        {
            case AnimationId.Teary: return "anm_eye01";
            case AnimationId.Twinkle: return "anm_eye00";
            default: throw new ArgumentOutOfRangeException(nameof(animation));
        }
    }

    public static Dictionary<int, Vector2> ReadInterpolationTimes(SqliteConnection master)
    {
        if (master == null || master.State != ConnectionState.Open)
            throw new InvalidOperationException("An open master database is required.");
        var result = new Dictionary<int, Vector2>();
        using (var command = master.CreateCommand())
        {
            command.CommandText = "SELECT id, in_time, out_time FROM highlight_interpolate";
            using (var reader = command.ExecuteReader())
                while (reader.Read())
                    // GetInterpolateTime0x4B15B90 -> fixed-point conversion0x1F67DA0 (NOT milliseconds).
                    result.Add(reader.GetInt32(0), new Vector2(reader.GetInt32(1) * 0.0001f, reader.GetInt32(2) * 0.0001f));
        }
        return result;
    }

    public static Dictionary<int, Vector2> ReadLocalInterpolationTimes()
    {
        // Same file selection as UmaDatabaseController; no writes and no new database on a missing path.
        string file = Config.Instance.WorkMode == WorkMode.Standalone ? "master_umaviewer.mdb" : "master.mdb";
        string path = Path.Combine(Config.Instance.MainPath, "master", file);
        var settings = new SqliteConnectionStringBuilder { DataSource = path, ReadOnly = true, FailIfMissing = true };
        using (var connection = new SqliteConnection(settings.ConnectionString))
        {
            connection.Open();
            return ReadInterpolationTimes(connection);
        }
    }

    public static UmaDatabaseEntry ResolveClipAsset(UmaDatabaseEntry headAsset,
        IReadOnlyDictionary<string, UmaDatabaseEntry> index, AnimationId animation)
    {
        if (headAsset == null || string.IsNullOrEmpty(headAsset.Name)) throw new ArgumentException("A named head asset is required.", nameof(headAsset));
        if (index == null) throw new ArgumentNullException(nameof(index));
        string head = Path.GetFileName(headAsset.Name.Replace((char)92, '/'));
        if (!head.StartsWith("pfb_chr", StringComparison.OrdinalIgnoreCase))
            throw new NotSupportedException("Eye clips require the actual resolved head prefab asset: " + headAsset.Name);
        // ResourcePath.GetEyeHighlightAnimPath0x52A49F0 and shipped string literals:
        // anm_chr{chara}_{head}_facial_eye{clip}, or anm_chr{chara}_00_face{face}_facial_eye{clip}.
        // The resolved head preserves face/head overrides. No guessed directory or fallback to _00.
        string leaf = "anm_" + head.Substring("pfb_".Length) + "_facial_eye" + ClipKey(animation).Substring("anm_eye".Length);
        var matches = index.Values.Where(e => e != null && !string.IsNullOrEmpty(e.Name)
            && string.Equals(Path.GetFileName(e.Name.Replace((char)92, '/')), leaf, StringComparison.OrdinalIgnoreCase))
            .Distinct().ToArray();
        if (matches.Length != 1)
            throw new InvalidOperationException("Expected one indexed eye clip '" + leaf + "', found " + matches.Length + ".");
        return matches[0];
    }

    public IReadOnlyList<UmaDatabaseEntry> RequiredAnimationAssets(UmaDatabaseEntry headAsset,
        IReadOnlyDictionary<string, UmaDatabaseEntry> index)
    {
        if (!IsAvailable) return Array.Empty<UmaDatabaseEntry>();
        return new[] { AnimationId.Twinkle, AnimationId.Teary }.Where(UsesExternalClip)
            .Select(id => ResolveClipAsset(headAsset, index, id)).Distinct().ToArray();
    }

    bool UsesExternalClip(AnimationId animation)
        => holder?._assetTableValue?.list != null && holder._assetTableValue[ClipKey(animation)] > 0.5f;

    // Clips are BORROWED. The owner preflights local dependencies and owns bundle lifetime.
    // OverrideAnimationClips0x4B16BF0 seeds holder clips; PlayAnimation0x4B16D50 replaces them
    // with ResourcePath clips only when the corresponding AssetTableValue is present and > 0.5.
    public void PrepareAnimations(UmaDatabaseEntry headAsset, IReadOnlyDictionary<string, UmaDatabaseEntry> index,
        IReadOnlyDictionary<int, Vector2> interpolationSeconds, Func<UmaDatabaseEntry, AnimationClip> loadClip)
    {
        if (!IsAvailable || disposed) return;
        AnimationClip Load(AnimationId id)
        {
            if (!UsesExternalClip(id)) return holder._assetTable[ClipKey(id)] as AnimationClip;
            if (loadClip == null) throw new ArgumentNullException(nameof(loadClip));
            var entry = ResolveClipAsset(headAsset, index, id);
            var clip = loadClip(entry);
            if (clip == null) throw new InvalidOperationException("Missing authored highlight clip: " + entry.Name);
            return clip;
        }
        ConfigureAnimations(Load(AnimationId.Twinkle), Load(AnimationId.Teary), interpolationSeconds);
    }

    // Explicit injection supports an owner's cache and in-memory fixtures. Native asset order:
    // eye00/Twinkle, eye01/Teary. Missing clips remain missing; no synthetic fallback.
    public void ConfigureAnimations(AnimationClip twinkle, AnimationClip teary,
        IReadOnlyDictionary<int, Vector2> interpolationSeconds)
    {
        if (!IsAvailable || disposed) return;
        if (interpolationSeconds == null) throw new ArgumentNullException(nameof(interpolationSeconds));
        foreach (var pair in interpolationSeconds)
            if (!Finite(pair.Value.x) || !Finite(pair.Value.y) || pair.Value.x < 0 || pair.Value.y < 0)
                throw new ArgumentException("Invalid authored highlight interpolation time.", nameof(interpolationSeconds));
        if ((twinkle != null && twinkle.length <= 0) || (teary != null && teary.length <= 0))
            throw new ArgumentException("Highlight clips must contain an authored duration.");
        Reset();
        ReleaseSampler();
        interpolation.Clear();
        foreach (var pair in interpolationSeconds) interpolation.Add(pair.Key, pair.Value);
        clips[(int)AnimationId.Twinkle] = twinkle; clips[(int)AnimationId.Teary] = teary;
        CreateSampler();
        Reset();
    }

    void CreateSampler()
    {
        // Native animator binds beneath Eyes (0x4B15E50), not the humanoid animator. Sample
        // a private hierarchy so partial bindings cannot reset the body/face or leak driven poses.
        Transform root = parts[0].Target.parent;
        while (root != null && parts.Any(p => !p.Target.IsChildOf(root))) root = root.parent;
        if (root == null) throw new InvalidOperationException("Highlight locators have no shared animation root.");
        samplingRoot = new GameObject("GachaEyeHighlightSampler") { hideFlags = HideFlags.HideAndDontSave };
        var copies = new Dictionary<Transform, Transform> { [root] = samplingRoot.transform };
        Transform Copy(Transform source)
        {
            if (copies.TryGetValue(source, out var copy)) return copy;
            var parent = Copy(source.parent);
            if (parent.Find(source.name) != null) throw new InvalidOperationException("Ambiguous eye animation binding: " + source.name);
            copy = new GameObject(source.name) { hideFlags = HideFlags.HideAndDontSave }.transform;
            copy.SetParent(parent, false);
            copy.localPosition = source.localPosition; copy.localScale = source.localScale; copy.localRotation = source.localRotation;
            copies.Add(source, copy);
            return copy;
        }
        try
        {
            foreach (var part in parts) part.Sample = Copy(part.Target);
            sampler = new GachaClipSampler(samplingRoot.AddComponent<Animator>(), "Gacha eye highlights");
        }
        catch { ReleaseSampler(); throw; }
    }

    public bool PlayAnimation(AnimationId animation, bool immediate = false, float playSpeed = 1f)
    {
        if (!IsAvailable || disposed) return false;
        if ((int)animation < 0 || (int)animation >= clips.Length) throw new ArgumentOutOfRangeException(nameof(animation));
        if (!Finite(playSpeed)) throw new ArgumentOutOfRangeException(nameof(playSpeed));
        if (animation == CurrentAnimation) { PlaySpeed = playSpeed; return true; } // Same id never restarts.
        if (animation == AnimationId.NoAnim) { StopAnimation(); return true; }
        if (!AnimationsPrepared || clips[(int)animation] == null)
        {
            Warning("Cut-in " + animation + " requires its authored " + ClipKey(animation) + " clip and highlight_interpolate data; no substitute animation was used.");
            return false;
        }
        if (immediate || CurrentAnimation != AnimationId.NoAnim) ClearInterpolation();
        else BeginInterpolation(animation);
        CurrentAnimation = animation;
        AnimationTime = requestPlayTime;
        PlaySpeed = playSpeed;
        return true;
    }

    public void StopAnimation()
    {
        if (disposed || CurrentAnimation == AnimationId.NoAnim) return;
        // StopAnimation0x4B17240: interrupting an in-transition resets immediately; otherwise blend OUT.
        if (IsInterpolating) { ResetAnimation(); return; }
        BeginInterpolation(AnimationId.NoAnim);
        CurrentAnimation = AnimationId.NoAnim; AnimationTime = 0;
    }

    void BeginInterpolation(AnimationId next)
    {
        // Missing master row is explicitly zero in GetInterpolateTime0x4B15B90.
        interpolation.TryGetValue((int)next, out var incoming);
        interpolation.TryGetValue((int)CurrentAnimation, out var outgoing);
        InterpolationDuration = Mathf.Max(incoming.x, outgoing.y);
        interpolateElapsed = 0; IsInterpolating = true;
        interpolateComparison = ComparisonType; // Native InterpolateParam snapshots the comparison for this transition.
    }

    void ClearInterpolation() { IsInterpolating = false; InterpolationDuration = 0; interpolateElapsed = 0; }

    public void AdvanceAnimation(float modelDeltaTime)
    {
        if (!IsAvailable || disposed || !AnimationsPrepared) return;
        if (!Finite(modelDeltaTime) || modelDeltaTime < 0) throw new ArgumentOutOfRangeException(nameof(modelDeltaTime));
        // Update0x4B17590 checks the existing unwrapped time AFTER timeline writes,
        // before AfterUpdate0x4B15790 advances with ModelController.DeltaTime.
        // Never use held cut time, facial/body loop count or interpolation delta here.
        // GetNormalizePlayTimeWithLoop0x30AD930 divides by the last connected clip, and returns
        // zero before any clip is connected. A newly requested end-time pose must be evaluated once.
        if (CurrentAnimation == AnimationId.Twinkle && evaluatedClip != null && AnimationTime / evaluatedClip.length >= 1f)
            StopAnimation();
        if (CurrentAnimation != AnimationId.NoAnim && !IsPaused) AnimationTime += modelDeltaTime * PlaySpeed;
        SampleAnimation();
    }

    public void SetAnimationTime(float seconds)
    {
        if (!IsAvailable || disposed || !AnimationsPrepared) return;
        if (!Finite(seconds)) throw new ArgumentOutOfRangeException(nameof(seconds));
        AnimationTime = seconds;
        SampleAnimation(); // UpdateEyeHighlightAnimation0x4B17450: set absolute time, evaluate with zero delta.
    }

    void SampleAnimation()
    {
        foreach (var part in parts) part.WriteDefault(part.Sample);
        if (CurrentAnimation != AnimationId.NoAnim)
        {
            // 0x30AE7A0 passes RAW time to AnimationClipPlayable.SetTime. Unity uses authored
            // loopTime/cycle settings; no modulo, forced loop, clamp, invented duration or frame rate.
            evaluatedClip = clips[(int)CurrentAnimation];
            sampler.Sample(evaluatedClip, AnimationTime);
        }
    }

    public void ApplyTimeline(TimelineKeyCharacterMotionData key, float facialFixedTime, float timeScale = 1f)
    {
        if (!IsAvailable || disposed || key == null) return;
        if (!Finite(facialFixedTime) || !Finite(timeScale)) throw new ArgumentOutOfRangeException(nameof(facialFixedTime));
        // AlterUpdate_Motion0x4880DA0 (called each update by0x4882500) resets on EVERY
        // evaluation of a reset-marked key, not only when the motion key changes.
        if (key.ResetEyeHighlightAnimation) ResetAnimation();
        // UpdateAnimation_Facial0x480EE80 -> SetDrivenKeyTime0x4CA26F0. Supply native
        // PrevFacialFixedTime (with head/speed/end handling), NOT normalized time.
        // Independent flags: request a NEW state's start vs seek the EXISTING animation.
        float time = facialFixedTime * timeScale;
        if (key.IsEyeHighlightPlayTime) requestPlayTime = time;
        if (key.IsNeedUpdateEyeHighlightFromTimeline) SetAnimationTime(time);
    }

    // Direct gacha UpdateView0x3217510 -> AlterUpdate0x46EF9F0 -> ExternalUpdate0x482BFA0
    // still evaluates the held timeline. WaitTap0x4704C20 / WaitVoiceEnd0x4704E00 freeze
    // cut time and skip springs, NOT eye/model clocks. Do not call ProcessLocator here:
    // ChangeMorph/FacialResetAll would overwrite ear/body spring rest transforms.
    // Explicit viewer Pause remains the session's early return: do not call this while UI-paused.
    public void RefreshHeldFrame(TimelineKeyCharacterMotionData key, float facialFixedTime,
        float modelDeltaTime, float interpolationDeltaTime, bool pupilEnabled,
        Action reapplyHeldEyeTransforms = null, float timeScale = 1f)
    {
        if (!IsAvailable || disposed) return;
        ApplyTimeline(key, facialFixedTime, timeScale);
        AdvanceAnimation(modelDeltaTime);
        BeforeDrivenKeys(interpolationDeltaTime);
        if (reapplyHeldEyeTransforms != null) reapplyHeldEyeTransforms();
        else ReapplyHeldDrivenKeys();
        AfterDrivenKeys(pupilEnabled);
    }

    // Replays only the seven bound eye transforms cached by the last AfterDrivenKeys.
    // This is an ABSOLUTE post-driven pose (the viewer's facial-reset path), never an
    // inferred additive delta. A different rig must supply its own eye-only reapply
    // callback to RefreshHeldFrame, or use the public Before/AfterDrivenKeys hooks.
    // With no captured pose yet, leave the newly sampled eye animation untouched.
    public void ReapplyHeldDrivenKeys()
    {
        if (!IsAvailable || disposed) return;
        foreach (var part in parts) part.ReapplyHeldDrivenKeys();
    }

    public void BeforeDrivenKeys() => BeforeDrivenKeys(0f);

    public void BeforeDrivenKeys(float interpolationDeltaTime)
    {
        if (!IsAvailable || disposed) return;
        if (!Finite(interpolationDeltaTime) || interpolationDeltaTime < 0) throw new ArgumentOutOfRangeException(nameof(interpolationDeltaTime));
        // InterpolateParam.Update0x4B23200 uses Unity Time.deltaTime, NOT model delta or animation speed.
        if (IsInterpolating)
        {
            interpolateElapsed += interpolationDeltaTime;
            // Strict >, including zero-duration's ratio=1. ApproximatelyGreaterThan uses
            // bits0x3F7FFFEF (.rdata RVA0x5C55E7C); don't replace with >= or guessed epsilon.
            float threshold = interpolateComparison == TimeComparison.ApproximatelyGreaterThan ? 0.9999989867210388f : 1f;
            if (InterpolationRatio > threshold) ClearInterpolation();
        }
        foreach (var part in parts) part.Before(IsInterpolating, InterpolationRatio, CurrentAnimation != AnimationId.NoAnim);
    }

    public void AfterDrivenKeys(bool pupilEnabled)
    {
        if (!IsAvailable || disposed) return;
        foreach (var part in parts) part.After(IsInterpolating);
        main[0] = parts[0].Final; main[1] = parts[3].Final;
        high1[0] = parts[1].Final; high1[1] = parts[2].Final; high1[2] = parts[6].Final;
        high2[0] = parts[4].Final; high2[1] = parts[5].Final;
        foreach (var item in materials)
        {
            if (item.renderer == null) continue;
            item.renderer.GetPropertyBlock(properties, item.slot);
            if (properties.isEmpty) item.renderer.GetPropertyBlock(properties);
            properties.SetVectorArray("_MainParam", main);
            properties.SetVectorArray("_HighParam1", high1);
            properties.SetVectorArray("_HighParam2", high2);
            properties.SetFloat("_EyePupliScale", pupilEnabled ? 1f : 0f); // EnableEyePupli0x4C984A0.
            item.renderer.SetPropertyBlock(properties, item.slot);
        }
        // HighlightKeyLocator.AfterDrivenKey0x4B22D30: nonnegative Z*100, ties-to-even, EDGES only.
        // Remember unknown types too, but never dispatch them or substitute another animation.
        if (control != null && !IsPaused) // Pause/ResumeAnimation0x4B16D20/0x4B17210 also gate the locator.
        {
            int type = Mathf.RoundToInt(Mathf.Max(0, control.localPosition.z * 100f));
            if (type != locatorType)
            {
                locatorType = type;
                if (type >= 0 && type < clips.Length) PlayAnimation((AnimationId)type);
            }
        }
        requestPlayTime = 0; // AfterApplyDrivenKey0x4B15390 consumes the request once.
    }

    public void ResetAnimation()
    {
        if (disposed) return;
        ClearInterpolation(); CurrentAnimation = AnimationId.NoAnim; AnimationTime = 0;
        // Native Reset0x4B17120 deliberately does NOT reset HighlightKeyLocator's remembered type.
    }

    public void Reset()
    {
        if (!IsAvailable || disposed) return;
        ResetAnimation(); locatorType = 0; requestPlayTime = 0; evaluatedClip = null;
        PlaySpeed = 1; IsPaused = false;
        foreach (var part in parts) part.Reset();
    }

    static bool Finite(float value) => !float.IsNaN(value) && !float.IsInfinity(value);
    void Warning(string message) { if (warnings.Add(message)) warn?.Invoke(message); }

    void ReleaseSampler()
    {
        sampler?.Dispose(); sampler = null;
        if (samplingRoot != null)
        {
            if (Application.isPlaying) UnityEngine.Object.Destroy(samplingRoot);
            else UnityEngine.Object.DestroyImmediate(samplingRoot);
        }
        samplingRoot = null;
    }

    public void Dispose()
    {
        if (disposed) return;
        disposed = true;
        ReleaseSampler();
        foreach (var part in parts) if (part?.Target != null) part.WriteDefault(part.Target);
        foreach (var item in materials)
            if (item.renderer != null) item.renderer.SetPropertyBlock(item.saved.isEmpty ? null : item.saved, item.slot);
        Array.Clear(clips, 0, clips.Length); evaluatedClip = null;
    }
}
