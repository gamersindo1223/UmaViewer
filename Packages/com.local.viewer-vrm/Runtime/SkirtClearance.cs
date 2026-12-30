using System;
using System.Collections.Generic;
using System.Linq;
using UniGLTF;
using UniVRM10;
using UnityEngine;

namespace ViewerVrm
{
    // UniVRM collides spring tips, not the fabric between them. Work in hip space so
    // the viewer's stage placement and uniform height correction cancel out.
    internal sealed class SkirtClearance
    {
        sealed class Limb
        {
            readonly Transform _hips;
            readonly Transform _bone;
            readonly Vector3 _localStart, _localEnd;
            readonly bool _capBottom;
            internal readonly Vector3 Start;
            internal readonly Vector3 Axis;
            internal readonly float RestLength;
            Vector3 _origin, _direction;
            float _length;
            Matrix4x4 _swing;
            internal Vector3 Travel => _direction - Axis;

            internal Limb(Transform hips, Transform bone, Vector3 localStart, Vector3 localEnd, bool capBottom)
            {
                _hips = hips;
                _bone = bone;
                _localStart = localStart;
                _localEnd = localEnd;
                _capBottom = capBottom;
                ReadPose();
                Start = _origin;
                Axis = _direction;
                RestLength = _length;
            }

            void ReadPose()
            {
                var toHip = _hips.worldToLocalMatrix * _bone.localToWorldMatrix;
                _origin = toHip.MultiplyPoint3x4(_localStart);
                var tail = toHip.MultiplyPoint3x4(_localEnd);
                var span = tail - _origin;
                _length = span.magnitude;
                _direction = _length > 1e-6f ? span / _length : (Axis.sqrMagnitude > .5f ? Axis : Vector3.down);
            }

            internal void Update()
            {
                ReadPose();
                _swing = Matrix4x4.Rotate(Quaternion.FromToRotation(Axis, _direction));
            }

            internal Vector3 Outside(Vector3 rest) => Vector3.ProjectOnPlane(rest - Start, Axis).normalized;
            internal Vector3 Swung(Vector3 outside) => _swing.MultiplyVector(outside);

            internal bool EvalPlane(Vector3 point, Vector3 outside, float radius, out Vector3 normal, out float penetration)
            {
                // A nearest-point push can send a pleat through to the *other* side after
                // a kick. Keep its rest side, rotated with limb swing, never limb twist.
                normal = _swing.MultiplyVector(outside);
                if (normal.sqrMagnitude < .5f) { penetration = 0f; return false; }
                var p = point - _origin;
                penetration = radius - Vector3.Dot(p, normal);
                if (penetration <= 0f) return false;
                // Round off capsule end-caps so the waist stays anchored and knees blend into shins.
                float s = Vector3.Dot(p, _direction);
                float h = 0f;
                if (s < 0f) h = s;
                else if (_capBottom && s > _length) h = s - _length;
                penetration -= h * h / (2f * radius);
                if (penetration <= 0f) return false;
                normal += (h / radius) * _direction;
                return true;
            }

            internal Vector3 ClosestOnSegment(Vector3 point)
            {
                float t = Mathf.Clamp(Vector3.Dot(point - _origin, _direction), 0f, _length);
                return _origin + _direction * t;
            }
        }

        struct PanelVertex
        {
            internal int Index;
            internal BoneWeight Weights;
            internal Vector3 Rest, Left, Right, ShinLeft, ShinRight;
            internal float UpperDrop, LowerDrop, Blend;
            internal float ThighRadius, ShinRadius;
            internal bool CheckShin;
        }

        sealed class Cloth
        {
            internal SkinnedMeshRenderer Skin;
            internal Transform[] Bones;
            internal Matrix4x4[] Binds;
            internal Matrix4x4[] Pose;
            internal Vector3[] Source, Output;
            internal PanelVertex[] Panel;
            internal (int index, int first)[] Seams;
            internal int[] UsedBones;
        }

