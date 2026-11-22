using System;
using System.Collections.Generic;
using UnityEngine;

namespace Gallop.Live
{
    public static class LiveNativeCrowdShaderLibrary
    {
        public const string Prefix = "Hidden/UmaViewer/LiveNativeCrowd/";
        public const string NativeDefault = "Gallop/3D/Live/Cyalume/CyalumeDefault";
        public const string NativeHighQuality = "Gallop/3D/Live/Cyalume/CyalumeDefault_hq";
        public const string NativeMob = "Gallop/3D/Live/Cyalume/MobShadow";
        public static IReadOnlyList<string> NativeFamilies { get; } = Array.AsReadOnly(new[] { NativeDefault, NativeHighQuality, NativeMob });
        public static string NativeIdentity(string name) => name != null && name.StartsWith(Prefix, StringComparison.Ordinal) ? name.Substring(Prefix.Length) : name;
        public static string ResourcePath(string name)
        {
            switch (NativeIdentity(name))
            {
                case NativeDefault: return "LiveNativeCrowdShaders/CyalumeDefault";
                case NativeHighQuality: return "LiveNativeCrowdShaders/CyalumeDefault_hq";
                case NativeMob: return "LiveNativeCrowdShaders/MobShadow";
                default: throw new InvalidOperationException("Unknown native crowd shader identity: " + name);
            }
        }
        public static Shader Require(string name)
        {
            name = NativeIdentity(name); var shader = Resources.Load<Shader>(ResourcePath(name));
            if (shader == null || shader.name != Prefix + name)
                throw new InvalidOperationException("Missing production crowd source shader: " + name);
            return shader;
        }
        public static bool IsFamily(string name)
        { name = NativeIdentity(name); return name == NativeDefault || name == NativeHighQuality || name == NativeMob; }
    }
}
