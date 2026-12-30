using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Threading;
using System.Threading.Tasks;
using UniGLTF;
using UniVRM10;
using UnityEngine;
using Key = UniVRM10.ExpressionKey;

namespace ViewerVrm
{
    public sealed class VrmAvatar : IDisposable
    {
        // UniVRM calls this interface with Time.deltaTime, including for scrubs and repeated draws.
        sealed class SongSprings : Vrm10FastSpringboneRuntimeStandalone, IVrm10SpringBoneRuntime
        {
            internal float Delta;
            internal bool Reset;
            internal int Steps, Resets;
            void IVrm10SpringBoneRuntime.Process(float ignored)
            {
                if (!Application.isPlaying) return;
                if (Reset)
                {
                    RestoreInitialTransform();
                    // Re-seed from the destination pose, including virtual and center-relative tails.
                    var buffer = m_bufferCombiner.Combined;
                    if (buffer != null)
                    {
                        var prev = buffer.PrevTails;
                        var current = buffer.CurrentTails;
                        var next = buffer.NextTails;
                        var transforms = buffer.TransformAccessArray;
                        foreach (var spring in buffer.Springs)
                        {
                            var center = spring.centerTransformIndex < 0 ? null : transforms[spring.centerTransformIndex];
                            for (int i = spring.logicSpan.startIndex; i < spring.logicSpan.EndIndex; ++i)
                            {
                                var logic = buffer.Logics[i];
                                var head = transforms[logic.headTransformIndex];
                                var tail = logic.tailTransformIndex >= 0 ? transforms[logic.tailTransformIndex].position :
                                    head.position + head.rotation * (Vector3)logic.boneAxis * logic.length;
                                prev[i] = next[i] = current[i] = center ? center.InverseTransformPoint(tail) : tail;
                            }
                        }
                    }
                    Resets++;
                }
                else if (Delta > 0)
                {
                    base.Process(Delta);
                    Steps++;
                }
            }
        }

        sealed class BoundedTextureDeserializer : ITextureDeserializer
        {
            readonly int _maxSize;
            readonly KtxTextureDeserializer _ktx = new();

            internal BoundedTextureDeserializer(int maxSize) => _maxSize = maxSize;

            static Color32[] BoxDownsample(Color32[] src, int sw, int sh, int tw, int th)
            {
                var dst = new Color32[tw * th];
                for (int y = 0; y < th; y++)
                {
                    int y0 = (int)((long)y * sh / th);
                    int y1 = Mathf.Max(y0 + 1, (int)((long)(y + 1) * sh / th));
                    int dstRow = y * tw;
                    for (int x = 0; x < tw; x++)
                    {
                        int x0 = (int)((long)x * sw / tw);
                        int x1 = Mathf.Max(x0 + 1, (int)((long)(x + 1) * sw / tw));
                        int r = 0, g = 0, b = 0, a = 0, n = 0;
                        for (int sy = y0; sy < y1; sy++)
                        {
                            int srcRow = sy * sw;
                            for (int sx = x0; sx < x1; sx++)
                            {
                                var c = src[srcRow + sx];
                                r += c.r; g += c.g; b += c.b; a += c.a; n++;
                            }
                        }
                        dst[dstRow + x] = new Color32((byte)(r / n), (byte)(g / n), (byte)(b / n), (byte)(a / n));
                    }
                }
                return dst;
            }