        readonly Transform _hips;
        readonly Limb _left, _right;
        readonly Limb _leftShin, _rightShin;
        readonly List<Cloth> _cloth = new();
        readonly float _slack;
        internal int ClothCount => _cloth.Count;
        internal int PanelVertexCount => _cloth.Sum(c => c.Panel.Length);
        internal bool HasShins => _leftShin != null && _rightShin != null;

        internal SkirtClearance(Vrm10Instance instance, Transform hips, Transform left, Transform right,
            Transform leftLower = null, Transform rightLower = null, Transform leftFoot = null, Transform rightFoot = null)
        {
            _hips = hips;
            if (!instance || !hips || !left || !right) return;
            if (!left.IsChildOf(hips) || !right.IsChildOf(hips)) return;

            var springs = instance.SpringBone.Springs.Where(s => s.Joints.Count > 1 && s.Joints[0] &&
                s.Joints[0].transform.IsChildOf(hips) &&
                s.ColliderGroups.Any(g => g && g.Colliders.Any(c => c && (c.transform == left || c.transform == right)))).ToArray();
            if (springs.Length < 3) return; // A pendant or tail is not a ring of fabric.

            var legCapsules = springs.SelectMany(s => s.ColliderGroups).Where(g => g).SelectMany(g => g.Colliders)
                .Where(c => c && c.ColliderType == VRM10SpringBoneColliderTypes.Capsule &&
                    (c.transform == left || c.transform == right) &&
                    c.Radius > 0f && (c.Tail - c.Offset).sqrMagnitude > 1e-8f)
                .Distinct().ToArray();

            var leftCap = legCapsules.Where(c => c.transform == left)
                .OrderByDescending(c => (c.Tail - c.Offset).sqrMagnitude).FirstOrDefault();
            var rightCap = legCapsules.Where(c => c.transform == right)
                .OrderByDescending(c => (c.Tail - c.Offset).sqrMagnitude).FirstOrDefault();

            Vector3 lLocalStart, lLocalEnd, rLocalStart, rLocalEnd;
            float authoredRadius;
            if (leftCap && rightCap)
            {
                lLocalStart = leftCap.Offset; lLocalEnd = leftCap.Tail;
                rLocalStart = rightCap.Offset; rLocalEnd = rightCap.Tail;
                authoredRadius = Mathf.Min(leftCap.Radius, rightCap.Radius);
            }
            else if (leftLower && rightLower)
            {
                // Fallback synthetic thigh capsules when a VRM omits authored capsule colliders.
                var lSpan = left.InverseTransformPoint(leftLower.position);
                var rSpan = right.InverseTransformPoint(rightLower.position);
                if (lSpan.sqrMagnitude < 1e-4f || rSpan.sqrMagnitude < 1e-4f) return;
                lLocalStart = lSpan * 0.08f; lLocalEnd = lSpan * 0.70f;
                rLocalStart = rSpan * 0.08f; rLocalEnd = rSpan * 0.70f;
                authoredRadius = Mathf.Min(lSpan.magnitude, rSpan.magnitude) * 0.15f;
            }
            else return;

            var joints = springs.SelectMany(s => s.Joints).Where(j => j).Select(j => j.transform).ToHashSet();
            var gltf = instance.GetComponent<RuntimeGltfInstance>();
            if (!gltf) return;

            // Measure actual thigh (and shin) surface radii on non-skirt meshes so undersized
            // authored proxy capsules never allow leg geometry to poke through cloth.
            float measuredThigh = MeasureLimbRadius(gltf, hips, left, lLocalStart, lLocalEnd, right, rLocalStart, rLocalEnd, joints, 0.11f);
            float jointPad = springs.Max(s => s.Joints[0].m_jointRadius);
            float padding = jointPad + authoredRadius * .15f;
            float thighBase = Mathf.Max(authoredRadius + padding,
                measuredThigh > 0.02f ? Mathf.Min(measuredThigh + 0.008f, authoredRadius + 0.025f) : 0f);
            _slack = authoredRadius * .4f;

            // Provisional thigh limbs to inspect skirt reach relative to the knees.
            var probeLeft = new Limb(hips, left, lLocalStart, lLocalEnd, false);
            var probeRight = new Limb(hips, right, rLocalStart, rLocalEnd, false);

            var lPosHip = hips.InverseTransformPoint(left.position);
            var rPosHip = hips.InverseTransformPoint(right.position);
            var center = (lPosHip + rPosHip) * .5f;
            var across = lPosHip - rPosHip;
            var down = (probeLeft.Axis + probeRight.Axis).normalized;

            bool canShins = leftLower && rightLower && leftFoot && rightFoot
                && leftLower.IsChildOf(left) && rightLower.IsChildOf(right);
            float kneeDrop = float.PositiveInfinity;
            if (canShins)
            {
                var lKneeHip = hips.InverseTransformPoint(leftLower.position);
                var rKneeHip = hips.InverseTransformPoint(rightLower.position);
                kneeDrop = Vector3.Dot((lKneeHip + rKneeHip) * .5f - center, down);
            }

            // First pass: check whether any skirt cloth reaches near or below the knees.
            float maxSkirtDrop = 0f;
            var candidates = new List<(SkinnedMeshRenderer skin, bool[] panel, bool[] fabric, bool[] isInner)>();
            foreach (var skin in gltf.SkinnedMeshRenderers)
            {
                if (!skin) continue;
                var bones = skin.bones;
                var panel = bones.Select(joints.Contains).ToArray();
                var mesh = skin.sharedMesh;
                if (!panel.Contains(true) || !mesh || !mesh.isReadable) continue;
                var weights = mesh.boneWeights;
                var bind = mesh.bindposes;
                if (bind.Length != bones.Length || bones.Any(b => !b)) continue;
                bool HasPanel(BoneWeight w) => w.weight0 > 0 && panel[w.boneIndex0] || w.weight1 > 0 && panel[w.boneIndex1] ||
                    w.weight2 > 0 && panel[w.boneIndex2] || w.weight3 > 0 && panel[w.boneIndex3];
                if (!weights.Any(HasPanel)) continue;

                var hipIndex = Array.IndexOf(bones, hips);
                var rest = hipIndex >= 0 ? bind[hipIndex] : hips.worldToLocalMatrix * skin.transform.localToWorldMatrix;
                var source = mesh.vertices;
                var normals = mesh.normals;
                bool hasNormals = normals != null && normals.Length == source.Length;

                var fabric = new bool[weights.Length];
                var submeshVerts = new List<(HashSet<int> verts, bool isInner)>();
                bool hasInnerSubmesh = false;

                for (int m = 0; m < mesh.subMeshCount; m++)
                {
                    var indices = mesh.GetIndices(m);
                    if (!indices.Any(i => HasPanel(weights[i]))) continue;
                    var subVerts = new HashSet<int>(indices);
                    int nInward = 0, nTotal = 0;
                    foreach (int idx in subVerts)
                    {
                        fabric[idx] = true;
                        var w = weights[idx];
                        if (!(HasPanel(w) || w.weight0 >= .9999f && bones[w.boneIndex0] == hips)) continue;
                        var p = rest.MultiplyPoint3x4(source[idx]);
                        float drop = Vector3.Dot(p - center, down);
                        if (drop > maxSkirtDrop) maxSkirtDrop = drop;
                        if (hasNormals)
                        {
                            var rn = rest.MultiplyVector(normals[idx]).normalized;
                            var radOut = Vector3.ProjectOnPlane(p - center, down).normalized;
                            if (radOut.sqrMagnitude > .25f)
                            {
                                if (Vector3.Dot(rn, radOut) < -0.15f) nInward++;
                                nTotal++;
                            }
                        }
                    }
                    bool submeshIsInner = nTotal > 0 && nInward * 2 > nTotal;
                    if (submeshIsInner) hasInnerSubmesh = true;
                    submeshVerts.Add((subVerts, submeshIsInner));
                }

                var seenOuter = new bool[weights.Length];
                var seenInner = new bool[weights.Length];
                foreach (var (subVerts, submeshIsInner) in submeshVerts)
                {
                    foreach (int idx in subVerts)
                    {
                        bool vertInner = submeshIsInner;
                        if (!hasInnerSubmesh && !vertInner && hasNormals)
                        {
                            var p = rest.MultiplyPoint3x4(source[idx]);
                            var rn = rest.MultiplyVector(normals[idx]).normalized;
                            var radOut = Vector3.ProjectOnPlane(p - center, down).normalized;
                            if (radOut.sqrMagnitude > .25f && Vector3.Dot(rn, radOut) < -0.25f) vertInner = true;
                        }
                        if (vertInner) seenInner[idx] = true;
                        else seenOuter[idx] = true;
                    }
                }

                var isInner = new bool[weights.Length];
                for (int i = 0; i < weights.Length; i++) isInner[i] = seenInner[i] && !seenOuter[i];
                candidates.Add((skin, panel, fabric, isInner));
            }
            if (candidates.Count == 0) return;

            bool useShins = canShins && maxSkirtDrop > kneeDrop - 0.06f;
            if (useShins)
            {
                // Extend thigh segments smoothly down to the knee joint when shins are active.
                var lKneeLocal = left.InverseTransformPoint(leftLower.position);
                var rKneeLocal = right.InverseTransformPoint(rightLower.position);
                if ((lKneeLocal - lLocalStart).sqrMagnitude > (lLocalEnd - lLocalStart).sqrMagnitude) lLocalEnd = lKneeLocal;
                if ((rKneeLocal - rLocalStart).sqrMagnitude > (rLocalEnd - rLocalStart).sqrMagnitude) rLocalEnd = rKneeLocal;
            }

            _left = new Limb(hips, left, lLocalStart, lLocalEnd, useShins);
            _right = new Limb(hips, right, rLocalStart, rLocalEnd, useShins);

            float shinBase = 0f;
            if (useShins)
            {
                var lFootLocal = leftLower.InverseTransformPoint(leftFoot.position);
                var rFootLocal = rightLower.InverseTransformPoint(rightFoot.position);
                if (lFootLocal.sqrMagnitude > 1e-4f && rFootLocal.sqrMagnitude > 1e-4f)
                {
                    _leftShin = new Limb(hips, leftLower, Vector3.zero, lFootLocal, false);
                    _rightShin = new Limb(hips, rightLower, Vector3.zero, rFootLocal, false);
                    float measuredShin = MeasureLimbRadius(gltf, hips,
                        leftLower, lFootLocal * 0.15f, lFootLocal,
                        rightLower, rFootLocal * 0.15f, rFootLocal, joints, 0.085f);
                    float defaultShin = authoredRadius * 0.72f + padding * 0.85f;
                    shinBase = Mathf.Min(thighBase * 0.90f, Mathf.Max(defaultShin,
                        measuredShin > 0.015f ? measuredShin + 0.008f : 0f));
                }
            }

            float innerDrop = Mathf.Min(0.002f, padding * 0.25f);
            float acrossMag = across.magnitude;
            var acrossDir = acrossMag > 1e-6f ? across / acrossMag : Vector3.right;
            var forwardAxis = Vector3.Cross(acrossDir, down).normalized;

            foreach (var (skin, panel, fabric, isInner) in candidates)
            {
                var bones = skin.bones;
                var mesh = skin.sharedMesh;
                var weights = mesh.boneWeights;
                var bind = mesh.bindposes;
                var source = mesh.vertices;
                bool HasPanel(BoneWeight w) => w.weight0 > 0 && panel[w.boneIndex0] || w.weight1 > 0 && panel[w.boneIndex1] ||
                    w.weight2 > 0 && panel[w.boneIndex2] || w.weight3 > 0 && panel[w.boneIndex3];

                var hipIndex = Array.IndexOf(bones, hips);
                var rest = hipIndex >= 0 ? bind[hipIndex] : hips.worldToLocalMatrix * skin.transform.localToWorldMatrix;

                // Collect active vertex rest positions first to build a coarse (height, azimuth)
                // inner-envelope grid so 3D pleat relief and lining-vs-pleat thickness are preserved.
                var active = new List<(int idx, Vector3 p, float drop, float rHoriz, float ang)>();
                float minDrop = float.PositiveInfinity, maxDrop = float.NegativeInfinity;
                for (int i = 0; i < weights.Length; ++i)
                {
                    var w = weights[i];
                    if (!fabric[i] || !(HasPanel(w) || w.weight0 >= .9999f && bones[w.boneIndex0] == hips)) continue;
                    var p = rest.MultiplyPoint3x4(source[i]);
                    var rel = p - center;
                    float drop = Vector3.Dot(rel, down);
                    var horiz = rel - down * drop;
                    float rHoriz = horiz.magnitude;
                    float ang = Mathf.Atan2(Vector3.Dot(horiz, forwardAxis), Vector3.Dot(horiz, acrossDir));
                    if (drop < minDrop) minDrop = drop;
                    if (drop > maxDrop) maxDrop = drop;
                    active.Add((i, p, drop, rHoriz, ang));
                }
                if (active.Count == 0) continue;

                const int NY = 16, NA = 12;
                var rMinGrid = new float[NY * NA];
                for (int k = 0; k < rMinGrid.Length; k++) rMinGrid[k] = float.PositiveInfinity;
                float dropSpan = Mathf.Max(maxDrop - minDrop, 1e-4f);
                int Bin(float drop, float ang)
                {
                    int yb = Mathf.Clamp((int)((drop - minDrop) / dropSpan * NY), 0, NY - 1);
                    int ab = Mathf.Clamp((int)((ang + Mathf.PI) / (2f * Mathf.PI) * NA), 0, NA - 1);
                    return yb * NA + ab;
                }
                foreach (var a in active)
                {
                    int b = Bin(a.drop, a.ang);
                    if (a.rHoriz < rMinGrid[b]) rMinGrid[b] = a.rHoriz;
                }

                var affected = new List<PanelVertex>(active.Count);
                var unique = new Dictionary<(Vector3, BoneWeight, bool), int>();
                var seams = new List<(int, int)>();
                var used = new HashSet<int>();
                foreach (var a in active)
                {
                    int i = a.idx;
                    var w = weights[i];
                    bool inner = isInner[i];
                    var key = (source[i], w, inner);
                    if (unique.TryGetValue(key, out int first)) { seams.Add((i, first)); continue; }
                    unique.Add(key, i);
                    used.Add(w.boneIndex0);
                    if (w.weight1 > 0) used.Add(w.boneIndex1);
                    if (w.weight2 > 0) used.Add(w.boneIndex2);
                    if (w.weight3 > 0) used.Add(w.boneIndex3);

                    float relief = Mathf.Clamp(a.rHoriz - rMinGrid[Bin(a.drop, a.ang)], 0f, 0.020f);
                    // Preserve at least 4.5 mm separation between inner lining and outer cloth shells
                    // plus 3D pleat relief so lining never Z-fights through outer pleats.
                    float tRad = inner ? (thighBase - innerDrop + relief * 0.35f)
                                       : (thighBase + 0.0025f + relief * 0.55f);
                    float sRad = inner ? (shinBase - innerDrop + relief * 0.25f)
                                       : (shinBase + 0.0025f + relief * 0.40f);

                    float posDrop = Mathf.Max(0f, a.drop);
                    float uDrop = HasShins ? Mathf.Min(posDrop, kneeDrop) : posDrop;
                    float lDrop = HasShins ? Mathf.Max(0f, posDrop - kneeDrop) : 0f;
                    bool checkShin = HasShins && posDrop > kneeDrop - 0.08f;

                    affected.Add(new PanelVertex
                    {
                        Index = i,
                        Weights = w,
                        Rest = a.p,
                        Left = _left.Outside(a.p),
                        Right = _right.Outside(a.p),
                        ShinLeft = checkShin ? _leftShin.Outside(a.p) : default,
                        ShinRight = checkShin ? _rightShin.Outside(a.p) : default,
                        UpperDrop = .7f * uDrop,
                        LowerDrop = .7f * lDrop,
                        Blend = Mathf.Clamp01(.5f + Vector3.Dot(a.p - center, acrossDir) / (acrossMag + 2f * authoredRadius)),
                        ThighRadius = tRad,
                        ShinRadius = sRad,
                        CheckShin = checkShin
                    });
                }
                if (affected.Count == 0) continue;

                // UniGLTF owns each runtime mesh. Isolate only multiply-instanced geometry.
                if (gltf.SkinnedMeshRenderers.Any(r => r != skin && r.sharedMesh == mesh) ||
                    gltf.MeshRenderers.Any(r => r.TryGetComponent<MeshFilter>(out var f) && f.sharedMesh == mesh))
                {
                    mesh = UnityEngine.Object.Instantiate(mesh);
                    gltf.AddResource(mesh);
                    skin.sharedMesh = mesh;
                }
                mesh.MarkDynamic();
                _cloth.Add(new Cloth
                {
                    Skin = skin, Bones = bones, Binds = bind, Pose = new Matrix4x4[bind.Length],
                    UsedBones = used.ToArray(), Seams = seams.ToArray(),
                    Source = source, Output = (Vector3[])source.Clone(), Panel = affected.ToArray()
                });
            }
        }

