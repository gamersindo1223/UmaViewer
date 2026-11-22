using System;
using System.Collections.Generic;
using System.IO;
using Gallop.Live.Cutt;
using UnityEngine;

namespace Gallop.Live
{
    /// <summary>Immutable source identities. A duplicate name is never a duplicate group.</summary>
    public sealed class LiveNativeEffectPlan
    {
        public sealed class Entry
        {
            public int Ordinal { get; }
            public LiveTimelineEffectData Group { get; }
            public string ResourcePath { get; }
            public LiveResourceResolution Resolution { get; }
            public bool Selected { get; }
            public string Admission { get; }
            internal Entry(int ordinal, LiveTimelineEffectData group, string path,
                LiveResourceResolution resolution, bool selected, string admission)
            { Ordinal = ordinal; Group = group; ResourcePath = path; Resolution = resolution; Selected = selected; Admission = admission; }
        }
        public object WorksheetIdentity { get; }
        public IReadOnlyList<Entry> Entries { get; }
        public bool EffectEnabled { get; }
        public TimelinePlayerMode PlayMode { get; }
        LiveNativeEffectPlan(object worksheet, List<Entry> entries, bool enabled, TimelinePlayerMode playMode)
        { WorksheetIdentity = worksheet; Entries = entries.AsReadOnly(); EffectEnabled = enabled; PlayMode = playMode; }

        public static string ResourcePath(string prefabName, string folder, bool withPrefix = true)
        {
            // ResourcePath.GetLiveEffectPath0x339A4B0; Director.LoadEffect.MoveNext
            //0x4D6DE85..DEAE ALWAYS passes withPrefix=true and the group's own Folder.
            if (string.IsNullOrEmpty(prefabName)) throw new InvalidDataException("Native EFFECT group has no prefab name.");
            return "3d/Effect/Live/" + (string.IsNullOrEmpty(folder) ? string.Empty : folder + "/")
                + (withPrefix ? "pfb_" : string.Empty) + prefabName;
        }
        public static LiveNativeEffectPlan Build(object worksheetIdentity, IReadOnlyList<LiveTimelineEffectData> groups,
            LiveResourceIndex index, IReadOnlyCollection<int> liveVariations, TimelinePlayerMode playMode,
            bool effectEnabled)
        {
            if (worksheetIdentity == null || index == null || liveVariations == null)
                throw new ArgumentNullException("Explicit worksheet, resource index and native variation selection are required.");
            var entries = new List<Entry>();
            var variations = new HashSet<int>(liveVariations);
            if (groups != null)
                for (int i = 0; i < groups.Count; i++)
                {
                    var group = groups[i] ?? throw new InvalidDataException("Null native EFFECT group at " + i);
                    var keys = group.keys ?? throw new InvalidDataException("Native EFFECT group has no key list at " + i);
                    bool selected = effectEnabled; string admission = selected ? "Selected" : "DirectorEffectDisabled";
                    if (keys.HasAttribute(LiveTimelineKeyDataListAttr.Disable)) { selected = false; admission = "ListDisabled"; }
                    else if (!keys.EnablePlayModeTimeline(playMode)) { selected = false; admission = "PlayModeDisabled"; }
                    else if (group._applyVariation && !variations.Contains(group._variationId)) { selected = false; admission = "VariationDisabled"; }
                    // Retain unselected/empty groups and missing/ambiguous resources in the plan.
                    // Only selected resources are acquired. No song IDs, first asset or basename.
                    string path = ResourcePath(group.name, group._folder);
                    entries.Add(new Entry(i, group, path, index.Resolve(path), selected, admission));
                }
            return new LiveNativeEffectPlan(worksheetIdentity, entries, effectEnabled, playMode);
        }
        public Entry Require(int ordinal, LiveTimelineEffectData group)
        {
            if ((uint)ordinal >= (uint)Entries.Count || !ReferenceEquals(Entries[ordinal].Group, group))
                throw new InvalidOperationException("EFFECT dispatch belongs to a different worksheet/group occurrence.");
            return Entries[ordinal];
        }
    }