            public async Task<Texture2D> LoadTextureAsync(DeserializingTextureInfo info, IAwaitCaller awaitCaller)
            {
                if (!info.ImageData.IsCreated) return null;
                if (info.DataMimeType == "image/ktx2")
                    return await _ktx.LoadTextureAsync(info, awaitCaller);

                bool isLinear = info.ColorSpace == UniGLTF.ColorSpace.Linear;
                var src = new Texture2D(2, 2, TextureFormat.ARGB32, info.UseMipmap, isLinear);
                if (!src.LoadImage(info.ImageData.ToArray(), markNonReadable: false))
                {
                    UnityObjectDestroyer.DestroyRuntimeOrEditor(src);
                    return null;
                }
                await awaitCaller.NextFrame();

                bool canGpu = Application.isPlaying && SystemInfo.graphicsDeviceType != UnityEngine.Rendering.GraphicsDeviceType.Null;
                bool hasAlpha = src.format != TextureFormat.RGB24;
                int w = src.width, h = src.height;
                int tw = w, th = h;
                if (_maxSize > 0 && (w > _maxSize || h > _maxSize))
                {
                    float s = _maxSize / (float)Mathf.Max(w, h);
                    tw = Mathf.Max(4, (Mathf.RoundToInt(w * s) + 2) & ~3);
                    th = Mathf.Max(4, (Mathf.RoundToInt(h * s) + 2) & ~3);
                }

                Texture2D result;
                if (tw != w || th != h)
                {
                    // Pure CPU box downsample avoids D3D11 RenderTexture Y-flips and sRGB shifts.
                    var srcPixels = src.GetPixels32();
                    UnityObjectDestroyer.DestroyRuntimeOrEditor(src);
                    var dstPixels = BoxDownsample(srcPixels, w, h, tw, th);
                    srcPixels = null;
                    result = new Texture2D(tw, th, hasAlpha ? TextureFormat.RGBA32 : TextureFormat.RGB24, info.UseMipmap, isLinear);
                    result.SetPixels32(dstPixels);
                    // Build all mip levels BEFORE DXT compression so mip 1..N are never uninitialized.
                    result.Apply(updateMipmaps: info.UseMipmap, makeNoLongerReadable: false);
                    if (canGpu && (tw & 3) == 0 && (th & 3) == 0) result.Compress(false);
                    result.Apply(updateMipmaps: false, makeNoLongerReadable: true);
                }
                else
                {
                    result = src;
                    result.Apply(updateMipmaps: info.UseMipmap, makeNoLongerReadable: false);
                    if (canGpu && (w & 3) == 0 && (h & 3) == 0) result.Compress(false);
                    result.Apply(updateMipmaps: false, makeNoLongerReadable: true);
                }

                result.wrapModeU = info.WrapModeU;
                result.wrapModeV = info.WrapModeV;
                result.filterMode = info.FilterMode;
                return result;
            }
        }

        readonly Vrm10Instance _instance;
        readonly RuntimeGltfInstance _gltf;
        readonly SongSprings _springs;
        readonly SkirtClearance _skirt;
        readonly List<(SkinnedMeshRenderer skin, int index, int vowel, float weight)> _mouth = new();
        readonly (Transform joint, Quaternion rest)[] _joints;
        static readonly HumanBodyBones[] Required = {
            HumanBodyBones.Hips, HumanBodyBones.Spine, HumanBodyBones.Head,
            HumanBodyBones.LeftUpperLeg, HumanBodyBones.LeftLowerLeg, HumanBodyBones.LeftFoot,
            HumanBodyBones.RightUpperLeg, HumanBodyBones.RightLowerLeg, HumanBodyBones.RightFoot,
            HumanBodyBones.LeftUpperArm, HumanBodyBones.LeftLowerArm, HumanBodyBones.LeftHand,
            HumanBodyBones.RightUpperArm, HumanBodyBones.RightLowerArm, HumanBodyBones.RightHand
        };
        static readonly Key[] Vowels = { Key.Aa, Key.Ih, Key.Ou, Key.Ee, Key.Oh };
        public GameObject Root => _instance.gameObject;
        public Transform Bone(HumanBodyBones id) => _instance.TryGetBoneTransform(id, out var t) ? t : null;
        public int VowelCount => _mouth.Select(b => b.vowel).Distinct().Count();
        public int SpringCount => _instance.SpringBone.Springs.Count;
        public int Steps => _springs.Steps;
        public int Resets => _springs.Resets;
        public int Moving => _joints.Count(p => Quaternion.Angle(p.rest, p.joint.localRotation) > 0.1f);
        public float MouthMotion => _mouth.Count == 0 ? 0 : _mouth.Max(b => b.skin.GetBlendShapeWeight(b.index)) / 100f;
        public bool HasSkirtClearance => _skirt != null && _skirt.ClothCount > 0;