        static float MeasureLimbRadius(RuntimeGltfInstance gltf, Transform hips,
            Transform leftBone, Vector3 lStartLocal, Vector3 lEndLocal,
            Transform rightBone, Vector3 rStartLocal, Vector3 rEndLocal,
            HashSet<Transform> skirtJoints, float maxConsider)
        {
            var lToHip = hips.worldToLocalMatrix * leftBone.localToWorldMatrix;
            var lA = lToHip.MultiplyPoint3x4(lStartLocal);
            var lB = lToHip.MultiplyPoint3x4(lEndLocal);
            var lAB = lB - lA; float lLenSq = lAB.sqrMagnitude;

            var rToHip = hips.worldToLocalMatrix * rightBone.localToWorldMatrix;
            var rA = rToHip.MultiplyPoint3x4(rStartLocal);
            var rB = rToHip.MultiplyPoint3x4(rEndLocal);
            var rAB = rB - rA; float rLenSq = rAB.sqrMagnitude;
            if (lLenSq < 1e-6f || rLenSq < 1e-6f) return 0f;

            var radii = new List<float>(256);
            foreach (var skin in gltf.SkinnedMeshRenderers)
            {
                if (!skin || !skin.sharedMesh || !skin.sharedMesh.isReadable) continue;
                var bones = skin.bones;
                if (bones.Any(skirtJoints.Contains)) continue; // Skip skirt meshes.
                int li = Array.IndexOf(bones, leftBone);
                int ri = Array.IndexOf(bones, rightBone);
                if (li < 0 && ri < 0) continue;
                var mesh = skin.sharedMesh;
                var weights = mesh.boneWeights;
                var bind = mesh.bindposes;
                if (bind.Length != bones.Length) continue;
                int hi = Array.IndexOf(bones, hips);
                var rest = hi >= 0 ? bind[hi] : hips.worldToLocalMatrix * skin.transform.localToWorldMatrix;
                var verts = mesh.vertices;

                for (int i = 0; i < weights.Length; i++)
                {
                    var w = weights[i];
                    float wl = (w.boneIndex0 == li ? w.weight0 : 0f) + (w.boneIndex1 == li ? w.weight1 : 0f) +
                               (w.boneIndex2 == li ? w.weight2 : 0f) + (w.boneIndex3 == li ? w.weight3 : 0f);
                    float wr = (w.boneIndex0 == ri ? w.weight0 : 0f) + (w.boneIndex1 == ri ? w.weight1 : 0f) +
                               (w.boneIndex2 == ri ? w.weight2 : 0f) + (w.boneIndex3 == ri ? w.weight3 : 0f);
                    if (wl < 0.5f && wr < 0.5f) continue;
                    var p = rest.MultiplyPoint3x4(verts[i]);
                    Vector3 a = wl >= wr ? lA : rA, ab = wl >= wr ? lAB : rAB;
                    float lenSq = wl >= wr ? lLenSq : rLenSq;
                    float t = Vector3.Dot(p - a, ab) / lenSq;
                    if (t < 0f || t > 1f) continue;
                    float d = Vector3.Distance(p, a + ab * t);
                    if (d > 0.01f && d < maxConsider) radii.Add(d);
                }
            }
            if (radii.Count == 0) return 0f;
            radii.Sort();
            return radii[Mathf.Min(radii.Count - 1, (int)(radii.Count * 0.98f))];
        }

