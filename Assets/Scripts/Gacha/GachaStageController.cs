using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Gallop.CutIn.Cutt;
using UnityEngine;

// Shared, session-owned GachaBGController reconstruction. No model loading,
// random draw, global camera mutation, or ownership of per-cut borrowed tracks.
// Integration: Prepare -> Bind(all cuts) -> Enter(cut) -> Evaluate(local seconds).
// Reset borrowed tracks, then Enter; evaluate ordinary tracks, then this stage,
// then compose the camera. Dispose borrowed tracks before disposing this owner.
public sealed class GachaStageController : IDisposable
{
    // Exact ResourcePath/string literals resolved through AbList, not guessed directories.
    public const string CourseAssetKey = "3d/env/gacha/gacha_chara00/pfb_env_gacha_chara00_base00";
    public const string CorridorAssetKey = "3d/env/gacha/gacha_chara00/pfb_env_gacha_chara00_corridor00";
    public const string NormalGateAssetKey = "3d/env/gacha/gacha_chara00/pfb_env_gacha_chara00_gate00_normal";
    public const string GoldGateAssetKey = "3d/env/gacha/gacha_chara00/pfb_env_gacha_chara00_gate00_sr";
    public const string RainbowGateAssetKey = "3d/env/gacha/gacha_chara00/pfb_env_gacha_chara00_gate00_ssr";
    // Native literal slots 0x186FE2960/0x186FE2B98; PlayGateOpen/SetGateOpen.
    public const string GateOpeningAssetKey = "3d/motion/gacha/bg/type00/anm_gac_type00_chr_gate_001_bg_gate_open01";
    public const string GateOpenedAssetKey = "3d/motion/gacha/bg/type00/anm_gac_type00_chr_gate_001_bg_gate_open02";
    public const string GateSfxSheetName = "snd_sfx_gacha_000"; // GateDoor.PlayEffect 0x3207530
    private const string EffectPath = "3d/effect/gacha/pfb_eff_gacha_"; // ResourcePath0x52A60C0, {0:000}
    public const int NativeGateCount = 10; // InitGate0x31F95F0 allocates ten even for a single result.

    [Serializable]
    public sealed class GateAction
    {
        public int CharaIndex;
        public bool IsPlayEffect, IsChangeGate, IsGateOpen;
        public int Frame;
    }

    private sealed class Command
    {
        public int Frame;
        public long Token;
        public GateAction Action;
    }

    private sealed class Cut
    {
        public GachaPreviewCut Spec;
        public CutInTimelineWorkSheet Sheet;
        public float Start, Duration;
        public GachaStageCamera Camera;
        public readonly List<Command> Commands = new List<Command>();
        public bool CapturesDefaults;
        public readonly List<(TimelineBackGroundData data, GameObject root)> Backgrounds
            = new List<(TimelineBackGroundData, GameObject)>();
    }

    private readonly Dictionary<int, Cut> cuts = new Dictionary<int, Cut>();
    private readonly Dictionary<int, GameObject> backgrounds = new Dictionary<int, GameObject>();
    private readonly Dictionary<int, GachaStagePose> backgroundPoses = new Dictionary<int, GachaStagePose>();
    private readonly Dictionary<int, GachaClipSampler> backgroundAnimations = new Dictionary<int, GachaClipSampler>();
    private readonly List<GachaStageGate> gates = new List<GachaStageGate>();
    private readonly List<AssetBundle> ownedBundles = new List<AssetBundle>();
    private readonly List<Stream> ownedStreams = new List<Stream>();
    private readonly Dictionary<string, UnityEngine.Object> assets = new Dictionary<string, UnityEngine.Object>(StringComparer.Ordinal);
    private readonly GachaStageGate.State[] states = new GachaStageGate.State[NativeGateCount];
    private readonly Vector3[] initialPositions = new Vector3[NativeGateCount];
    private readonly bool[] hasInitialPosition = new bool[NativeGateCount];
    private GachaPreviewRequest request;
    private Transform parent;
    private Cut current;
    private GachaStageParticles billboard;
    private bool prepared, disposed;
    public GachaStageCamera.State CameraState { get; private set; }
    public Vector3 CameraOffset => CameraState.Offset;
    public int GateCount => gates.Count;