        static (byte[] data, string hash) Read(string path)
        {
            using var file = File.OpenRead(VrmOutfits.LocalPath(path));
            if (file.Length < 28 || file.Length > 128 << 20) throw new InvalidDataException("Invalid VRM size.");
            using var reader = new BinaryReader(file);
            var bytes = reader.ReadBytes((int)file.Length);
            VrmBounds.Validate(bytes);
            using var sha = SHA256.Create();
            return (bytes, BitConverter.ToString(sha.ComputeHash(bytes)).Replace("-", "").ToLowerInvariant());
        }

        public static async Task<VrmAvatar> LoadAsync(string path, CancellationToken ct = default, int maxTextureSize = 0)
        {
            ct.ThrowIfCancellationRequested();
            var (data, hash) = Application.isPlaying ? await Task.Run(() => Read(path), ct) : Read(path);
            ct.ThrowIfCancellationRequested();
            var springs = new SongSprings();
            ITextureDeserializer deserializer = maxTextureSize > 0
                ? new BoundedTextureDeserializer(maxTextureSize)
                : new UnityTextureDeserializer(ImportedTexturesAccessibility.NonReadable);
            Vrm10Instance instance = null;
            try
            {
                instance = await Vrm10.LoadBytesAsync(data, canLoadVrm0X: false,
                    controlRigGenerationOption: ControlRigGenerationOption.None, showMeshes: false,
                    textureDeserializer: deserializer,
                    ct: ct, springboneRuntime: springs);
                if (!instance) throw new InvalidDataException("No VRM 1.0 instance.");
                ct.ThrowIfCancellationRequested();
                instance.UpdateType = Vrm10Instance.UpdateTypes.None;
                instance.GetComponent<Animator>().enabled = false;
                var avatar = new VrmAvatar(instance, springs);
                Debug.Log($"[VRM] 1.0 file={Path.GetFileName(path)} sha256={hash} {avatar.Describe()}");
                return avatar;
            }
            catch
            {
                if (instance) Release(instance);
                else springs.Dispose();
                throw;
            }
        }

        VrmAvatar(Vrm10Instance instance, SongSprings springs)
        {
            _instance = instance;
            _gltf = instance.GetComponent<RuntimeGltfInstance>();
            _springs = springs;
            var bones = new HashSet<Transform>();
            foreach (var id in Required)
            {
                var t = Bone(id);
                if (!t || !bones.Add(t) || !float.IsFinite(t.position.sqrMagnitude))
                    throw new InvalidDataException("Invalid VRM bone: " + id);
            }
            if (_instance.Runtime.ControlRig != null || _instance.Runtime.SpringBone != springs)
                throw new InvalidOperationException("Unexpected VRM runtime owner.");
            var face = instance.Vrm.Expression;
            var clips = new[] { face.Aa, face.Ih, face.Ou, face.Ee, face.Oh };
            for (int v = 0; v < clips.Length; ++v)
            {
                if (clips[v])
                    foreach (var bind in clips[v].MorphTargetBindings)
                    {
                        var node = string.IsNullOrEmpty(bind.RelativePath) ? instance.transform : instance.transform.Find(bind.RelativePath);
                        if (!node || !node.TryGetComponent<SkinnedMeshRenderer>(out var skin) || !skin.sharedMesh ||
                            (uint)bind.Index >= skin.sharedMesh.blendShapeCount) throw new InvalidDataException("Invalid VRM vowel target.");
                        if (bind.Weight > 0) _mouth.Add((skin, bind.Index, v, bind.Weight * 100));
                    }
                if (!_mouth.Any(b => b.vowel == v)) Debug.LogWarning("[VRM] Missing morph bind: " + Vowels[v]);
            }
            _skirt = new SkirtClearance(instance, Bone(HumanBodyBones.Hips),
                Bone(HumanBodyBones.LeftUpperLeg), Bone(HumanBodyBones.RightUpperLeg),
                Bone(HumanBodyBones.LeftLowerLeg), Bone(HumanBodyBones.RightLowerLeg),
                Bone(HumanBodyBones.LeftFoot), Bone(HumanBodyBones.RightFoot));
            _joints = instance.SpringBone.Springs.SelectMany(s => s.Joints).Where(j => j).Distinct()
                .Select(j => (j.transform, j.transform.localRotation)).ToArray();
        }