        static bool ConstrainPair(ref Vector3 point, Limb a, Vector3 outA, float radA, Limb b, Vector3 outB, float radB)
        {
            bool moved = false;
            // Coupled 2-plane projection prevents right-leg pushout from driving a pleat back into left leg.
            for (int iter = 0; iter < 4; iter++)
            {
                bool hitA = a.EvalPlane(point, outA, radA, out var nA, out float penA);
                bool hitB = b.EvalPlane(point, outB, radB, out var nB, out float penB);
                if (!hitA && !hitB) break;
                moved = true;
                if (hitA && !hitB)
                {
                    point += nA * (penA / nA.sqrMagnitude);
                }
                else if (hitB && !hitA)
                {
                    point += nB * (penB / nB.sqrMagnitude);
                }
                else
                {
                    float a11 = nA.sqrMagnitude, a22 = nB.sqrMagnitude, a12 = Vector3.Dot(nA, nB);
                    float det = a11 * a22 - a12 * a12;
                    if (det > 1e-4f * a11 * a22)
                    {
                        float kA = (a22 * penA - a12 * penB) / det;
                        float kB = (a11 * penB - a12 * penA) / det;
                        if (kA >= 0f && kB >= 0f)
                        {
                            point += nA * kA + nB * kB;
                            continue;
                        }
                    }
                    point += nA * (penA / a11);
                    if (b.EvalPlane(point, outB, radB, out nB, out penB))
                        point += nB * (penB / nB.sqrMagnitude);
                }
            }

            // Hard capsule-segment safety floor guarantees zero leg penetration even during extreme splits.
            float minASq = (radA - 1e-5f) * (radA - 1e-5f);
            float minBSq = (radB - 1e-5f) * (radB - 1e-5f);
            for (int iter = 0; iter < 3; iter++)
            {
                var cA = a.ClosestOnSegment(point);
                var vA = point - cA;
                float dASq = vA.sqrMagnitude;
                var cB = b.ClosestOnSegment(point);
                var vB = point - cB;
                float dBSq = vB.sqrMagnitude;
                bool inA = dASq < minASq;
                bool inB = dBSq < minBSq;
                if (!inA && !inB) break;
                moved = true;
                if (inA && inB)
                {
                    float pen = Mathf.Max(radA - Mathf.Sqrt(dASq), radB - Mathf.Sqrt(dBSq));
                    var esc = a.Swung(outA) + b.Swung(outB);
                    var sep = cA - cB;
                    if (sep.sqrMagnitude > 1e-8f) esc = Vector3.ProjectOnPlane(esc, sep.normalized);
                    esc = esc.sqrMagnitude > 1e-6f ? esc.normalized : Vector3.forward;
                    point += esc * pen;
                }
                else if (inA)
                {
                    float dA = Mathf.Sqrt(dASq);
                    var dir = dA > 1e-5f ? vA / dA : a.Swung(outA);
                    if (dir.sqrMagnitude < .25f) dir = Vector3.forward;
                    point = cA + dir.normalized * radA;
                }
                else
                {
                    float dB = Mathf.Sqrt(dBSq);
                    var dir = dB > 1e-5f ? vB / dB : b.Swung(outB);
                    if (dir.sqrMagnitude < .25f) dir = Vector3.forward;
                    point = cB + dir.normalized * radB;
                }
            }
            return moved;
        }