    // loadAsset is optional for in-memory fixtures or an owner's existing local
    // cache. A returned asset is BORROWED. This controller owns only its clones.
    public void Prepare(GachaPreviewRequest preview, Transform sessionRoot,
        IReadOnlyDictionary<string, UmaDatabaseEntry> index,
        Func<UmaDatabaseEntry, Type, UnityEngine.Object> loadAsset = null)
    {
        if (disposed) throw new ObjectDisposedException(nameof(GachaStageController));
        if (prepared) throw new InvalidOperationException("A stage is prepared once.");
        if (preview == null) throw new ArgumentNullException(nameof(preview));
        if (sessionRoot == null) throw new ArgumentNullException(nameof(sessionRoot));
        if (index == null) throw new ArgumentNullException(nameof(index));
        request = preview; parent = sessionRoot;
        try
        {
            var requirements = RequiredAssets(preview, index);
            if (loadAsset == null) PrepareLocalBundles(requirements);
            UnityEngine.Object Load(string key, Type type)
            {
                if (assets.TryGetValue(key, out var cached)) return cached;
                var entry = Exact(index, key);
                var asset = loadAsset != null ? loadAsset(entry, type) : LoadLocalAsset(entry, type);
                if (asset == null || !type.IsInstanceOfType(asset)) throw new InvalidOperationException("Missing authored " + type.Name + ": " + key);
                assets.Add(key, asset);
                return asset;
            }
            GameObject Prefab(string key) => (GameObject)Load(key, typeof(GameObject));
            AddBackground(0, Prefab(CourseAssetKey));
            if (preview.IncludeIntroduction) AddBackground(1, Prefab(CorridorAssetKey));
            if (!preview.CutInOnly)
            {
                ApplyVariants();
                var prefabs = new GameObject[3];
                prefabs[0] = Prefab(NormalGateAssetKey);
                if (NeedsRarity(preview, 2)) prefabs[1] = Prefab(GoldGateAssetKey);
                if (NeedsRarity(preview, 3)) prefabs[2] = Prefab(RainbowGateAssetKey);
                var effects = new GameObject[3];
                // GateDoor.PlayEffect0x3207530 maps normal/SR/SSR to 37/11/12.
                for (int rarity = 1; rarity <= 3; rarity++)
                    if (NeedsRarity(preview, rarity)) effects[rarity - 1] = Prefab(GateEffectAssetKey(rarity));
                var opening = (AnimationClip)Load(GateOpeningAssetKey, typeof(AnimationClip));
                var opened = (AnimationClip)Load(GateOpenedAssetKey, typeof(AnimationClip));
                Transform course = backgrounds[0].transform;
                for (int i = 0; i < NativeGateCount; i++)
                {
                    Transform locator = RequireNode(course, "pos_gate_" + (i + 1).ToString("D2"));
                    int initial = i < preview.DrawCount ? preview.InitialDoorRarities[i] : 1;
                    int final = i < preview.DrawCount ? Math.Min(3, preview.Results[i].Rarity) : 1;
                    gates.Add(new GachaStageGate(locator, prefabs, effects, opening, opened, initial, final));
                }
                int effectId = BillboardEffectId(preview.GateVariant);
                if (effectId != 0) billboard = new GachaStageParticles(Prefab(EffectKey(effectId)), RequireNode(course, "gate01"));
            }
            foreach (var root in backgrounds.Values) root.SetActive(false);
            prepared = true;
        }
        catch { Dispose(); throw; } // A failed prepare leaves no partial stage or graph.
    }

    // The per-cut GachaPrefabTrack must BORROW this instance: no Instantiate and
    // no Destroy in the track's Dispose. Native GetGameObject0x31F8450 ignores the
    // loadedType after dispatch and indexes the shared dictionary by positionIndex.
    public GameObject GetLoadedBackground(int positionIndex)
    {
        CheckPrepared();
        if (!backgrounds.TryGetValue(positionIndex, out var root))
            throw new InvalidOperationException("Unprepared gacha background position " + positionIndex + ".");
        return root;
    }

    // Pass this sampler with the borrowed root into the per-cut track. It must
    // NOT construct a second PlayableGraph for the shared Animator or dispose
    // this one. Only the active cut may call Sample on this borrowed sampler.
    public GachaClipSampler GetBackgroundSampler(int positionIndex)
    {
        GetLoadedBackground(positionIndex);
        return backgroundAnimations[positionIndex];
    }

