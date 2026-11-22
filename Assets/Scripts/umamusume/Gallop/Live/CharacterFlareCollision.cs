using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using Object = UnityEngine.Object;

namespace Gallop.Live
{
    public sealed class CharacterFlareCollisionLease : IDisposable
    {
        private readonly List<Collider> _colliders = new List<Collider>();
        private bool _disposed;
        public bool Applied { get; internal set; }
        public IReadOnlyList<Collider> Colliders => _colliders.AsReadOnly();
        internal void Add(Collider collider) => _colliders.Add(collider);
        public void Dispose()
        {
            if (_disposed) return;
            _disposed = true;
            // Disable before delayed Destroy so same-frame flare/wash raycasts cannot hit a
            // retiring outfit. Never remove or change colliders owned by the imported hierarchy.
            for (int i = _colliders.Count - 1; i >= 0; i--)
                if (_colliders[i] != null) { _colliders[i].enabled = false; CoreUtils.Destroy(_colliders[i]); }
            _colliders.Clear();
        }
    }

    public static class CharacterFlareCollision
    {
        // Director0x4D219A4..0x4D21A05 calls AddCollisionToObject once per resolved prop.
        // The caller keeps this lease per prop/actor outfit, then disposes before removing its
        // hierarchy. The exact resource is optional natively; a non-null wrong type is NOT absence.
        public static CharacterFlareCollisionLease Bind(GameObject root, Object exactParameterAsset,
            string resourcePath = null)
        {
            if (root == null) throw new ArgumentNullException(nameof(root));
            if (exactParameterAsset != null && !(exactParameterAsset is CharacterFlareCollisionParameter))
                throw new InvalidOperationException("Native flare collision parameter has the wrong imported type: " + resourcePath);
            var parameter = exactParameterAsset as CharacterFlareCollisionParameter;
            var lease = new CharacterFlareCollisionLease();
            if (parameter == null || parameter._boneCollisionParameters == null) return lease;
            try
            {
                foreach (var bone in parameter._boneCollisionParameters)
                {
                    if (bone == null) throw new InvalidOperationException("Null native flare collision bone entry: " + resourcePath);
                    if (bone._collisions == null) continue;
                    var target = FindNativeChild(bone._targetBoneName, root.transform);
                    if (target == null) continue; //0x4D7317A: absent bone is an authored optional target.
                    foreach (var collision in bone._collisions)
                    {
                        if (collision == null) throw new InvalidOperationException("Null native flare collision entry: " + resourcePath);
                        Add(target.gameObject, collision, lease);
                    }
                }
                lease.Applied = true; // native returns true even for an empty/missing-bone table.
                return lease;
            }
            catch { lease.Dispose(); throw; }
        }

        // TransformUtil.FindChild0x4B3B480 first calls Transform.Find(name), including authored
        // slash paths, then recurses through children in sibling order. Do not flatten preorder:
        // a direct child wins over an earlier sibling's grandchild. The root itself is excluded.
        public static Transform FindNativeChild(string name, Transform root)
        {
            if (root == null || string.IsNullOrEmpty(name)) return null;
            var direct = root.Find(name);
            if (direct != null) return direct;
            for (int i = 0; i < root.childCount; i++)
            {
                var found = FindNativeChild(name, root.GetChild(i));
                if (found != null) return found;
            }
            return null;
        }

        private static void Add(GameObject target,
            CharacterFlareCollisionParameter.BoneCollisionParameter.CollisionParameter parameter,
            CharacterFlareCollisionLease lease)
        {
            //0x4D73240/0x4D85CA0 add only the authored collider and set its shape. No layer,
            // trigger, material, rigidbody, radius clamp or guessed proxy is part of this consumer.
            switch (parameter._type)
            {
                case CharacterFlareCollisionParameter.BoneCollisionParameter.CollisionParameter.Type.Sphere:
                    var sphere = target.AddComponent<SphereCollider>(); lease.Add(sphere);
                    sphere.center = parameter._center; sphere.radius = parameter._radius;
                    break;
                case CharacterFlareCollisionParameter.BoneCollisionParameter.CollisionParameter.Type.Box:
                    var box = target.AddComponent<BoxCollider>(); lease.Add(box);
                    box.center = parameter._center; box.size = parameter._size;
                    break;
                case CharacterFlareCollisionParameter.BoneCollisionParameter.CollisionParameter.Type.Capsule:
                    var capsule = target.AddComponent<CapsuleCollider>(); lease.Add(capsule);
                    capsule.center = parameter._center; capsule.radius = parameter._radius;
                    capsule.height = parameter._height; capsule.direction = (int)parameter._direction;
                    break;
                default: throw new InvalidOperationException("Unknown native flare collision type: " + parameter._type);
            }
        }
    }
}