        // Blend only the three affine rows. Avoid a general matrix inverse per vertex.
        static void Add(ref Matrix4x4 m, in Matrix4x4 bone, float w)
        {
            m.m00 += bone.m00 * w; m.m01 += bone.m01 * w; m.m02 += bone.m02 * w; m.m03 += bone.m03 * w;
            m.m10 += bone.m10 * w; m.m11 += bone.m11 * w; m.m12 += bone.m12 * w; m.m13 += bone.m13 * w;
            m.m20 += bone.m20 * w; m.m21 += bone.m21 * w; m.m22 += bone.m22 * w; m.m23 += bone.m23 * w;
        }

        static Vector3 InverseOffset(in Matrix4x4 skin, Vector3 offset)
        {
            var a = new Vector3(skin.m00, skin.m10, skin.m20);
            var b = new Vector3(skin.m01, skin.m11, skin.m21);
            var c = new Vector3(skin.m02, skin.m12, skin.m22);
            var bc = Vector3.Cross(b, c);
            float det = Vector3.Dot(a, bc);
            if (Mathf.Abs(det) < 1e-6f) return default;
            return new Vector3(Vector3.Dot(offset, bc), Vector3.Dot(offset, Vector3.Cross(c, a)),
                Vector3.Dot(offset, Vector3.Cross(a, b))) / det;
        }

