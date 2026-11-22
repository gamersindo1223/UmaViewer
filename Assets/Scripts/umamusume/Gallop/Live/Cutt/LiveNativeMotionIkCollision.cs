using System;
using System.Collections.Generic;
using IK;
using UnityEngine;

namespace Gallop.Live.Cutt
{
    // Gallop.IKCollision0x541AD70/0x541B1B0/0x541B270/0x541B520.
    // IK.IKCollisionData is the existing Assets/Plugins/IK type (Plugins assembly).
    // Keep that serialized identity/GUID; a second same-named Cutt carrier breaks imports.
    // This owns runtime values only. Authored ScriptableObjects and bones are borrowed.
    public sealed class LiveNativeMotionIkCollision : IDisposable
    {
        struct Sphere
        {
            public IKCollisionData.Parameter.CollisionType Type;
            public Transform Bone;
            public Vector3 Offset, WorldPosition;
            public float Radius;
        }
        Sphere[] spheres;
        bool disposed;
        public int Count => spheres.Length;

        public LiveNativeMotionIkCollision(IEnumerable<IKCollisionData> assets,
            Func<string, Transform> findBone, float ownerScale, float bodyScale)
        {
            if (assets == null || findBone == null) throw new ArgumentNullException();
            var values = new List<Sphere>();
            foreach (var asset in assets)
            {
                if (asset == null) continue;
                if (asset.ParameterArray == null) throw new InvalidOperationException("Native ikcol has no ParameterArray.");
                float scale = asset.IsHeightScale ? ownerScale : ownerScale / bodyScale;
                foreach (var source in asset.ParameterArray)
                {
                    if (source == null) throw new InvalidOperationException("Native ikcol contains a null parameter.");
                    if ((source.SceneType & IKCollisionData.Parameter.Scene.Live) == 0) continue;
                    var bone = findBone(source.LinkBoneName);
                    if (bone == null) throw new InvalidOperationException("Native ikcol bone is missing: " + source.LinkBoneName);
                    values.Add(new Sphere { Type = source.Type, Bone = bone,
                        Offset = source.Offset * scale, Radius = scale * source.Param1 });
                }
            }
            spheres = values.ToArray();
        }

        public static LiveNativeMotionIkCollision Create(LiveLoadedModelParts parts, Func<string, Transform> findBone)
        {
            if (parts == null) throw new ArgumentNullException(nameof(parts));
            // October getters0x519B220/0x519B170 use literal32533, slot0x77711A0.
            // Create0x541AFE0 combines HEAD first, BODY second; projection order matters.
            var head = ReadAsset(parts, LiveModelResourceRole.Head);
            var body = ReadAsset(parts, LiveModelResourceRole.Body);
            var result = new LiveNativeMotionIkCollision(new[] { head, body }, findBone,
                parts.NativeBodyScale * parts.Container.NativeModelScale, parts.NativeBodyScale);
            //0x541B0F6..125: no assets returns an uninitialized controller; an authored
            // array with zero admitted rows returns null. Do not conflate these cases.
            if ((head != null || body != null) && result.Count == 0) { result.Dispose(); return null; }
            return result;
        }

        static IKCollisionData ReadAsset(LiveLoadedModelParts parts, LiveModelResourceRole role)
        {
            if (!parts.AssetHolders.TryGetValue(role, out var holder) || holder == null || holder._assetTable?.list == null) return null;
            foreach (var pair in holder._assetTable.list)
            {
                if (pair == null || !string.Equals(pair.Key, "ikcol", StringComparison.Ordinal)) continue;
                if (pair.Value == null) return null;
                if (pair.Value is IKCollisionData data) return data;
                throw new InvalidOperationException("Native " + role + " ikcol did not import as IK.IKCollisionData: " + pair.Value.GetType().FullName);
            }
            return null;
        }

        public void UpdatePosture()
        {
            RequireAlive();
            for (int i = 0; i < spheres.Length; i++)
            {
                if (spheres[i].Bone == null) throw new InvalidOperationException("Native ikcol bone was released before IK teardown.");
                //0x541B2E0..386 deliberately uses rotation, NOT lossyScale/TransformPoint.
                spheres[i].WorldPosition = spheres[i].Bone.position + spheres[i].Bone.rotation * spheres[i].Offset;
            }
        }

        public Vector3 Project(Vector3 target)
        {
            RequireAlive();
            foreach (var sphere in spheres)
            {
                if (sphere.Type != IKCollisionData.Parameter.CollisionType.Sphere) continue;
                Vector3 delta = target - sphere.WorldPosition;
                if (sphere.Radius * sphere.Radius > delta.sqrMagnitude)
                    // Unity Vector3.normalized0x6DA6B0: exact centre stays at the centre;
                    // no invented fallback direction, skin width, epsilon, or iteration.
                    target = sphere.WorldPosition + delta.normalized * sphere.Radius;
            }
            return target;
        }
        void RequireAlive() { if (disposed) throw new ObjectDisposedException(nameof(LiveNativeMotionIkCollision)); }
        public void Dispose() { if (disposed) return; disposed = true; spheres = Array.Empty<Sphere>(); }
    }
}
