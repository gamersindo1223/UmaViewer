using System;
using System.Collections.Generic;
using Gallop.Live.Cutt;
using UnityEngine;

namespace Gallop.Live
{
    /// <summary>Actor-owned Spotlight3d rigs, keyed by actor and unfiltered timeline ordinal.</summary>
    public sealed class LiveStageRuntimeSpotlights : IDisposable
    {
        public readonly struct PrefabSource
        {
            public readonly GameObject Prefab;
            public readonly LiveResourceLocation Source;
            public PrefabSource(GameObject prefab, LiveResourceLocation source) { Prefab = prefab; Source = source; }
        }
        sealed class Entry
        {
            public int Actor, Ordinal, Asset;
            public GameObject Root;
            public Spotlight Instance;
            public IDisposable Source;
        }
        readonly List<Entry> entries = new List<Entry>();
        readonly Func<int, PrefabSource?> resolve;
        readonly Func<int, Transform> actor;
        readonly Func<int, int, Transform> camera;
        readonly Func<GameObject, LiveResourceLocation, IDisposable> bind;
        readonly Action<GameObject> removing;
        readonly Action<Material> translate;
        readonly int layer;
        readonly int actorCount;
        readonly HashSet<LiveTimelineWorkSheet> prepared = new HashSet<LiveTimelineWorkSheet>();
        bool disposed;
        public int Count => entries.Count;
        public LiveStageRuntimeSpotlights(int actorCount, int layer, Func<int, PrefabSource?> resolve,
            Func<int, Transform> actor, Func<int, int, Transform> camera,
            Func<GameObject, LiveResourceLocation, IDisposable> bind, Action<GameObject> removing, Action<Material> translate)
        {
            this.actorCount = actorCount; this.layer = layer;
            this.resolve = resolve ?? throw new ArgumentNullException(nameof(resolve));
            this.actor = actor ?? throw new ArgumentNullException(nameof(actor)); this.camera = camera ?? throw new ArgumentNullException(nameof(camera));
            this.bind = bind ?? throw new ArgumentNullException(nameof(bind)); this.removing = removing;
            this.translate = translate ?? throw new ArgumentNullException(nameof(translate));
        }
        public void Initialize(IReadOnlyList<LiveTimelineWorkSheet> sheets, TimelinePlayerMode mode)
        {
            if (sheets == null) return;
            // Director.CreateSpotlight3dController0x4D21DA0 creates per actor/group ordinal
            // from admitted original sheets. Invalid actor ids/assets do not shift later groups.
            foreach (var sheet in sheets) Prepare(sheet, mode);
        }
        public void Prepare(LiveTimelineWorkSheet sheet, TimelinePlayerMode mode)
        {
            if (disposed || sheet == null || !prepared.Add(sheet) || sheet.spotlight3dList == null) return;
            for (int i = 0; i < sheet.spotlight3dList.Count; i++)
            {
                var group = sheet.spotlight3dList[i];
                if (group == null || !LiveTextureRendererEvaluator.IsEnabled(group.keys, mode)
                    || group._characterIndex < 0 || group._characterIndex >= actorCount) continue;
                Add(group._characterIndex, i, group._assetId);
            }
        }
        void Add(int actorIndex, int ordinal, int asset)
        {
            var parent = actor(actorIndex); if (parent == null) return;
            var prefab = resolve(asset); if (!prefab.HasValue || prefab.Value.Prefab == null) return; // Native GetSpotlight3dObject returns null.
            var root = UnityEngine.Object.Instantiate(prefab.Value.Prefab, parent, false);
            var entry = new Entry { Actor = actorIndex, Ordinal = ordinal, Asset = asset, Root = root }; entries.Add(entry);
            try
            {
                foreach (var child in root.GetComponentsInChildren<Transform>(true)) child.gameObject.layer = layer;
                entry.Source = bind(root, prefab.Value.Source);
                entry.Instance = new Spotlight(root, camera(0, 0), translate);
            }
            catch { Remove(entry); throw; }
        }
        void Remove(Entry entry)
        {
            entries.Remove(entry);
            try { entry.Instance?.Dispose(); if (entry.Root != null) removing?.Invoke(entry.Root); }
            finally { entry.Source?.Dispose(); if (entry.Root != null) UnityEngine.Rendering.CoreUtils.Destroy(entry.Root); }
        }
        public void Evaluate(LiveTimelineWorkSheet sheet, int frame, TimelinePlayerMode mode)
        {
            if (disposed || sheet == null || !sheet.enableAtRuntime || sheet.spotlight3dList == null) return;
            Prepare(sheet, mode);
            for (int i = 0; i < sheet.spotlight3dList.Count; i++)
            {
                var group = sheet.spotlight3dList[i];
                if (!TryEvaluate(group, i, frame, mode, camera, out var info)) continue;
                // Director0x4D2C790 + CharacterObject.GetSpotlight3dController: FIRST
                // matching ordinal on the requested actor, not all hierarchy/name matches.
                var entry = entries.Find(value => value.Actor == group._characterIndex && value.Ordinal == i);
                entry?.Instance?.Apply(info);
            }
        }
        public void Publish() { if (!disposed) foreach (var entry in entries) entry.Instance?.Publish(); }
        public void Dispose()
        {
            if (disposed) return; disposed = true;
            foreach (var entry in entries.ToArray()) Remove(entry); prepared.Clear();
        }
        public static bool TryEvaluate(LiveTimelineSpotlight3dData group, int ordinal, int frame, TimelinePlayerMode mode,
            Func<int, int, Transform> camera, out Spotlight3dUpdateInfo info)
        {
            info = default;
            if (group == null || group._characterIndex < 0 || !LiveTextureRendererEvaluator.IsEnabled(group.keys, mode)) return false;
            var found = group.keys.FindKeyCached(frame, true);
            if (!(found.key is LiveTimelineKeySpotlight3dData a)) return false;
            var b = group.keys.At(found.index + 1) as LiveTimelineKeySpotlight3dData;
            info = new Spotlight3dUpdateInfo { timelineIndex = ordinal, characterFlag = (LiveCharaPositionFlag)(1 << group._characterIndex),
                isActive = a.isActive, IsEnabledBillboard = a.IsEnabledBillboard, color = a.color,
                colorPower = a.colorPower, localHeight = a.localHeight, position = a.position, rotation = a.rotation, scale = a.scale };
            Vector3 position = a.characterPosition;
            if (b != null && b.interpolateType != LiveCameraInterpolateType.None)
            {
                float t = LiveTimelineControl.CalculateInterpolationValue(a, b, frame);
                info.color = Color.LerpUnclamped(a.color, b.color, t); info.colorPower = Mathf.LerpUnclamped(a.colorPower, b.colorPower, t);
                info.localHeight = Mathf.LerpUnclamped(a.localHeight, b.localHeight, t);
                info.position = Vector3.LerpUnclamped(a.position, b.position, t);
                info.rotation = Vector3.LerpUnclamped(a.rotation, b.rotation, t); info.scale = Vector3.LerpUnclamped(a.scale, b.scale, t);
                position = Vector3.LerpUnclamped(a.characterPosition, b.characterPosition, t);
            }
            // October0x4DDFF5B: characterPosition is key-authored/baked, not current actor
            // root position. It is added to the sampled offset only once.
            info.position += position;
            info.TargetCameraTransform = camera?.Invoke(a.targetCameraType, a.targetCameraIndex);
            return true;
        }

