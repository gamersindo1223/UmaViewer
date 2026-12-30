using System.Collections.Generic;
using System.IO;
using System.Linq;
using UniGLTF;
using UniVRM10;
using UnityEngine;

namespace ViewerVrm
{
    // Preview only. Independently bake every spring-weighted vertex, including the
    // hip-dominant ones. This measures capsule penetration, not all triangle contacts.
    internal sealed class SkirtCheck
    {
        readonly List<(SkinnedMeshRenderer skin, int[] vertices)> _cloth = new();
        readonly VRM10SpringBoneCollider[] _legs;
        readonly Mesh _mesh = new() { name = "VRM skirt check" };
        readonly List<Vector3> _vertices = new();
        int _frames, _inside, _transport;
        float _depth, _time;

        internal SkirtCheck(Vrm10Instance instance, Transform left, Transform right)
        {
            var gltf = instance.GetComponent<RuntimeGltfInstance>();
            gltf.AddResource(_mesh);
            var springs = instance.SpringBone.Springs.Where(s => s.Joints.Count > 1 && s.Joints[0].transform.parent == left.parent &&
                s.ColliderGroups.Any(g => g.Colliders.Any(c => c.transform == left || c.transform == right))).ToArray();
            _legs = springs.SelectMany(s => s.ColliderGroups).SelectMany(g => g.Colliders).Distinct()
                .Where(c => (c.transform == left || c.transform == right) && c.ColliderType == VRM10SpringBoneColliderTypes.Capsule).ToArray();
            var joints = springs.SelectMany(s => s.Joints).Select(j => j.transform).ToHashSet();
            foreach (var skin in gltf.SkinnedMeshRenderers)
            {
                var panel = skin.bones.Select(joints.Contains).ToArray();
                if (!panel.Contains(true)) continue;
                var indices = new List<int>();
                var counts = skin.sharedMesh.GetBonesPerVertex();
                var weights = skin.sharedMesh.GetAllBoneWeights();
                for (int i = 0, k = 0; i < counts.Length; i++)
                {
                    bool affected = false;
                    for (int j = 0; j < counts[i]; j++) affected |= panel[weights[k++].boneIndex];
                    if (affected) indices.Add(i);
                }
                if (indices.Count > 0) _cloth.Add((skin, indices.ToArray()));
            }
            Debug.Log($"[VRM] skirt check chains={springs.Length} capsules={_legs.Length} meshes={_cloth.Count} vertices={_cloth.Sum(c => c.vertices.Length)}");
            if (_cloth.Count == 0 || _legs.Length != 2 || _legs[0].transform == _legs[1].transform)
                throw new InvalidDataException("Skirt check needs weighted panels and two thigh capsules");
        }

        internal void Sample(float time, bool transport)
        {
            float depth = 0;
            foreach (var (skin, vertices) in _cloth)
            {
                if (!skin.enabled) throw new InvalidDataException("Skirt renderer disabled");
                skin.BakeMesh(_mesh);
                _mesh.GetVertices(_vertices);
                // BakeMesh already includes the holder scale. Applying it again shifts the surface.
                var world = Matrix4x4.TRS(skin.transform.position, skin.transform.rotation, Vector3.one);
                foreach (var leg in _legs)
                {
                    var local = leg.transform.worldToLocalMatrix * world;
                    var start = leg.Offset;
                    var line = leg.Tail - start;
                    float length = line.sqrMagnitude;
                    float radius = leg.Radius;
                    foreach (int i in vertices)
                    {
                        var p = local.MultiplyPoint3x4(_vertices[i]) - start;
                        p -= line * Mathf.Clamp01(Vector3.Dot(p, line) / length);
                        if (!float.IsFinite(p.sqrMagnitude)) throw new InvalidDataException("Non-finite skirt pose");
                        if (p.sqrMagnitude < radius * radius) depth = Mathf.Max(depth, radius - p.magnitude);
                    }
                }
            }
            if (transport) _transport++;
            else _frames++;
            if (depth > 0) _inside++;
            if (depth > _depth) { _depth = depth; _time = time; }
        }

        internal (int frames, int intersected, float penetrationMm, float worstTime) Stats => (_frames, _inside, _depth * 1000f, _time);

        internal bool Finish(int expected, int expectedTransport = 6)
        {
            bool passed = _inside == 0 && _frames == expected && _frames > 0 && (expectedTransport < 0 || _transport == expectedTransport);
            Debug.Log($"[VRM] skirt passed={passed} frames={_frames} seekPause={_transport} intersected={_inside} penetration_mm={_depth*1000:F3}@{_time:F3}");
            return passed;
        }
    }
}
