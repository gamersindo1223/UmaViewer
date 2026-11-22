using System;
using System.IO;
using System.Reflection;
using UnityEngine;
using UnityEngine.Rendering;

namespace Gallop.RenderPipeline
{
    /// <summary>
    /// Raw native Unity Light v10 shadow policy receipt. Stage importer may verify its
    /// instantiated Light before timeline edits; no source Light is mutated by this type.
    /// </summary>
    public sealed class LiveNativeShadowLightReceipt
    {
        public LightType Type { get; private set; }
        public LightShadows Shadows { get; private set; }
        public LightShadowResolution Resolution { get; private set; }
        public int CustomResolution { get; private set; }
        public float Strength { get; private set; }
        public float Bias { get; private set; }
        public float NormalBias { get; private set; }
        public float NearPlane { get; private set; }
        public float Range { get; private set; }
        public float SpotAngle { get; private set; }
        public Matrix4x4 CullingMatrix { get; private set; }
        public bool UseCullingMatrix { get; private set; }
        public static LiveNativeShadowLightReceipt ReadUnity2022Light(byte[] bytes)
        {
            if (bytes == null || bytes.Length < 160 || bytes.Length > 4096) throw new InvalidDataException("Invalid native Light v10 object.");
            using (var r = new BinaryReader(new MemoryStream(bytes, false)))
            {
                r.ReadInt32(); r.ReadInt64(); r.ReadByte(); r.BaseStream.Position = (r.BaseStream.Position + 3) & ~3L;
                var value = new LiveNativeShadowLightReceipt { Type = (LightType)r.ReadInt32() };
                r.ReadInt32(); // shape
                r.BaseStream.Position += 16; r.ReadSingle(); // color/intensity
                value.Range = r.ReadSingle(); value.SpotAngle = r.ReadSingle(); r.ReadSingle(); r.ReadSingle();
                value.Shadows = (LightShadows)r.ReadInt32(); value.Resolution = (LightShadowResolution)r.ReadInt32(); value.CustomResolution = r.ReadInt32();
                value.Strength = r.ReadSingle(); value.Bias = r.ReadSingle(); value.NormalBias = r.ReadSingle(); value.NearPlane = r.ReadSingle();
                var matrix = Matrix4x4.zero;
                // Unity serialized Matrix4x4f names are e00,e01,e02,e03,e10,... .
                for (int row = 0; row < 4; row++) for (int column = 0; column < 4; column++) matrix[row, column] = r.ReadSingle();
                value.CullingMatrix = matrix; value.UseCullingMatrix = r.ReadBoolean();
                return value;
            }
        }
        public void VerifyImported(Light light)
        {
            if (light == null) throw new ArgumentNullException(nameof(light));
            if (light.type != Type || light.shadows != Shadows || light.shadowResolution != Resolution || light.shadowCustomResolution != CustomResolution
                || !Same(light.shadowStrength, Strength) || !Same(light.shadowBias, Bias) || !Same(light.shadowNormalBias, NormalBias)
                || !Same(light.shadowNearPlane, NearPlane) || !Same(light.range, Range) || !Same(light.spotAngle, SpotAngle))
                throw new InvalidDataException("Native stage Light shadow fields were not preserved by import: " + light.name);
            if (UseCullingMatrix)
            {
                // These optional engine members are stripped from the matching game
                // metadata. Resolve the host capability explicitly, never silently drop
                // an authored culling override on a host that cannot represent it.
                var flag = typeof(Light).GetProperty("useShadowMatrixOverride", BindingFlags.Instance | BindingFlags.Public);
                var matrix = typeof(Light).GetProperty("shadowMatrixOverride", BindingFlags.Instance | BindingFlags.Public);
                if (flag == null || matrix == null) throw new NotSupportedException("Native Light uses a culling override unavailable in this Unity host.");
                if (!(bool)flag.GetValue(light) || (Matrix4x4)matrix.GetValue(light) != CullingMatrix)
                    throw new InvalidDataException("Native stage Light shadow culling matrix was not preserved: " + light.name);
            }
        }
        static bool Same(float a, float b) => BitConverter.ToInt32(BitConverter.GetBytes(a), 0) == BitConverter.ToInt32(BitConverter.GetBytes(b), 0);
    }
}