        internal void Apply()
        {
            if (_cloth.Count == 0) return;
            _left.Update(); _right.Update();
            Vector3 leftShinTravel = default, rightShinTravel = default;
            bool hasShins = HasShins;
            if (hasShins)
            {
                _leftShin.Update(); _rightShin.Update();
                leftShinTravel = _leftShin.Travel;
                rightShinTravel = _rightShin.Travel;
            }
            var hip = _hips.worldToLocalMatrix;
            var left = _left.Travel;
            var right = _right.Travel;
            foreach (var c in _cloth)
            {
                var pose = c.Pose;
                foreach (int i in c.UsedBones) pose[i] = hip * c.Bones[i].localToWorldMatrix * c.Binds[i];
                for (int i = 0; i < c.Panel.Length; ++i)
                {
                    ref readonly var v = ref c.Panel[i];
                    var w = v.Weights;
                    var skin = pose[w.boneIndex0];
                    if (w.weight1 > 0)
                    {
                        skin = default;
                        Add(ref skin, pose[w.boneIndex0], w.weight0);
                        Add(ref skin, pose[w.boneIndex1], w.weight1);
                        if (w.weight2 > 0) Add(ref skin, pose[w.boneIndex2], w.weight2);
                        if (w.weight3 > 0) Add(ref skin, pose[w.boneIndex3], w.weight3);
                    }
                    var source = c.Source[v.Index];
                    var animated = skin.MultiplyPoint3x4(source);
                    var point = v.Rest + Vector3.ClampMagnitude(animated - v.Rest, _slack);
                    point += Vector3.LerpUnclamped(right, left, v.Blend) * v.UpperDrop;
                    if (v.LowerDrop > 0f)
                        point += Vector3.LerpUnclamped(rightShinTravel, leftShinTravel, v.Blend) * v.LowerDrop;

                    ConstrainPair(ref point, _left, v.Left, v.ThighRadius, _right, v.Right, v.ThighRadius);
                    if (v.CheckShin && ConstrainPair(ref point, _leftShin, v.ShinLeft, v.ShinRadius, _rightShin, v.ShinRight, v.ShinRadius))
                        ConstrainPair(ref point, _left, v.Left, v.ThighRadius, _right, v.Right, v.ThighRadius);

                    // Undo only the linear part for the offset. Always start from bind
                    // vertices; never accumulate a previous correction or edit solver tails.
                    if (point == animated) { c.Output[v.Index] = source; continue; }
                    var delta = InverseOffset(skin, point - animated);
                    c.Output[v.Index] = delta.sqrMagnitude < 1 ? source + delta : source;
                }
                foreach (var (index, first) in c.Seams) c.Output[index] = c.Output[first];
                c.Skin.sharedMesh.SetVertices(c.Output, 0, c.Output.Length, UnityEngine.Rendering.MeshUpdateFlags.DontRecalculateBounds);
            }
        }
    }
}