    /// <summary>Full native occurrence enum. The native static table uses Enum.GetNames,
    ///0x5776C65; these are protocol names, not guessed attachment strings.</summary>
    public enum LiveNativeEffectOccurrenceSpot
    {
        Head = 0, Nose = 1, Eye_middle_01_L = 2, Eye_bottom_01_L = 3,
        Eye_middle_01_R = 4, Eye_bottom_01_R = 5, Neck = 6, Chest = 7, Waist = 8,
        Hand_Attach_L = 9, Thumb_03_L = 10, Index_03_L = 11, Middle_03_L = 12,
        Ring_03_L = 13, Pinky_03_L = 14, Hand_Attach_R = 15, Thumb_03_R = 16,
        Index_03_R = 17, Middle_03_R = 18, Ring_03_R = 19, Pinky_03_R = 20,
        Ankle_L = 21, Toe_L = 22, Ankle_R = 23, Toe_R = 24, Position = 25, Max = 26
    }
    public readonly struct LiveNativeEffectAttachment
    {
        public readonly Transform Transform;
        public readonly object SourceIdentity;
        public readonly int ActorIndex, OutfitIndex;
        public readonly string ResourceIdentity;
        public LiveNativeEffectAttachment(Transform transform, object sourceIdentity, int actorIndex,
            int outfitIndex, string resourceIdentity)
        {
            Transform = transform; SourceIdentity = sourceIdentity; ActorIndex = actorIndex;
            OutfitIndex = outfitIndex; ResourceIdentity = resourceIdentity;
        }
    }
    public delegate bool LiveNativeEffectStageLookup(int nameHash, string exactName, out LiveNativeEffectAttachment attachment);
    public delegate bool LiveNativeEffectBlinkLookup(ref Color color, int nameHash, int containerIndex,
        float brightnessPower, bool adjusted);

    /// <summary>Current outfit/prop/occurrence provider; no scene scans or root fallback.</summary>
    public sealed class LiveNativeEffectAttachments
    {
        readonly IReadOnlyList<LiveActiveOutfitOwner> actors;
        readonly PropsManager props;
        readonly Func<Transform> camera;
        readonly LiveNativeEffectStageLookup stage;
        readonly string[] occurrenceNames = Enum.GetNames(typeof(LiveNativeEffectOccurrenceSpot));
        public LiveNativeEffectAttachments(IReadOnlyList<LiveActiveOutfitOwner> actors, PropsManager props,
            Func<Transform> camera, LiveNativeEffectStageLookup stage)
        {
            this.actors = actors ?? throw new ArgumentNullException(nameof(actors));
            this.props = props; this.camera = camera ?? throw new ArgumentNullException(nameof(camera));
            this.stage = stage ?? throw new ArgumentNullException(nameof(stage));
        }
        public bool IsOwnerEnabled(LiveCharaPosition owner)
        {
            // IsEnabledEffectFromOwner0x4DEE630 admits World18,Camera19,Stage22 or
            // a nonnull original actor locator. It does not read character visibility.
            int native = (int)owner;
            if (native == 18 || native == 19 || native == 22) return true;
            int i = LiveCharaSlots.Index(owner);
            return (uint)i < (uint)actors.Count && actors[i] != null && actors[i].CurrentContainer?.LiveLocator != null;
        }
        public bool TryResolve(LiveTimelineKeyEffectData key, out LiveNativeEffectAttachment attachment)
        {
            if (key == null) throw new ArgumentNullException(nameof(key));
            attachment = default;
            int owner = (int)key.owner;
            if (owner == 18) return true; // World has no owner transform. Session parent is explicit.
            if (owner == 19)
            {
                var node = camera(); if (node == null) return false;
                attachment = new LiveNativeEffectAttachment(node, node, -1, -1, "Director.MainCameraTransform"); return true;
            }
            if (owner == 22)
            {
                string name = key.ParentStageObjectName ?? string.Empty;
                return stage(LiveBgColor2Evaluator.NameHash(name), name, out attachment) && attachment.Transform != null;
            }
            int index = LiveCharaSlots.Index(key.owner);
            if ((uint)index >= (uint)actors.Count || actors[index] == null) return false;
            var active = actors[index]; var model = active.CurrentModel;
            if (model == null || model.IsDisposed || model.Container == null) return false;
            Transform target;
            if (key.IsAttachProps)
            {
                if (props == null || !props.TryGetProps(index, active.ActiveModelIndex, key.PropsIndex, out var prop)
                    || prop == null || !prop.IsInitialized) return false;
                target = prop.CachedTransform;
                attachment = new LiveNativeEffectAttachment(target, prop, index, active.ActiveModelIndex,
                    "Props[" + key.PropsIndex + "]");
            }
            else
            {
                if ((uint)key.occurrenceSpot >= (uint)LiveNativeEffectOccurrenceSpot.Max)
                    throw new InvalidDataException("Invalid native EFFECT occurrence spot " + key.occurrenceSpot);
                // Native GetEffectSpotTransform0x4D75040 indexes [currentDress,spot].
                // Native container's post-merge map is populated from the source skeleton,
                // not GetComponentsInChildren's first matching name or an inactive outfit.
                target = model.Container.FindBoneByName(occurrenceNames[key.occurrenceSpot]);
                if (target == null) return false;
                attachment = new LiveNativeEffectAttachment(target, model, index, active.ActiveModelIndex,
                    model.Plan.CostumeId + "/" + occurrenceNames[key.occurrenceSpot]);
            }
            return target != null;
        }
    }
}