    public void Bind(GachaPreviewCut specification, CutInTimelineWorkSheet sheet, float start, float duration)
    {
        CheckPrepared();
        if (specification == null) throw new ArgumentNullException(nameof(specification));
        if (sheet == null) throw new ArgumentNullException(nameof(sheet));
        if (cuts.ContainsKey(specification.InstanceId)) throw new InvalidOperationException("Duplicate gacha cut instance.");
        if (specification.InstanceId < 0 || specification.ResultIndex < -1 || specification.ResultIndex >= request.DrawCount)
            throw new ArgumentOutOfRangeException(nameof(specification));
        if (duration < 0 || float.IsNaN(duration) || float.IsInfinity(duration) || float.IsNaN(start) || float.IsInfinity(start))
            throw new ArgumentOutOfRangeException(nameof(duration));
        var cut = new Cut { Spec = specification, Sheet = sheet, Start = start, Duration = duration,
            Camera = new GachaStageCamera(sheet._eventKeys, request.DrawCount, specification.EntryFrame) };
        int ordinal = 0;
        if (sheet._eventKeys?.thisList != null)
            foreach (var key in sheet._eventKeys.thisList)
                foreach (var item in key.eventList)
                {
                    // GateAction.IsFireOldFrame0x5BDDD0 returns false. An entry
                    // after an event does not replay its effect/open command.
                    if (item.eventId != 9 || key._frame < specification.EntryFrame) { ordinal++; continue; }
                    if (string.IsNullOrWhiteSpace(item.serializedParamter)) throw new InvalidOperationException("Missing gate action JSON.");
                    var action = JsonUtility.FromJson<GateAction>(item.serializedParamter);
                    if (action == null) throw new InvalidOperationException("Invalid gate action JSON.");
                    action.Frame = key._frame;
                    cut.Commands.Add(new Command { Frame = key._frame, Action = action,
                        Token = ((long)specification.InstanceId << 32) | (uint)ordinal++ });
                }
        cut.Commands.Sort((a, b) => a.Frame != b.Frame ? a.Frame.CompareTo(b.Frame) : a.Token.CompareTo(b.Token));
        foreach (var background in sheet._bgList)
            if (background?._keys?._loadedType == 1)
                cut.Backgrounds.Add((background, GetLoadedBackground(background._keys._positionIndex)));
        Vector3[] defaults = null;
        if (!HasInitialPositions && !request.CutInOnly && (specification.Phase == GachaPreviewPhase.StartingGates ||
            (!request.IncludeIntroduction && specification.InstanceId == 0 && sheet._characterList.Count >= request.DrawCount)))
            defaults = SampleInitialPositions(cut);
        cut.CapturesDefaults = defaults != null;
        cuts.Add(specification.InstanceId, cut);
        if (defaults != null) CaptureInitialPositions(defaults);
    }

    // Optional assertion for the owner's borrowed GachaPrefabTrack. The stage
    // neither evaluates nor disposes it, preventing duplicate graph/clone owners.
    public void Bind(GachaPreviewCut specification, TimelineBackGroundData data, GachaPrefabTrack track)
    {
        CheckPrepared();
        if (specification == null || !cuts.TryGetValue(specification.InstanceId, out var cut))
            throw new InvalidOperationException("Bind the cut before its background track.");
        if (data?._keys?._loadedType != 1 || track == null || !cut.Backgrounds.Any(b => ReferenceEquals(b.data, data)))
            throw new InvalidOperationException("Background is not a shared track of this cut.");
        if (track.Root != GetLoadedBackground(data._keys._positionIndex))
            throw new InvalidOperationException("LoadedType1 track cloned a background instead of borrowing it.");
    }

    public void Enter(GachaPreviewCut specification)
    {
        CheckPrepared();
        if (specification == null || !cuts.TryGetValue(specification.InstanceId, out var cut))
            throw new InvalidOperationException("Unbound gacha cut.");
        // Hold no old particle time after a seek, even when seeking to the same
        // cut/time. A borrowed background reset may have deactivated its children.
        billboard?.Hide();
        foreach (var gate in gates) gate.ResetEffects();
        current = cut;
        foreach (var pair in backgroundPoses)
        {
            pair.Value.Restore();
            backgrounds[pair.Key].SetActive(false);
        }
        if (!request.CutInOnly) ApplyVariants();
        CameraState = current.Camera.Evaluate(GachaTimelineMath.Seconds(specification.EntryFrame));
    }