        public string Describe()
        {
            var materials = _gltf.Materials;
            var toon = materials.Where(m => m && m.shader && m.shader.name.EndsWith("/MToon10", StringComparison.Ordinal)).ToArray();
            bool Mask(Material m) => m.IsKeywordEnabled("_ALPHATEST_ON");
            bool Outline(Material m) => m.GetFloat("_OutlineWidthMode") != 0 && m.GetFloat("_OutlineWidth") > 0;
            int bones = Enumerable.Range(0, (int)HumanBodyBones.LastBone).Count(i => Bone((HumanBodyBones)i));
            return $"bones={bones} required={Required.Length} vowels={VowelCount} springs={SpringCount} joints={_joints.Length} " +
                $"colliders={_instance.GetComponentsInChildren<VRM10SpringBoneCollider>(true).Length} textures={_gltf.Textures.Count} " +
                $"mtoon={toon.Length}/{materials.Count} mask={toon.Count(Mask)} outlines={toon.Count(Outline)} maskedOutlines={toon.Count(m => Mask(m) && Outline(m))} " +
                $"skirtClearance={_skirt.ClothCount}/{_skirt.PanelVertexCount} " +
                $"shown={_gltf.Renderers.Count(r => r.enabled)} shader={toon.FirstOrDefault()?.shader.name} passes={toon.FirstOrDefault()?.passCount}";
        }

        public void Show()
        {
            foreach (var m in _gltf.Materials)
                if (!m || !m.shader || !m.shader.isSupported || m.shader.name == "Hidden/InternalErrorShader")
                    throw new InvalidDataException("Unsupported VRM shader: " + m?.name);
            _gltf.ShowMeshes();
        }

        public void Face(float a, float i, float u, float e, float o, float left = 0, float right = 0,
            float happy = 0, float angry = 0, float sad = 0, float surprised = 0, float yaw = 0, float pitch = 0)
        {
            var runtime = _instance.Runtime;
            void Set(Key key, float value) => runtime.Expression.SetWeight(key, Mathf.Clamp01(value));
            Set(Vowels[0], a); Set(Vowels[1], i); Set(Vowels[2], u); Set(Vowels[3], e); Set(Vowels[4], o);
            var face = _instance.Vrm.Expression;
            if (face.BlinkLeft && face.BlinkRight)
            {
                Set(Key.BlinkLeft, left); Set(Key.BlinkRight, right);
            }
            else Set(Key.Blink, Mathf.Max(left, right));
            Set(Key.Happy, happy); Set(Key.Angry, angry); Set(Key.Sad, sad); Set(Key.Surprised, surprised);
            runtime.LookAt.SetYawPitchManually(yaw, pitch);
        }

        public void Process(float delta = 0, bool reset = false)
        {
            _springs.Delta = delta;
            _springs.Reset = reset;
            _instance.Runtime.Process();
            _skirt.Apply();
        }

        // Probe authored destinations, not just the input weights accepted by UniVRM.
        public void CheckVowel(int vowel)
        {
            if (vowel >= 0 && !_mouth.Any(b => b.vowel == vowel)) throw new InvalidDataException("Missing VRM vowel: " + vowel);
            foreach (var b in _mouth)
            {
                float expected = _mouth.Where(p => p.vowel == vowel && p.skin == b.skin && p.index == b.index).Sum(p => p.weight);
                if (!Mathf.Approximately(b.skin.GetBlendShapeWeight(b.index), expected))
                    throw new InvalidDataException($"VRM vowel {vowel} target {b.index}: expected {expected}, got {b.skin.GetBlendShapeWeight(b.index)}");
            }
        }