        public sealed class Spotlight : IDisposable
        {
            readonly Transform root;
            readonly Renderer renderer;
            readonly bool originalEnabled;
            readonly Vector3 originalPosition, originalScale;
            readonly Quaternion originalRotation;
            readonly BillboardController billboard;
            readonly bool billboardEnabled;
            readonly Transform billboardCamera;
            readonly List<RendererMaterialLease> materials = new List<RendererMaterialLease>();
            Vector3 position, scale = Vector3.one;
            Quaternion rotation = Quaternion.identity;
            Transform target;
            float height, power;
            bool facing = true, disposed;
            public Spotlight(GameObject instance, Transform camera, Action<Material> translate)
            {
                root = instance != null ? instance.transform : throw new ArgumentNullException(nameof(instance));
                // Native GetComponentInChildren<Renderer>() returns first active receiver.
                renderer = instance.GetComponentInChildren<Renderer>();
                if (renderer == null) throw new InvalidOperationException("Native spotlight prefab has no active renderer.");
                billboard = instance.GetComponentInChildren<BillboardController>();
                originalEnabled = renderer.enabled; originalPosition = root.localPosition; originalRotation = root.localRotation; originalScale = root.localScale;
                if (billboard != null) { billboardEnabled = billboard.enabled; billboardCamera = billboard.TargetCameraTransform; billboard.enabled = false; }
                target = camera; renderer.enabled = false;
                try
                {
                    for (int slot = 0; slot < renderer.sharedMaterials.Length; slot++)
                    {
                        if (renderer.sharedMaterials[slot] == null) continue;
                        var lease = RendererMaterialLease.Acquire(renderer, slot); materials.Add(lease);
                        if (lease.IsFirstLease) translate(lease.Material);
                        if (lease.Material.HasProperty("_MulColor0")) lease.Material.SetColor("_MulColor0", Color.white);
                        if (lease.Material.HasProperty("_ColorPower")) lease.Material.SetFloat("_ColorPower", 0);
                    }
                }
                catch { Dispose(); throw; }
            }
            public void Apply(Spotlight3dUpdateInfo info)
            {
                if (disposed) return;
                power = info.isActive && info.colorPower > 0 ? info.colorPower : 0;
                position = info.position; height = info.localHeight; rotation = Quaternion.Euler(info.rotation); scale = info.scale;
                facing = info.IsEnabledBillboard; target = info.TargetCameraTransform;
                foreach (var lease in materials)
                {
                    if (!lease.IsAlive) continue;
                    if (lease.Material.HasProperty("_MulColor0")) lease.Material.SetColor("_MulColor0", info.color);
                    if (lease.Material.HasProperty("_ColorPower")) lease.Material.SetFloat("_ColorPower", power);
                }
            }
            public void Publish()
            {
                if (disposed || root == null || renderer == null) return;
                renderer.enabled = power > 0;
                if (power <= 0) return;
                root.position = position + rotation * new Vector3(0, height, 0);
                if (billboard != null)
                {
                    root.localRotation = Quaternion.identity;
                    // Call the same native billboard math explicitly, after position but
                    // before authored rotation, without an autonomous LateUpdate overwriting it.
                    billboard.TargetCameraTransform = target;
                    billboard.enabled = facing;
                    billboard.AlterLateUpdate(target);
                    billboard.enabled = false;
                }
                root.localRotation = root.localRotation * rotation;
                root.localScale = scale;
            }
            public void Dispose()
            {
                if (disposed) return; disposed = true;
                if (renderer != null) renderer.enabled = originalEnabled;
                if (root != null) { root.localPosition = originalPosition; root.localRotation = originalRotation; root.localScale = originalScale; }
                if (billboard != null) { billboard.TargetCameraTransform = billboardCamera; billboard.enabled = billboardEnabled; }
                foreach (var lease in materials) lease.Dispose(); materials.Clear();
            }
        }
    }
}