    public void Evaluate(float localTime)
    {
        CheckPrepared();
        if (current == null) throw new InvalidOperationException("Enter a gacha cut before evaluation.");
        if (float.IsNaN(localTime) || float.IsInfinity(localTime)) throw new ArgumentOutOfRangeException(nameof(localTime));
        CameraState = current.Camera.Evaluate(localTime);
        float presentationTime = current.Start + localTime - GachaTimelineMath.Seconds(current.Spec.EntryFrame);
        // Rebuild tiny logical state from cut identity and time, not event flags
        // left by a prior frame. Repeated assets, seeks and skipped cuts commute.
        // Unoccupied slots start open when the common gates cut starts
        // (SetInitGateOpen0x31FC560), not during corridor initialization.
        bool initializedGates = cuts.Values.Any(c => c.Spec.InstanceId <= current.Spec.InstanceId &&
            c.Spec.Phase == GachaPreviewPhase.StartingGates);
        for (int i = 0; i < states.Length; i++)
            states[i] = new GachaStageGate.State
            {
                Rarity = i < request.DrawCount ? request.InitialDoorRarities[i] : 1,
                VisibleRarity = 1, EffectToken = -1,
                Open = initializedGates && i >= request.DrawCount, InstantOpen = initializedGates && i >= request.DrawCount
            };
        foreach (var cut in cuts.Values.OrderBy(c => c.Spec.InstanceId))
        {
            if (cut.Spec.InstanceId > current.Spec.InstanceId) break;
            bool active = cut == current;
            float time = active ? localTime : GachaTimelineMath.Seconds(cut.Spec.EntryFrame) + cut.Duration;
            ApplyEntry(cut);
            int frame = GachaTimelineMath.Frame(time);
            foreach (var command in cut.Commands)
            {
                if (command.Frame > frame) break;
                ApplyCommand(cut, command);
            }
            if (cut.Camera.Evaluate(time).HidePanEffects)
                for (int i = 0; i < states.Length; i++) states[i].EffectToken = -1;
            if (!active) ApplyExit(cut);
        }
        // Do not toggle a shared root off/on every frame: that resets child
        // animators and playOnAwake particles despite an unchanged cut.
        foreach (var root in backgrounds.Values)
        {
            bool visible = false;
            foreach (var binding in current.Backgrounds)
            {
                if (binding.root != root) continue;
                var key = GachaTimelineMath.Current(binding.data._keys.thisList, GachaTimelineMath.Frame(localTime));
                visible |= key != null && key._visible;
            }
            if (root.activeSelf != visible) root.SetActive(visible);
        }
        // Per-cut visibility/animation can reset variant nodes, so enforce the
        // explicitly requested native presentation AFTER ordinary track sampling.
        if (!request.CutInOnly) ApplyVariants();
        for (int i = 0; i < gates.Count; i++) gates[i].Evaluate(states[i], presentationTime);
        if (billboard != null)
        {
            if (backgrounds[0].activeSelf) billboard.Evaluate(0, Mathf.Max(0, presentationTime));
            else billboard.Hide();
        }
    }

    public int GetVisibleDoorRarity(int index)
    {
        if (index < 0 || index >= states.Length) throw new ArgumentOutOfRangeException(nameof(index));
        return states[index].VisibleRarity;
    }

    public bool IsGateOpen(int index)
    {
        if (index < 0 || index >= states.Length) throw new ArgumentOutOfRangeException(nameof(index));
        return states[index].Open;
    }

    public int GetGateEffectRarity(int index)
    {
        if (index < 0 || index >= states.Length) throw new ArgumentOutOfRangeException(nameof(index));
        return states[index].EffectToken < 0 ? 0 : states[index].EffectRarity;
    }

    private void ApplyEntry(Cut cut)
    {
        int result = cut.Spec.ResultIndex;
        if (cut.Spec.Phase == GachaPreviewPhase.Promotion && result >= 0)
        {
            // StepUp.Play0x32049D0 changes assigned rarity, not the visible mesh.
            // Event9 later reveals it and spawns the matching effect.
            if (cut.Spec.DoorRarity < 1 || cut.Spec.DoorRarity > 3)
                throw new InvalidOperationException("Promotion needs its explicit native door rarity.");
            states[result].Rarity = cut.Spec.DoorRarity;
        }
        else if (result >= 0 && (cut.Spec.Phase == GachaPreviewPhase.CommonReveal ||
            (cut.Spec.Phase == GachaPreviewPhase.CharacterReveal && request.Results[result].Rarity < 3)))
        {
            // R1/R2.Play0x3202C20 and R3_1.Play0x32040D0 call SetGateOpen.
            states[result].Rarity = Math.Min(3, request.Results[result].Rarity);
            SetOpened(result);
        }
        else if (cut.Spec.Phase == GachaPreviewPhase.Completion)
        {
            // GachaCutCharaResult.Play 0x320D590 -> GachaBGController.SetGateOpen 0x31FC300.
            for (int i = 0; i < states.Length; i++)
            {
                if (i < request.DrawCount) states[i].Rarity = Math.Min(3, request.Results[i].Rarity);
                SetOpened(i);
            }
        }
    }