        // Check the live host input and the post-override result, including mixed vowels.
        public string CheckMouth(params float[] expected)
        {
            var expression = _instance.Runtime.Expression;
            for (int i = 0; i < Vowels.Length; i++)
                if (!Mathf.Approximately(expression.GetWeight(Vowels[i]), Mathf.Clamp01(expected[i])))
                    throw new InvalidDataException("Stale VRM input: " + Vowels[i]);
            foreach (var b in _mouth)
            {
                float value = _mouth.Where(p => p.skin == b.skin && p.index == b.index)
                    .Sum(p => p.weight * expression.ActualWeights[Vowels[p.vowel]]);
                if (!Mathf.Approximately(b.skin.GetBlendShapeWeight(b.index), value))
                    throw new InvalidDataException("Stale VRM morph: " + b.index);
            }
            return string.Join(",", Vowels.Select(v => expression.ActualWeights[v].ToString("F3", System.Globalization.CultureInfo.InvariantCulture)));
        }

        SkirtCheck _skirtCheck;
        public void StartSkirtCheck() => _skirtCheck = new SkirtCheck(_instance, Bone(HumanBodyBones.LeftUpperLeg), Bone(HumanBodyBones.RightUpperLeg));
        public void CheckSkirt(float time, bool transport = false) => _skirtCheck?.Sample(time, transport);
        public bool EndSkirtCheck(int expected, int expectedTransport = 6) => _skirtCheck?.Finish(expected, expectedTransport) ?? true;
        public (int frames, int intersected, float penetrationMm, float worstTime)? SkirtStats => _skirtCheck?.Stats;

        public float[] SpringPose()
        {
            var values = new float[_joints.Length * 4];
            for (int i = 0; i < _joints.Length; i++)
            {
                var q = _joints[i].joint.localRotation;
                for (int j = 0; j < 4; j++) values[i * 4 + j] = q[j];
            }
            return values;
        }

        public bool AtRest()
        {
            var b = _springs.m_bufferCombiner.Combined;
            if (b == null) return true;
            for (int i = 0; i < b.CurrentTails.Length; i++)
                if (!b.CurrentTails[i].Equals(b.PrevTails[i]) || !b.CurrentTails[i].Equals(b.NextTails[i])) return false;
            return true;
        }

        // Acceptance only: verify solver positions after writeback, not just the length of rigid mesh bones.
        public (float stretch, float displacement) SpringError()
        {
            var b = _springs.m_bufferCombiner.Combined;
            float stretch = 0, movement = 0;
            if (b != null)
            {
                foreach (var spring in b.Springs)
                {
                    var center = spring.centerTransformIndex < 0 ? null : b.TransformAccessArray[spring.centerTransformIndex];
                    for (int i = spring.logicSpan.startIndex; i < spring.logicSpan.EndIndex; i++)
                    {
                        var logic = b.Logics[i];
                        var head = b.TransformAccessArray[logic.headTransformIndex];
                        Vector3 tail = b.NextTails[i], prev = b.CurrentTails[i];
                        if (center) { tail = center.TransformPoint(tail); prev = center.TransformPoint(prev); }
                        float length = Vector3.Distance(head.position, tail);
                        float delta = Vector3.Distance(tail, prev);
                        if (!float.IsFinite(length + delta + head.localRotation.w)) return (float.PositiveInfinity, float.PositiveInfinity);
                        if (logic.length > 1e-5f) stretch = Mathf.Max(stretch, Mathf.Abs(length / logic.length - 1));
                        movement = Mathf.Max(movement, delta);
                    }
                }
            }
            return (stretch, movement);
        }

        static void Release(Vrm10Instance instance)
        {
            var gltf = instance.GetComponent<RuntimeGltfInstance>();
#if UNITY_EDITOR
            // In Edit Mode the runtime MonoBehaviours may never receive OnDestroy.
            if (!Application.isPlaying)
            {
                instance.DisposeRuntime();
                gltf.TransferOwnership((_, resource) => UnityObjectDestroyer.DestroyRuntimeOrEditor(resource));
            }
#endif
            gltf.Dispose();
        }

        public void Dispose()
        {
            if (_instance) Release(_instance);
        }
    }
}
