using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using Gallop.Live.Cutt;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Gallop.Live
{
    // October PropsManager0x4D9C420 owns [actor, dress] lists (20x2), not a list of
    // whichever costumes happen to be visible. Ordinary creation0x4D216B0 evaluates
    // the same authored groups independently for EVERY reserved model.
    public class PropsManager : IDisposable
    {
        public sealed class PropsStageObjectWork
        {
            public LiveProp Prop { get; }
            public FakeShadowController Shadow { get; }
            public int ActorIndex { get; }
            public int DressIndex { get; }
            public int PropsIndex { get; }
            public int SourceGroupIndex { get; }
            public int BlinkObjectId => ActorIndex + 100; // Director0x4D21B4A.
            public string NameSuffixToken => Prop.NameSuffixToken; // '_' + actor, NOT prop/dress index.
            public string AssetKey { get; }
            public string FlareCollisionParamPath { get; }
            public Object FlareCollisionParameter { get; }
            public GameObject[] BlinkLightRootObjectArray => Prop.BlinkLightRootObjectArray;
            public Transform[] StageObjectTransformArray => Prop.StageObjectTransformArray;
            public UnityLensFlareController[] LensFlareControllerArray => Prop.LensFlareControllerArray;
            public bool IsEnabledBlinkLightRootObjectArray => Prop.IsEnabledBlinkLightRootObjectArray;
            public bool IsEnabledStageObjectTransformArray => Prop.IsEnabledStageObjectTransformArray;
            public bool IsEnabledLensFlareControllerArray => Prop.IsEnabledLensFlareControllerArray;
            internal PropsStageObjectWork(LiveProp prop, FakeShadowController shadow, int actor, int dress, int index,
                LivePropDescriptor descriptor, Object flareParameter)
            {
                Prop = prop; Shadow = shadow; ActorIndex = actor; DressIndex = dress; PropsIndex = index;
                SourceGroupIndex = descriptor.SourceGroupIndex; AssetKey = descriptor.AssetKey;
                FlareCollisionParamPath = descriptor.FlareCollisionParamPath; FlareCollisionParameter = flareParameter;
            }
        }

        const int OutfitSlots = 2; // CharacterObject.DRESS_COUNT / PropsManager.Initialize0x4D9C420.
        public static readonly int PROPS_TIMELINE_NAME_HASH_CENTER = LiveBgColor2Evaluator.NameHash("PropsCenter");
        // Native0x4D9D9E9 hashes the SAME literal a second time. Preserve this instead of
        // inventing a PropsOther special case. Other names retain their authored mask.
        public static readonly int PROPS_TIMELINE_NAME_HASH_OTHER = LiveBgColor2Evaluator.NameHash("PropsCenter");
        public static readonly int PROPS_TIMELINE_NAME_HASH_FLAGS = LiveBgColor2Evaluator.NameHash("PropsFlags");
        public const string NativeShadowAssetKey = "3d/env/live/common/shadow/pfb_env_live_cmn_shadow000"; //0x339B260.
        List<LiveProp>[,] props;
        List<FakeShadowController>[,] shadows;
        readonly Dictionary<int, List<PropsStageObjectWork>> stageWork = new Dictionary<int, List<PropsStageObjectWork>>();
        LiveTimelineCharaLocator[] locators = Array.Empty<LiveTimelineCharaLocator>();
        LiveActiveOutfitOwner[] outfits = Array.Empty<LiveActiveOutfitOwner>();
        bool[] ownsLocator = Array.Empty<bool>();
        Action<LiveLoadedModelParts, LiveLoadedModelParts>[] outfitCallbacks;
        IReadOnlyDictionary<string, UmaDatabaseEntry> assets;
        Func<UmaDatabaseEntry, IEnumerable<Object>> readAssets;
        readonly Dictionary<string, Object[]> loaded = new Dictionary<string, Object[]>(StringComparer.Ordinal);
        bool initialized, disposed, prepared, applied, postApplied, paused, seek, manualPause;
        int tick = -1;
        float deltaTime;
        public bool IsInitialized => initialized && !disposed;
        public event Action<PropsStageObjectWork> StageObjectsCreated;
        public event Action<PropsStageObjectWork> StageObjectsRemoving;
        public Func<int, PropCharacterMaterialState?> CharacterMaterialStateProvider { get; set; }
        public Func<Shader, Shader> MaterialShaderResolver { get; set; }
        public Func<int, bool> IsVariationEnabled { get; set; }
        // Optional compatibility boundary for old callers with an explicit original dress id.
        // Native callers never need it: every LiveModelPlan already owns the immutable id.
        public Func<UmaContainerCharacter, int> LegacyDressIdProvider { get; set; }
        // Viewer layer mapping is supplied by the session; native GetLayer(Chara=1) is
        // not a portable Unity layer number. Without a mapping, preserve the prefab layer.
        public int? InitialLayer { get; set; }

        public void Initialize(List<UmaContainerCharacter> charas)
        {
            if (charas == null) throw new ArgumentNullException(nameof(charas));
            if (charas.Count > LiveCharaSlots.Count) throw new ArgumentOutOfRangeException(nameof(charas));
            ReleaseRuntime(); disposed = false;
            locators = new LiveTimelineCharaLocator[charas.Count]; ownsLocator = new bool[charas.Count];
            outfits = new LiveActiveOutfitOwner[charas.Count];
            try
            {
                for (int i = 0; i < charas.Count; i++)
                {
                    if (charas[i] == null) continue; // empty original cast slot stays empty.
                    var locator = charas[i].LiveLocator;
                    if (locator == null) { locator = new LiveTimelineCharaLocator(charas[i]); ownsLocator[i] = true; }
                    locators[i] = locator; outfits[i] = locator.ModelOwner;
                }
                assets = UmaViewerMain.Instance != null ? UmaViewerMain.Instance.AbList : null;
                readAssets = ReadBundle; AllocateAndSubscribe();
            }
            catch { ReleaseRuntime(); throw; }
        }

        public void Initialize(IReadOnlyList<LiveTimelineCharaLocator> stableLocators,
            IReadOnlyList<LiveActiveOutfitOwner> outfitOwners, IReadOnlyDictionary<string, UmaDatabaseEntry> assetIndex,
            Func<UmaDatabaseEntry, IEnumerable<Object>> assetReader = null)
        {
            if (stableLocators == null || outfitOwners == null || assetIndex == null)
                throw new ArgumentNullException(stableLocators == null ? nameof(stableLocators) : outfitOwners == null ? nameof(outfitOwners) : nameof(assetIndex));
            if (stableLocators.Count != outfitOwners.Count || stableLocators.Count > LiveCharaSlots.Count)
                throw new ArgumentException("Native prop locators/outfit owners must preserve the same original actor slots.");
            for (int i = 0; i < stableLocators.Count; i++)
            {
                var locator = stableLocators[i]; var owner = outfitOwners[i];
                if (locator == null && owner == null) continue;
                if (locator == null || owner == null || owner.CurrentModel == null || !ReferenceEquals(locator.ModelOwner, owner)
                    || locator.ReservedModels.Count != owner.Models.Count)
                    throw new InvalidOperationException("Native props require the actor's stable initialized outfit locator at " + i + ".");
            }
            ReleaseRuntime(); disposed = false;
            locators = stableLocators.ToArray(); outfits = outfitOwners.ToArray(); ownsLocator = new bool[locators.Length];
            assets = assetIndex; readAssets = assetReader ?? ReadBundle;
            AllocateAndSubscribe();
        }
        void AllocateAndSubscribe()
        {
            props = new List<LiveProp>[LiveCharaSlots.Count, OutfitSlots];
            shadows = new List<FakeShadowController>[LiveCharaSlots.Count, OutfitSlots];
            for (int actor = 0; actor < LiveCharaSlots.Count; actor++)
                for (int dress = 0; dress < OutfitSlots; dress++)
                { props[actor, dress] = new List<LiveProp>(); shadows[actor, dress] = new List<FakeShadowController>(); }
            outfitCallbacks = new Action<LiveLoadedModelParts, LiveLoadedModelParts>[outfits.Length];
            for (int i = 0; i < outfits.Length; i++)
            {
                if (outfits[i] == null) continue;
                int actor = i;
                outfitCallbacks[i] = (oldModel, nextModel) => RefreshActor(actor);
                outfits[i].ActiveModelChanged += outfitCallbacks[i];
            }
            initialized = true; prepared = applied = postApplied = paused = seek = manualPause = false; tick = -1;
        }

        public void CreateAllProps(LiveTimelineData data)
        {
            if (!IsInitialized || data == null) return;
            DestroyAllProps(); loaded.Clear();
            var groups = data.propsSettings?.propsDataGroup;
            if (groups == null || groups.Length == 0) return;
            if (assets == null) throw new InvalidOperationException("Native props require the installed AbList index.");
            var unused = UnusedVariantProps(data, IsVariationEnabled);
            try
            {
                for (int actor = 0; actor < locators.Length; actor++)
                {
                    var locator = locators[actor]; if (locator == null) continue;
                    for (int dress = 0; dress < locator.ReservedModels.Count; dress++)
                    {
                        var pose = locator.ReservedModels[dress];
                        var context = outfits[actor] != null ? outfits[actor].Models[dress].Plan : pose.Container.NativeLiveParts?.Plan;
                        int charaId = context != null ? context.Actor.CharacterId : pose.Container.IsMob ? 1
                            : pose.Container.CharaEntry != null ? pose.Container.CharaEntry.Id : throw new InvalidOperationException("A props actor has no identity.");
                        bool needDress = HasDressCondition(groups);
                        int dressId = context != null ? context.DressId : needDress ? ResolveLegacyDress(pose.Container) : 0;
                        int gender = context != null ? context.Actor.Gender : ReadLegacyGender(pose.Container, groups.Any(g => g != null && g.isUseGenderDiffPropsId));
                        foreach (var descriptor in SelectSlots(groups, unused, actor, charaId, dressId, gender))
                        {
                            if (descriptor == null) CreateEmptyProps(actor, dress);
                            else CreateProp(descriptor, actor, dress);
                        }
                    }
                    SetScale(actor);
                }
                // Native clip registration precedes sampling. Apply's per-key lookup must not
                // depend on whichever clip happened to be last added to the Animation component.
                if (data.worksheetList != null)
                    foreach (var sheet in data.worksheetList)
                        if (sheet?.propsList != null)
                            foreach (var group in sheet.propsList)
                                if (group?.keys?.thisList != null)
                                    foreach (var key in group.keys.thisList)
                                        if (key?.AnimationClip != null)
                                        {
                                            var clip = key.AnimationClip;
                                            TargetPropsAction(LiveBgColor2Evaluator.NameHash(group.name), key.settingFlags, key.propsID,
                                                (prop, actor, dress, index) => prop.AddAnimationClip(clip, clip.name));
                                        }
            }
            catch { DestroyAllProps(); throw; }
            finally { loaded.Clear(); }
        }

        LiveProp CreateProp(LivePropDescriptor descriptor, int actorIndex, int dressIndex)
        {
            var prefab = ReadPrefab(descriptor.AssetKey);
            GameObject clothPrefab = null, shadowPrefab = descriptor.HasShadow ? ReadPrefab(NativeShadowAssetKey) : null;
            if (RequiresCloth(descriptor, prefab)) clothPrefab = ReadPrefab(descriptor.ClothAssetKey);
            Object flare = null;
            if (!string.IsNullOrEmpty(descriptor.FlareCollisionParamPath))
            {
                var objects = ReadExact(descriptor.FlareCollisionParamPath);
                // Main/flare owner validates the concrete native type. Never substitute a
                // different named asset or create guessed flare-collision primitives here.
                var candidates = objects.Where(obj => obj is ScriptableObject).ToArray();
                if (candidates.Length != 1) throw new InvalidOperationException("Missing/ambiguous native props flare parameter: " + descriptor.FlareCollisionParamPath);
                flare = candidates[0];
            }
            var root = Object.Instantiate(prefab); root.name = prefab.name;
            LiveProp prop = null; FakeShadowController shadow = null;
            PropsStageObjectWork work = null;
            int index = props[actorIndex, dressIndex].Count;
            bool stored = false;
            try
            {
                if (InitialLayer.HasValue)
                    foreach (var node in root.GetComponentsInChildren<Transform>(true)) node.gameObject.layer = InitialLayer.Value;
                prop = root.GetComponent<LiveProp>();
                if (prop == null) prop = root.AddComponent<LiveProp>();
                if (!prop.Initialize(actorIndex, dressIndex, locators[actorIndex], descriptor, this, clothPrefab))
                    throw new InvalidOperationException("Native props initialization rejected its renderer/attachment data: " + descriptor.AssetKey);
                if (shadowPrefab != null)
                {
                    var shadowRoot = Object.Instantiate(shadowPrefab); shadowRoot.name = shadowPrefab.name;
                    shadowRoot.transform.SetParent(prop.transform, true);
                    shadow = shadowRoot.GetComponent<FakeShadowController>();
                    if (shadow == null) throw new InvalidOperationException("Native prop shadow prefab did not bind Gallop.Live.FakeShadowController.");
                    shadow.RootTransform = prop.transform; shadow.LocationTransform = prop.transform;
                    shadow.MaterialShaderResolver = MaterialShaderResolver;
                    shadow.Initialize(); shadow.IsVisible = false;
                    shadow.SetOutfitActive(IsActiveOutfit(actorIndex, dressIndex));
                }
                props[actorIndex, dressIndex].Add(prop); shadows[actorIndex, dressIndex].Add(shadow); stored = true;
                work = new PropsStageObjectWork(prop, shadow, actorIndex, dressIndex, index, descriptor, flare);
                if (!stageWork.TryGetValue(actorIndex, out var list)) stageWork.Add(actorIndex, list = new List<PropsStageObjectWork>());
                list.Add(work);
                StageObjectsCreated?.Invoke(work);
                return prop;
            }
            catch
            {
                // Even a partially registered root gets a removal callback before destruction.
                try { if (work != null) StageObjectsRemoving?.Invoke(work); }
                finally
                {
                    if (work != null && stageWork.TryGetValue(actorIndex, out var list)) list.Remove(work);
                    if (stored) { props[actorIndex, dressIndex].RemoveAt(index); shadows[actorIndex, dressIndex].RemoveAt(index); }
                    try { shadow?.Dispose(); }
                    finally
                    {
                        try { prop?.Dispose(); }
                        finally { root.SetActive(false); LiveProp.DestroyOwned(root); }
                    }
                }
                throw;
            }
        }
        public void CreateEmptyProps(int actorIndex, int dressIndex)
        {
            RequireSlot(actorIndex, dressIndex);
            props[actorIndex, dressIndex].Add(null); shadows[actorIndex, dressIndex].Add(null); //0x4D9B870, keep native indices.
        }
        // propsID indexes matching groups per outfit. Disabled slots still consume an index.
        internal static IEnumerable<LivePropDescriptor> SelectSlots(LiveTimelinePropsSettings.PropsDataGroup[] groups,
            HashSet<(int actor, int prop)> unused, int actor, int charaId, int dressId, int gender)
        {
            int index = 0;
            for (int source = 0; source < groups.Length; source++)
            {
                var group = groups[source] ?? throw new InvalidOperationException("Null native props group at " + source);
                if (!LivePropContext.Matches(group, actor, charaId, dressId)) continue;
                yield return unused.Contains((actor, index++)) ? null : new LivePropDescriptor(group, gender, source);
            }
        }
        internal static HashSet<(int actor, int prop)> UnusedVariantProps(LiveTimelineData data, Func<int, bool> isVariationEnabled)
        {
            var enabled = new HashSet<(int, int)>(); var disabled = new HashSet<(int, int)>();
            if (data.worksheetList != null)
                foreach (var sheet in data.worksheetList)
                    if (sheet?.propsList != null)
                        foreach (var group in sheet.propsList)
                        {
                            if (group == null) continue;
                            bool excluded = !group.IsEnableVariation(isVariationEnabled);
                            if (group.keys?.thisList == null) continue;
                            foreach (var key in group.keys.thisList)
                            {
                                // GetUnusePropIndexList0x4D2569C: only explicit propsID>=0
                                // and positive masks contribute; negative/all keys do not.
                                if (key == null || key.propsID < 0 || key.settingFlags <= 0) continue;
                                for (int actor = 0; actor < LiveCharaSlots.Count; actor++)
                                    if ((key.settingFlags & (1 << actor)) != 0) (excluded ? disabled : enabled).Add((actor, key.propsID));
                            }
                        }
            disabled.ExceptWith(enabled); return disabled;
        }

        internal static bool RequiresCloth(LivePropDescriptor descriptor, GameObject prefab)
            => descriptor.Group == PropGroup.Chara && LiveCharaPoseBinding.TryAssetValue(prefab.GetComponent<AssetHolder>(), "use_cyspring", out float use)
                && (int)System.Math.Round(use, MidpointRounding.AwayFromZero) == 1;
        GameObject ReadPrefab(string nativeKey) => RequirePrefab(ReadExact(nativeKey), nativeKey);
        internal static GameObject RequirePrefab(IEnumerable<Object> objects, string nativeKey)
        {
            var result = objects.OfType<GameObject>().Where(obj => obj != null).ToArray();
            if (result.Length != 1) throw new InvalidOperationException("Native props prefab is missing/ambiguous: " + nativeKey);
            return result[0];
        }
        internal static UmaDatabaseEntry RequireEntry(IReadOnlyDictionary<string, UmaDatabaseEntry> assets, string nativeKey)
        {
            string key = LivePropContext.ResolveInstalledKey(assets, nativeKey);
            if (key == null || !string.Equals(key, nativeKey, StringComparison.OrdinalIgnoreCase)
                || !assets.TryGetValue(key, out var entry) || entry == null || entry.Name != key || entry.Type != UmaFileType._3d_cutt)
                throw new InvalidOperationException("Missing or invalid exact native props asset: " + nativeKey);
            return entry;
        }
        Object[] ReadExact(string nativeKey)
        {
            var entry = RequireEntry(assets, nativeKey);
            string key = entry.Name;
            if (loaded.TryGetValue(key, out var cached)) return cached;
            if (readAssets == (Func<UmaDatabaseEntry, IEnumerable<Object>>)ReadBundle)
                ValidateInstalledDependencies(key, new HashSet<string>(StringComparer.Ordinal), new HashSet<string>(StringComparer.Ordinal));
            var objects = readAssets(entry)?.Where(obj => obj != null).ToArray()
                ?? throw new InvalidOperationException("Native props asset reader returned null: " + key);
            loaded.Add(key, objects); return objects;
        }
        void ValidateInstalledDependencies(string key, HashSet<string> visited, HashSet<string> active)
        {
            if (active.Contains(key)) throw new InvalidOperationException("Cyclic native props asset prerequisite: " + key);
            if (!visited.Add(key)) return;
            if (!assets.TryGetValue(key, out var entry) || entry == null || !System.IO.File.Exists(entry.Path))
                throw new InvalidOperationException("Native props prerequisite is not installed locally: " + key);
            active.Add(key);
            foreach (string dependency in (entry.Prerequisites ?? string.Empty).Split(';'))
                if (dependency.Length != 0) ValidateInstalledDependencies(dependency, visited, active);
            active.Remove(key);
        }
        static IEnumerable<Object> ReadBundle(UmaDatabaseEntry entry)
        {
            // Never touch entry.FilePath (which can download). Dependencies were checked above.
            if (!System.IO.File.Exists(entry.Path)) throw new System.IO.FileNotFoundException("Native prop asset is not installed.", entry.Path);
            var bundle = UmaAssetManager.LoadAssetBundle(entry);
            if (bundle == null) throw new InvalidOperationException("Native prop bundle failed to load: " + entry.Name);
            return bundle.LoadAllAssets();
        }

        public bool TryGetProps(int charaIndex, int propsIndex, out LiveProp prop)
            => TryGetProps(charaIndex, charaIndex >= 0 && charaIndex < outfits.Length && outfits[charaIndex] != null ? outfits[charaIndex].ActiveModelIndex : 0, propsIndex, out prop);
        public bool TryGetProps(int actorIndex, int dressIndex, int propIndex, out LiveProp prop)
        {
            prop = null;
            if (!IsInitialized || actorIndex < 0 || actorIndex >= props.GetLength(0) || dressIndex < 0 || dressIndex >= OutfitSlots) return false;
            var list = props[actorIndex, dressIndex];
            if (propIndex < 0 || propIndex >= list.Count) return false;
            prop = list[propIndex]; return prop != null && prop.IsInitialized;
        }
        public int GetPropsCount(int actorIndex, int dressIndex)
            => IsInitialized && actorIndex >= 0 && actorIndex < props.GetLength(0) && dressIndex >= 0 && dressIndex < OutfitSlots ? props[actorIndex, dressIndex].Count : 0;
        public bool TryGetPropsAttachNodeTransform(int actorIndex, int dressIndex, int propIndex, int nodeIndex, out Transform node)
        { node = null; return TryGetProps(actorIndex, dressIndex, propIndex, out var prop) && prop.TryGetAttachNodeTransform(nodeIndex, out node); }
        public bool TryGetPropsStageObjectWorkList(int actorIndex, out List<PropsStageObjectWork> list)
            => stageWork.TryGetValue(actorIndex, out list);
        public PropCharacterMaterialState? GetCharacterMaterialState(int actorIndex) => CharacterMaterialStateProvider?.Invoke(actorIndex);

        public void TargetPropsAction(int settingFlags, int propsId, Action<LiveProp, int, int> action)
        {
            if (action == null) throw new ArgumentNullException(nameof(action));
            TargetPropsAction(PROPS_TIMELINE_NAME_HASH_FLAGS, settingFlags, propsId, (prop, actor, dress, index) => action(prop, actor, index));
        }
        public void TargetPropsAction(int timelineNameHash, int settingFlags, int propsId, Action<LiveProp, int, int, int> action)
        {
            if (!IsInitialized) return;
            if (action == null) throw new ArgumentNullException(nameof(action));
            int mask = settingFlags;
            if (timelineNameHash == PROPS_TIMELINE_NAME_HASH_CENTER) mask = 1;
            else if (timelineNameHash == PROPS_TIMELINE_NAME_HASH_OTHER) mask = (int)LiveCharaPositionFlag.All & ~1;
            for (int actor = 0; actor < props.GetLength(0); actor++)
            {
                if (mask > 0 && (mask & (1 << actor)) == 0) continue; //0x4D9D285 <=0 means all.
                for (int dress = 0; dress < OutfitSlots; dress++)
                {
                    var list = props[actor, dress];
                    if (propsId >= list.Count) continue;
                    if (propsId < 0) // Native accepts every negative value, not only -1.
                    {
                        for (int i = 0; i < list.Count; i++) if (list[i] != null && list[i].IsInitialized) action(list[i], actor, dress, i);
                    }
                    else if (list[propsId] != null && list[propsId].IsInitialized) action(list[propsId], actor, dress, propsId);
                }
            }
        }
        static int ResolveTargetMask(int timelineNameHash, int settingFlags)
        {
            if (timelineNameHash == PROPS_TIMELINE_NAME_HASH_CENTER) return 1;
            if (timelineNameHash == PROPS_TIMELINE_NAME_HASH_OTHER) return (int)LiveCharaPositionFlag.All & ~1;
            return settingFlags;
        }
        public void ApplyPropsUpdateInfo(in PropsUpdateInfo info)
        {
            if (!IsInitialized) return;
            int mask = ResolveTargetMask(info.TimelineNameHash, info.settingFlags);
            int propsId = info.propsID;
            float dt = prepared ? deltaTime : 0f;
            int actorCount = props.GetLength(0);
            for (int actor = 0; actor < actorCount; actor++)
            {
                if (mask > 0 && (mask & (1 << actor)) == 0) continue;
                for (int dress = 0; dress < OutfitSlots; dress++)
                {
                    var list = props[actor, dress];
                    if (propsId >= list.Count) continue;
                    int start = propsId < 0 ? 0 : propsId;
                    int end = propsId < 0 ? list.Count : propsId + 1;
                    for (int index = start; index < end; index++)
                    {
                        var prop = list[index];
                        if (prop == null || !prop.IsInitialized) continue;
                        prop.ChangeRenderState(info.renderEnable, info.isVisibleAttachedCharaLinked, info.autoSwitchLayerOnMirrorRendering,
                            info.isCastShadow, info.materialValueSet, dt);
                        if (!paused || seek)
                        {
                            if (info.isApplyAnimation && info.animationClip != null)
                                prop.UpdateAnimation(info.animationClip, info.animationClipName, info.startAnimationTime);
                            else prop.StopAnimation(info.clipFrame, info.isApplyReserveWarming);
                        }
                        var shadow = shadows[actor, dress][index];
                        if (shadow != null)
                        { shadow.IsVisible = info.renderEnable; shadow.SetOutfitActive(IsActiveOutfit(actor, dress)); }
                    }
                }
            }
        }
        public void ApplyAttach(in PropsAttachUpdateInfo info)
        {
            if (!IsInitialized) return;
            int mask = ResolveTargetMask(info.TimelineNameHash, info.settingFlags);
            int propsId = info.propsId;
            bool toProp = info.attachType == LiveTimelineKeyPropsAttachData.AttachType.Prop;
            int attachHash = !toProp ? (info.attachJointHash != 0 ? info.attachJointHash : LiveBgColor2Evaluator.NameHash(info.attachJointName)) : 0;
            int copyHash = !toProp ? (info.copyPositionJointHash != 0 ? info.copyPositionJointHash : LiveBgColor2Evaluator.NameHash(info.copyPositionJointName)) : 0;
            int actorCount = props.GetLength(0);
            for (int actor = 0; actor < actorCount; actor++)
            {
                if (mask > 0 && (mask & (1 << actor)) == 0) continue;
                for (int dress = 0; dress < OutfitSlots; dress++)
                {
                    var list = props[actor, dress];
                    if (propsId >= list.Count) continue;
                    int start = propsId < 0 ? 0 : propsId;
                    int end = propsId < 0 ? list.Count : propsId + 1;
                    for (int index = start; index < end; index++)
                    {
                        var prop = list[index];
                        if (prop == null || !prop.IsInitialized) continue;
                        if (toProp)
                            prop.ChangeAttach_ToProp(info.attachPropId, info.attachPropNodeName, info.offsetPosition, info.offsetRotation, info.offsetScale, info.isLinkAttachBone);
                        else
                            prop.ChangeAttach_ToCharaBone(attachHash, copyHash, info.offsetPosition, info.offsetRotation, info.offsetScale, info.isLinkAttachBone);
                    }
                }
            }
        }
        public void ApplyPropsLateUpdateInfo(in PropsLateUpdateInfo info)
        {
            if (!IsInitialized) return;
            int mask = ResolveTargetMask(info.TimelineNameHash, info.settingFlags);
            int propsId = info.propsID;
            int actorCount = props.GetLength(0);
            for (int actor = 0; actor < actorCount; actor++)
            {
                if (mask > 0 && (mask & (1 << actor)) == 0) continue;
                for (int dress = 0; dress < OutfitSlots; dress++)
                {
                    var list = props[actor, dress];
                    if (propsId >= list.Count) continue;
                    int start = propsId < 0 ? 0 : propsId;
                    int end = propsId < 0 ? list.Count : propsId + 1;
                    for (int index = start; index < end; index++)
                    {
                        var prop = list[index];
                        if (prop != null && prop.IsInitialized) prop.SetDirectionalLightParameter(info.materialValueSet);
                    }
                }
            }
        }

        public void ApplyParentConstraint(int actorIndex, int dressIndex, int propsIndex, bool enable, float weight,
            bool influenceOfSourceScale, IReadOnlyList<LivePropConstraintSource> sources)
        {
            if (TryGetProps(actorIndex, dressIndex, propsIndex, out var prop))
                prop.ApplyConstraint(enable, weight, influenceOfSourceScale, sources);
        }
        public bool TryResolveConstraintSource(int sourceType, int actorIndex, int dressIndex, int propId, string nodeName, out Transform node)
        {
            node = null;
            if (!IsInitialized || actorIndex < 0 || actorIndex >= locators.Length || locators[actorIndex] == null) return false;
            if (sourceType == 1)
                return TryGetProps(actorIndex, dressIndex, propId, out var prop) && prop.TryGetTransform(LiveBgColor2Evaluator.NameHash(nodeName), out node);
            if (sourceType != 0 || dressIndex < 0 || dressIndex >= locators[actorIndex].ReservedModels.Count) return false;
            node = locators[actorIndex].ReservedModels[dressIndex].Find(nodeName);
            return node != null;
        }
        public void ApplyBeforeAnimation(int logicalTick)
        {
            if (!IsInitialized || !prepared || logicalTick != tick) return;
            int actorCount = props.GetLength(0);
            for (int a = 0; a < actorCount; a++)
                for (int d = 0; d < OutfitSlots; d++)
                {
                    var list = props[a, d];
                    for (int i = 0; i < list.Count; i++)
                        if (list[i] != null && list[i].IsInitialized) list[i].ApplyBeforeAnimation(logicalTick);
                }
        }

        public void PrepareFrame(int logicalTick, float frameDeltaTime, bool isSeek = false, bool isPaused = false)
        {
            if (!IsInitialized) return;
            if (logicalTick < 0 || (prepared && logicalTick < tick)) throw new ArgumentOutOfRangeException(nameof(logicalTick));
            LiveProp.ValidateFinite(frameDeltaTime, nameof(frameDeltaTime));
            if (frameDeltaTime < 0f) throw new ArgumentOutOfRangeException(nameof(frameDeltaTime));
            if (prepared && logicalTick == tick) return;
            tick = logicalTick; deltaTime = frameDeltaTime; paused = manualPause || isPaused; seek = isSeek;
            prepared = true; applied = postApplied = false;
            int actorCount = props.GetLength(0);
            for (int a = 0; a < actorCount; a++)
                for (int d = 0; d < OutfitSlots; d++)
                {
                    var list = props[a, d];
                    for (int i = 0; i < list.Count; i++)
                        if (list[i] != null && list[i].IsInitialized) list[i].PrepareFrame(tick, deltaTime, isSeek, paused);
                }
        }
        public void ApplyAfterAnimation(int logicalTick)
        {
            if (!IsInitialized || !prepared || logicalTick != tick || applied) return;
            applied = true;
            int actorCount = props.GetLength(0);
            for (int a = 0; a < actorCount; a++)
                for (int d = 0; d < OutfitSlots; d++)
                {
                    var list = props[a, d];
                    for (int i = 0; i < list.Count; i++)
                        if (list[i] != null && list[i].IsInitialized) list[i].ApplyAfterAnimation(tick);
                }
            int shadowActors = shadows.GetLength(0);
            for (int a = 0; a < shadowActors; a++)
                for (int d = 0; d < OutfitSlots; d++)
                {
                    var shadowList = shadows[a, d];
                    for (int i = 0; i < shadowList.Count; i++)
                        if (shadowList[i] != null) shadowList[i].AlterLateUpdate();
                }
        }
        public void AlterLateUpdate()
        {
            if (!IsInitialized) return;
            if (prepared) ApplyAfterAnimation(tick);
            else
            {
                int actorCount = props.GetLength(0);
                for (int a = 0; a < actorCount; a++)
                    for (int d = 0; d < OutfitSlots; d++)
                    {
                        var list = props[a, d];
                        for (int i = 0; i < list.Count; i++)
                            if (list[i] != null && list[i].IsInitialized) list[i].AlterLateUpdate();
                    }
            }
        }
        public void AlterLateUpdatePost()
        {
            if (!IsInitialized || !prepared || !applied || postApplied) return;
            postApplied = true;
            int actorCount = props.GetLength(0);
            for (int a = 0; a < actorCount; a++)
                for (int d = 0; d < OutfitSlots; d++)
                {
                    var list = props[a, d];
                    for (int i = 0; i < list.Count; i++)
                        if (list[i] != null && list[i].IsInitialized) list[i].AlterLateUpdatePost();
                }
        }
        public void SetScale(int actorIndex)
        {
            if (!IsInitialized || actorIndex < 0 || actorIndex >= props.GetLength(0)) return;
            for (int dress = 0; dress < OutfitSlots; dress++) foreach (var prop in props[actorIndex, dress]) if (prop != null) prop.SetScale();
        }
        void RefreshActor(int actorIndex)
        {
            if (!IsInitialized) return;
            for (int dress = 0; dress < OutfitSlots; dress++)
            {
                foreach (var prop in props[actorIndex, dress]) if (prop != null) { prop.RefreshOutfitVisibility(); prop.SetScale(); }
                foreach (var shadow in shadows[actorIndex, dress]) if (shadow != null) shadow.SetOutfitActive(IsActiveOutfit(actorIndex, dress));
            }
        }
        bool IsActiveOutfit(int actorIndex, int dressIndex)
            => actorIndex < outfits.Length && outfits[actorIndex] != null ? outfits[actorIndex].ActiveModelIndex == dressIndex : dressIndex == 0;
        public void UpdateShadowFactor(int actorIndex, float shadowPower, ref Color color)
        {
            if (!IsInitialized || actorIndex < 0 || actorIndex >= shadows.GetLength(0)) return;
            for (int dress = 0; dress < OutfitSlots; dress++) foreach (var shadow in shadows[actorIndex, dress])
                if (shadow != null) { shadow.ShadowPower = shadowPower; shadow.MaxAlpha = color.a; shadow.Color = color; }
        }
        public void Pause() { manualPause = paused = true; }
        public void Resume() { manualPause = paused = false; }
        public void ReserveWarmingUpCySpring(int actorIndex, int dressIndex, float warmUpTime = 1f, int delayFrame = 0)
        { RequireSlot(actorIndex, dressIndex); foreach (var prop in props[actorIndex, dressIndex]) if (prop != null) prop.ReserveWarmingUpCySpring(warmUpTime, delayFrame); }
        public void StoreVisibleAll(bool visible) => ForEach(prop => { prop.IsVisibleBackup = prop.IsVisible; prop.SetVisible(visible); });
        public void RestoreVisibleAll() => ForEach(prop => prop.SetVisible(prop.IsVisibleBackup));
        public void SetLayerForMirrorCameraRendering(int layer, bool visibleHead) => ForEach(prop => prop.SetLayerForMirrorCameraRendering(layer, visibleHead));
        public void RestoreLayerAfterMirrorRendering() => ForEach(prop => prop.RestoreLayerAfterMirrorRendering());
        void ForEach(Action<LiveProp> action)
        {
            if (!IsInitialized) return;
            int actorCount = props.GetLength(0);
            for (int a = 0; a < actorCount; a++)
                for (int d = 0; d < OutfitSlots; d++)
                {
                    var list = props[a, d];
                    for (int i = 0; i < list.Count; i++)
                        if (list[i] != null && list[i].IsInitialized) action(list[i]);
                }
        }
        void RequireSlot(int actorIndex, int dressIndex)
        {
            if (!IsInitialized) throw new ObjectDisposedException(nameof(PropsManager));
            if (actorIndex < 0 || actorIndex >= props.GetLength(0) || dressIndex < 0 || dressIndex >= OutfitSlots) throw new ArgumentOutOfRangeException(nameof(actorIndex));
        }
        public void DestroyProps(int actorIndex)
        {
            if (props == null || actorIndex < 0 || actorIndex >= props.GetLength(0)) return;
            Exception failure = null;
            if (stageWork.TryGetValue(actorIndex, out var work))
            {
                foreach (var item in work.ToArray())
                    try { StageObjectsRemoving?.Invoke(item); } catch (Exception ex) { failure = failure ?? ex; }
                stageWork.Remove(actorIndex);
            }
            for (int dress = 0; dress < OutfitSlots; dress++)
            {
                for (int i = shadows[actorIndex, dress].Count - 1; i >= 0; i--)
                    if (shadows[actorIndex, dress][i] != null)
                        try { shadows[actorIndex, dress][i].Dispose(); } catch (Exception ex) { failure = failure ?? ex; }
                shadows[actorIndex, dress].Clear();
                for (int i = props[actorIndex, dress].Count - 1; i >= 0; i--)
                {
                    var prop = props[actorIndex, dress][i]; if (prop == null) continue;
                    var root = prop.gameObject;
                    try { prop.Dispose(); } catch (Exception ex) { failure = failure ?? ex; }
                    finally { root.SetActive(false); LiveProp.DestroyOwned(root); }
                }
                props[actorIndex, dress].Clear();
            }
            if (failure != null) throw new InvalidOperationException("A native prop owner failed during teardown; prop objects were still released.", failure);
        }
        void DestroyAllProps()
        {
            if (props == null) return;
            Exception failure = null;
            for (int actor = 0; actor < props.GetLength(0); actor++)
                try { DestroyProps(actor); } catch (Exception ex) { failure = failure ?? ex; }
            stageWork.Clear(); if (failure != null) throw failure;
        }
        void ReleaseRuntime()
        {
            try { DestroyAllProps(); }
            finally
            {
                if (outfitCallbacks != null)
                    for (int i = 0; i < outfits.Length; i++) if (outfits[i] != null && outfitCallbacks[i] != null) outfits[i].ActiveModelChanged -= outfitCallbacks[i];
                for (int i = 0; i < locators.Length; i++) if (ownsLocator[i]) locators[i]?.Dispose();
                props = null; shadows = null; initialized = prepared = applied = postApplied = false; loaded.Clear();
                locators = Array.Empty<LiveTimelineCharaLocator>(); outfits = Array.Empty<LiveActiveOutfitOwner>(); ownsLocator = Array.Empty<bool>();
                outfitCallbacks = null; assets = null; readAssets = null;
            }
        }
        public void Dispose()
        {
            if (disposed) return;
            try { ReleaseRuntime(); }
            finally
            {
                disposed = true; StageObjectsCreated = null; StageObjectsRemoving = null;
                CharacterMaterialStateProvider = null; MaterialShaderResolver = null; IsVariationEnabled = null; LegacyDressIdProvider = null;
            }
        }
        static bool HasDressCondition(IEnumerable<LiveTimelinePropsSettings.PropsDataGroup> groups)
            => groups.Any(group => group?.propsConditionGroup != null && group.propsConditionGroup.Any(cg => cg?.propsConditionData != null
                && cg.propsConditionData.Any(c => c != null && c.Type == LiveTimelinePropsSettings.PropsConditionType.DressId)));
        static int ReadLegacyGender(UmaContainerCharacter container, bool required)
        {
            var row = container.CharaData;
            if (row != null && row.Table.Columns.Contains("sex") && !row.IsNull("sex")) return Convert.ToInt32(row["sex"]);
            if (required) throw new InvalidOperationException("Gender-differentiated props require the actor's raw sex value.");
            return 0; // unused when no group requests gender selection; no content fallback.
        }
        int ResolveLegacyDress(UmaContainerCharacter container)
        {
            if (LegacyDressIdProvider != null) return LegacyDressIdProvider(container);
            var rows = UmaDatabaseController.Instance != null ? UmaDatabaseController.Instance.DressData : null;
            if (rows == null) throw new InvalidOperationException("Dress-conditioned props require an original dress id or raw dress_data.");
            string costume = container.IsGeneric ? container.VarCostumeIdShort : container.VarCostumeIdLong;
            int gender = ReadLegacyGender(container, true);
            var matches = rows.Where(row =>
            {
                int owner = Convert.ToInt32(row["chara_id"]);
                if (owner != 0 && (container.CharaEntry == null || owner != container.CharaEntry.Id)) return false;
                int body = Convert.ToInt32(row["body_type"]), sub = Convert.ToInt32(row["body_type_sub"]);
                string nativeCostume = body >= 100 ? sub.ToString("D2", CultureInfo.InvariantCulture)
                    : string.Format(CultureInfo.InvariantCulture, "{0:D4}_{1:D2}_{2:D2}", body, sub,
                        LiveNativeModelResolver.BodyParts(gender, Convert.ToInt32(row["body_shape"]), Convert.ToInt32(row["use_gender"]) != 0));
                return string.Equals(nativeCostume, costume, StringComparison.Ordinal);
            }).ToArray();
            if (matches.Length != 1) throw new InvalidOperationException("Legacy props costume has no unique raw dress id: " + costume + ". Supply LegacyDressIdProvider or the native outfit Initialize overload.");
            return Convert.ToInt32(matches[0]["id"]);
        }
    }
}