    private void ApplyExit(Cut cut)
    {
        if (cut.Spec.Phase == GachaPreviewPhase.StartingGates)
        {
            // Common.OnEnd0x3202350 reveals all assigned doors and removes the
            // flash effects. It does not open every populated gate.
            for (int i = 0; i < states.Length; i++)
            {
                if (i < request.DrawCount) states[i].VisibleRarity = states[i].Rarity;
                states[i].EffectToken = -1;
            }
        }
        else if (cut.Spec.Phase == GachaPreviewPhase.GateExit && cut.Spec.ResultIndex >= 0)
            SetOpened(cut.Spec.ResultIndex); // GateStart.OnEnd0x3202830
    }

    private void SetOpened(int index)
    {
        states[index].VisibleRarity = states[index].Rarity;
        states[index].Open = states[index].InstantOpen = true;
    }

    public static int ResolveGateActionIndex(int charaIndex, int currentResultIndex, int drawCount)
    {
        // OnGachaGateAction0x46FE680: ANY negative selector means current result.
        if (drawCount < 1 || drawCount > NativeGateCount) throw new ArgumentOutOfRangeException(nameof(drawCount));
        int result = charaIndex < 0 ? currentResultIndex : charaIndex;
        // Change/open address the ten physical gates. Only PlayEffect is bounded
        // by draw count (0x31FC2B0/0x31FB530 versus 0x31FB460).
        return result >= 0 && result < NativeGateCount ? result : -1;
    }

    private void ApplyCommand(Cut cut, Command command)
    {
        var action = command.Action;
        int index = ResolveGateActionIndex(action.CharaIndex, cut.Spec.ResultIndex, request.DrawCount);
        if (index < 0) return;
        float at = cut.Start + GachaTimelineMath.Seconds(command.Frame - cut.Spec.EntryFrame);
        // Native dispatch order: change -> effect -> open.
        if (action.IsChangeGate) states[index].VisibleRarity = states[index].Rarity;
        if (action.IsPlayEffect && index < request.DrawCount)
        {
            states[index].EffectToken = command.Token;
            states[index].EffectTime = at;
            states[index].EffectRarity = states[index].Rarity;
        }
        if (action.IsGateOpen)
        {
            states[index].Open = true;
            states[index].InstantOpen = false;
            states[index].OpenTime = at;
        }
    }

    private Vector3[] SampleInitialPositions(Cut cut)
    {
        // Native captures the first common cut's locators, indexed by worksheet
        // group ORDER, not CharaIndex. Pre-sampling those authored position clips
        // makes seeking directly to result7 independent of whether cut0 ran.
        if (cut.Sheet._characterList == null || cut.Sheet._characterList.Count == 0) return null;
        int count = Math.Min(request.DrawCount, cut.Sheet._characterList.Count);
        if (count < request.DrawCount)
            throw new InvalidOperationException("Not enough starting position locators for the selected results.");
        var probe = new GameObject("Gacha position sampling");
        GachaClipSampler sampler = null;
        try
        {
            probe.transform.SetParent(parent, false);
            sampler = new GachaClipSampler(probe.AddComponent<Animator>(), probe.name);
            float time = GachaTimelineMath.Seconds(cut.Spec.EntryFrame);
            var values = new Vector3[request.DrawCount];
            for (int i = 0; i < values.Length; i++)
            {
                var motion = GachaTimelineMath.Current(cut.Sheet._characterList[i]._characterMotionKeys?.thisList, cut.Spec.EntryFrame);
                if (motion?._positionClip == null)
                    throw new InvalidOperationException("Missing authored starting position motion for result slot " + i + ".");
                probe.transform.localPosition = Vector3.zero;
                probe.transform.localRotation = Quaternion.identity;
                probe.transform.localScale = Vector3.one;
                float local = GachaTimelineMath.MotionTime(time, motion._frame, motion._motionHeadTime,
                    motion._playSpeed, motion._isPositionClipHeadTime, motion._positionClipHeadTime,
                    motion._positionClipPlaySpeed, motion._positionClip.length, motion._loop);
                sampler.Sample(motion._positionClip, local);
                values[i] = probe.transform.position;
            }
            return values;
        }
        finally { sampler?.Dispose(); GachaStagePose.Destroy(probe); }
    }

    // Call after sampling common starting-gates position locators at their first
    // evaluated frame. Input WORLD positions: 0x3202090/0x3201F10 read position.
    public void PrepareInitialPositions(CutInTimelineWorkSheet startingGateSheet)
    {
        CheckPrepared();
        if (HasInitialPositions) return;
        if (startingGateSheet == null) throw new ArgumentNullException(nameof(startingGateSheet));
        var layout = new Cut
        {
            Spec = new GachaPreviewCut(-1, GachaPreviewPhase.StartingGates, -1, string.Empty),
            Sheet = startingGateSheet
        };
        var positions = SampleInitialPositions(layout);
        if (positions == null) throw new InvalidOperationException("Starting-gate layout has no authored character positions.");
        CaptureInitialPositions(positions);
    }

    public void CaptureInitialPositions(IReadOnlyList<Vector3> sampledWorldPositions)
    {
        CheckPrepared();
        if (sampledWorldPositions == null || sampledWorldPositions.Count < request.DrawCount)
            throw new ArgumentException("Supply every sampled result-slot position.", nameof(sampledWorldPositions));
        for (int i = 0; i < request.DrawCount; i++)
        {
            if (hasInitialPosition[i]) continue;
            initialPositions[i] = parent.InverseTransformPoint(sampledWorldPositions[i]);
            hasInitialPosition[i] = true;
        }
    }

    public Vector3 GetInitialPosition(int resultIndex)
    {
        CheckPrepared();
        if (resultIndex < 0 || resultIndex >= request.DrawCount) throw new ArgumentOutOfRangeException(nameof(resultIndex));
        if (!hasInitialPosition[resultIndex])
            throw new InvalidOperationException("Sample starting-gates locators before requesting default result positions.");
        return initialPositions[resultIndex];
    }

    public Vector3 GetInitialPosition(TimelineCharacterGroupData group, GachaPreviewCut cut)
    {
        CheckPrepared();
        if (group == null || cut == null || cut.ResultIndex < 0) return Vector3.zero;
        if (group._characterKeys == null || group._characterKeys._characterType != 0) return Vector3.zero;
        return GetResultPositionOffset(cut);
    }

    // Camera callers use this SAME default exactly once, divided by the model
    // scale inside the scaled animation hierarchy (GachaStageCamera.ComposePosition).
    public Vector3 GetResultPositionOffset(GachaPreviewCut cut)
    {
        CheckPrepared();
        if (cut == null || cut.ResultIndex < 0) return Vector3.zero;
        if (cut.Phase == GachaPreviewPhase.Promotion || cut.Phase == GachaPreviewPhase.GateExit ||
            cut.Phase == GachaPreviewPhase.CommonReveal ||
            (cut.Phase == GachaPreviewPhase.CharacterReveal && request.Results[cut.ResultIndex].Rarity < 3) ||
            (cuts.TryGetValue(cut.InstanceId, out var binding) && binding.CapturesDefaults))
            return GetInitialPosition(cut.ResultIndex);
        // Unique SSR.Play0x3203460 resets the offset. The one exception is when
        // it is the very first cut: CharaBase.LateUpdate0x3201700 captures defaults
        // once and calls SetCharaDefaultPosOffset even for that first unique cut.
        return Vector3.zero;
    }

    public bool HasInitialPositions => request != null && Enumerable.Range(0, request.DrawCount).All(i => hasInitialPosition[i]);

    private void AddBackground(int position, GameObject prefab)
    {
        var root = UnityEngine.Object.Instantiate(prefab, parent, false);
        root.name = prefab.name;
        backgrounds.Add(position, root);
        backgroundPoses.Add(position, new GachaStagePose(root.transform));
        var animator = root.GetComponent<Animator>();
        if (animator == null) animator = root.AddComponent<Animator>();
        backgroundAnimations.Add(position, new GachaClipSampler(animator, root.name));
    }

    private void ApplyVariants()
    {
        if (backgrounds.TryGetValue(1, out var corridor))
        {
            RequireNode(corridor.transform, "door_normal").gameObject.SetActive(request.CorridorVariant == 1);
            RequireNode(corridor.transform, "door_ssr").gameObject.SetActive(request.CorridorVariant == 2);
        }
        if (!backgrounds.TryGetValue(0, out var course)) return;
        var gate = RequireNode(course.transform, "gate01");
        int variant = BillboardVariant(request.GateVariant);
        RequireNode(gate, "monitor_1_a_long_shot_star").gameObject.SetActive(variant == 1);
        RequireNode(gate, "monitor_2_the_favorite_star").gameObject.SetActive(variant == 2);
        RequireNode(gate, "monitor_3_eclipse_first_the_rest_nowhere").gameObject.SetActive(variant == 3);
        var numbers = RequireNode(gate, "gate_number");
        for (int i = 0; i < NativeGateCount; i++)
            RequireNode(numbers, "number_" + (i + 1).ToString("D2")).gameObject.SetActive(i < request.DrawCount);
    }

    public static int BillboardVariant(int gateVariant)
    {
        // InitGate0x31F95F0: 1 normal; 2/3/7 favorite; 4/5/6 eclipse.
        switch (gateVariant)
        {
            case 1: return 1;
            case 2: case 3: case 7: return 2;
            case 4: case 5: case 6: return 3;
            default: throw new ArgumentOutOfRangeException(nameof(gateVariant));
        }
    }

    public static int BillboardEffectId(int gateVariant)
    {
        BillboardVariant(gateVariant);
        // InitGate0x31F95F0: ResourcePath effect5 for 5/7, effect6 for 3/6.
        return gateVariant == 5 || gateVariant == 7 ? 5 : gateVariant == 3 || gateVariant == 6 ? 6 : 0;
    }

    public static string GateEffectAssetKey(int rarity)
    {
        switch (rarity)
        {
            case 1: return EffectKey(37);
            case 2: return EffectKey(11);
            case 3: return EffectKey(12);
            default: throw new ArgumentOutOfRangeException(nameof(rarity));
        }
    }

    public static string GateEffectCueName(int rarity)
    {
        // GateDoor.PlayEffect 0x3207530 maps NORMAL/GOLD/RAINBOW to 015/016/017 on snd_sfx_gacha_000.
        switch (rarity)
        {
            case 1: return "snd_sfx_gacha_015";
            case 2: return "snd_sfx_gacha_016";
            case 3: return "snd_sfx_gacha_017";
            default: throw new ArgumentOutOfRangeException(nameof(rarity));
        }
    }

    public static IReadOnlyList<TimelineSoundData> BuildGateEffectSoundTracks(
        GachaPreviewRequest preview, GachaPreviewCut specification, CutInTimelineWorkSheet sheet)
    {
        if (preview == null) throw new ArgumentNullException(nameof(preview));
        if (specification == null) throw new ArgumentNullException(nameof(specification));
        if (sheet == null || sheet._eventKeys?.thisList == null || preview.CutInOnly)
            return Array.Empty<TimelineSoundData>();

        var keys = new List<TimelineKeySoundData>();
        foreach (var key in sheet._eventKeys.thisList)
        {
            if (key == null || key._frame < specification.EntryFrame || key.eventList == null) continue;
            foreach (var item in key.eventList)
            {
                if (item == null || item.eventId != 9 || string.IsNullOrWhiteSpace(item.serializedParamter)) continue;
                var action = JsonUtility.FromJson<GateAction>(item.serializedParamter);
                if (action == null || !action.IsPlayEffect) continue;
                int index = ResolveGateActionIndex(action.CharaIndex, specification.ResultIndex, preview.DrawCount);
                if (index < 0 || index >= preview.DrawCount) continue;
                int rarity = specification.Phase == GachaPreviewPhase.Promotion && index == specification.ResultIndex
                    ? specification.DoorRarity
                    : preview.InitialDoorRarities[index];
                if (rarity < 1 || rarity > 3) continue;
                keys.Add(new TimelineKeySoundData
                {
                    _frame = key._frame,
                    _seData = new SoundData
                    {
                        _enable = true,
                        _play = true,
                        _sheetName = GateSfxSheetName,
                        _id = GateEffectCueName(rarity),
                        _volume = 1f
                    }
                });
            }
        }
        if (keys.Count == 0) return Array.Empty<TimelineSoundData>();
        var tracks = new List<TimelineSoundData>(keys.Count);
        foreach (var soundKey in keys)
        {
            tracks.Add(new TimelineSoundData
            {
                _keys = new TimelineKeySoundDataList
                {
                    thisList = new List<TimelineKeySoundData> { soundKey }
                }
            });
        }
        return tracks.AsReadOnly();
    }

    private static string EffectKey(int id) => EffectPath + id.ToString("D3");
    private static bool NeedsRarity(GachaPreviewRequest preview, int rarity)
        => preview.InitialDoorRarities.Any(r => r == rarity) || preview.Results.Any(r => Math.Min(r.Rarity, 3) == rarity);

    private static Transform RequireNode(Transform root, string path)
        => root.Find(path) ?? throw new InvalidOperationException("Missing authored stage node " + root.name + "/" + path);

    public static IReadOnlyList<UmaDatabaseEntry> RequiredAssets(GachaPreviewRequest preview,
        IReadOnlyDictionary<string, UmaDatabaseEntry> index)
    {
        if (preview == null) throw new ArgumentNullException(nameof(preview));
        if (index == null) throw new ArgumentNullException(nameof(index));
        var keys = new List<string> { CourseAssetKey };
        if (!preview.CutInOnly)
        {
            keys.Add(NormalGateAssetKey);
            keys.Add(GateOpeningAssetKey);
            keys.Add(GateOpenedAssetKey);
            if (NeedsRarity(preview, 2)) keys.Add(GoldGateAssetKey);
            if (NeedsRarity(preview, 3)) keys.Add(RainbowGateAssetKey);
            for (int rarity = 1; rarity <= 3; rarity++)
                if (NeedsRarity(preview, rarity)) keys.Add(GateEffectAssetKey(rarity));
            int billboardId = BillboardEffectId(preview.GateVariant);
            if (billboardId != 0) keys.Add(EffectKey(billboardId));
        }
        if (preview.IncludeIntroduction) keys.Add(CorridorAssetKey);
        var ordered = new List<UmaDatabaseEntry>();
        var visiting = new HashSet<string>(StringComparer.Ordinal);
        var complete = new HashSet<string>(StringComparer.Ordinal);
        void Visit(string key)
        {
            if (complete.Contains(key)) return;
            if (!visiting.Add(key)) throw new InvalidOperationException("Cyclic stage asset dependency: " + key);
            var entry = Exact(index, key);
            if (!string.IsNullOrEmpty(entry.Prerequisites))
                foreach (string dependency in entry.Prerequisites.Split(';'))
                    if (!string.IsNullOrWhiteSpace(dependency)) Visit(dependency);
            visiting.Remove(key); complete.Add(key); ordered.Add(entry);
        }
        foreach (string key in keys) Visit(key);
        return ordered.AsReadOnly();
    }

    private static UmaDatabaseEntry Exact(IReadOnlyDictionary<string, UmaDatabaseEntry> index, string key)
    {
        if (!index.TryGetValue(key, out var entry) || entry == null || entry.Name != key)
            throw new InvalidOperationException("Missing exact stage asset: " + key);
        return entry;
    }

    private readonly Dictionary<string, AssetBundle> bundles = new Dictionary<string, AssetBundle>(StringComparer.Ordinal);

    private void PrepareLocalBundles(IReadOnlyList<UmaDatabaseEntry> entries)
    {
        // Validate the complete closure BEFORE loading anything. Never use
        // UmaDatabaseEntry.FilePath or LoadAssetBundle's downloading path.
        foreach (var entry in entries)
            if (!File.Exists(entry.Path)) throw new FileNotFoundException("Stage asset is not local: " + entry.Name, entry.Path);
        foreach (var entry in entries)
        {
            if (!entry.IsAssetBundle) continue;
            AssetBundle bundle;
            if (UmaAssetManager.instance != null && UmaAssetManager.Exist(entry.Name))
                bundle = UmaAssetManager.Get(entry.Name);
            else
            {
                if (entry.IsEncrypted)
                {
                    // Unity can read the stream when LoadAllAssets runs later.
                    // Its lifetime is the owned bundle's lifetime, not this call.
                    var stream = new UmaAssetBundleStream(entry.Path, entry.FKey);
                    ownedStreams.Add(stream);
                    bundle = AssetBundle.LoadFromStream(stream);
                }
                else bundle = AssetBundle.LoadFromFile(entry.Path);
                if (bundle == null) throw new InvalidOperationException("Cannot load local stage asset: " + entry.Name);
                ownedBundles.Add(bundle);
            }
            bundles.Add(entry.Name, bundle);
        }
    }

    private UnityEngine.Object LoadLocalAsset(UmaDatabaseEntry entry, Type type)
    {
        if (!bundles.TryGetValue(entry.Name, out var bundle)) throw new InvalidOperationException("Unloaded stage asset: " + entry.Name);
        string leaf = Path.GetFileName(entry.Name);
        var matches = bundle.LoadAllAssets(type).Where(a => string.Equals(a.name, leaf, StringComparison.OrdinalIgnoreCase)).ToArray();
        if (matches.Length != 1) throw new InvalidOperationException("Expected one exact " + type.Name + " in " + entry.Name);
        return matches[0];
    }

    private void CheckPrepared()
    {
        if (disposed) throw new ObjectDisposedException(nameof(GachaStageController));
        if (!prepared) throw new InvalidOperationException("Prepare a gacha stage first.");
    }

    public void Dispose()
    {
        if (disposed) return;
        disposed = true;
        billboard?.Dispose();
        foreach (var gate in gates) gate.Dispose();
        gates.Clear();
        foreach (var sampler in backgroundAnimations.Values) sampler.Dispose();
        backgroundAnimations.Clear();
        foreach (var root in backgrounds.Values) GachaStagePose.Destroy(root);
        backgrounds.Clear(); backgroundPoses.Clear(); cuts.Clear(); assets.Clear(); bundles.Clear();
        // Cached bundles are borrowed. Release only this stage's new bundles.
        for (int i = ownedBundles.Count - 1; i >= 0; i--) if (ownedBundles[i] != null) ownedBundles[i].Unload(false);
        ownedBundles.Clear();
        foreach (var stream in ownedStreams) stream.Dispose();
        ownedStreams.Clear(); current = null;
    }
}
