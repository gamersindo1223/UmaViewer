using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Gallop.Live
{
    // Native ShaderKinds select an identity, not a compiled output shader. Production
    // rendering resolves a distinct Resources source port; native bundle shaders are
    // retained only as provenance/reference-test inputs and never masquerade as ports.
    public sealed class LiveNativeShaderLibrary
    {
        public const string SourcePrefix = "Hidden/UmaViewer/LiveNative/";
        readonly Dictionary<string, Shader> references;
        readonly Dictionary<string, Shader> resolved = new Dictionary<string, Shader>(StringComparer.Ordinal);
        readonly Func<string, Shader> sourceResolver;
        readonly bool referenceTest;
        public bool IsReferenceTest => referenceTest;
        public LiveNativeShaderLibrary(IEnumerable<Shader> source, Func<string, Shader> productionSourceResolver = null)
            : this(source, productionSourceResolver ?? (name => Resources.Load<Shader>(SourceResourcePath(name))), false) { }
        LiveNativeShaderLibrary(IEnumerable<Shader> source, Func<string, Shader> resolver, bool isReferenceTest)
        {
            if (source == null) throw new ArgumentNullException(nameof(source));
            sourceResolver = resolver ?? throw new ArgumentNullException(nameof(resolver)); referenceTest = isReferenceTest;
            references = new Dictionary<string, Shader>(StringComparer.Ordinal);
            foreach (var shader in source)
            {
                if (shader == null) continue;
                if (references.TryGetValue(shader.name, out var other) && other != shader)
                    throw new InvalidOperationException("Ambiguous native character shader: " + shader.name);
                references[shader.name] = shader;
            }
        }
#if UNITY_EDITOR
        // Explicit oracle/fixture injection, unavailable in a player. This does not certify
        // production source coverage; GPU acceptance must resolve both libraries separately.
        public static LiveNativeShaderLibrary ForReferenceTests(Func<string, Shader> nativeResolver)
            => new LiveNativeShaderLibrary(Array.Empty<Shader>(), nativeResolver, true);
#endif
        public static string NativeIdentity(string name)
            => name != null && name.StartsWith(SourcePrefix, StringComparison.Ordinal) ? name.Substring(SourcePrefix.Length) : name;
        public static string SourceResourcePath(string nativeName)
        {
            if (string.IsNullOrWhiteSpace(nativeName)) throw new ArgumentNullException(nameof(nativeName));
            return "LiveModelShaders/" + NativeIdentity(nativeName).Replace("/", "__");
        }
        public static string SourceShaderName(string nativeName) => SourcePrefix + NativeIdentity(nativeName);
        public bool TryGetReference(string nativeName, out Shader shader) => references.TryGetValue(NativeIdentity(nativeName), out shader);
        public Shader Require(string name)
        {
            name = NativeIdentity(name);
            if (string.IsNullOrWhiteSpace(name)) throw new InvalidOperationException("Native character shader identity is missing.");
            if (resolved.TryGetValue(name, out var cached) && cached != null) return cached;
            Shader shader = sourceResolver(name);
            if (shader == null || !referenceTest && shader.name != SourceShaderName(name))
                throw new InvalidOperationException("Missing production character shader family '" + name + "' (Resources/"
                    + SourceResourcePath(name) + "). Native compiled originals are reference data, not source ports.");
            resolved[name] = shader; return shader;
        }
        public Shader Resolve(LiveModelMaterialSlot slot, int shaderType, bool numberBody, string roleEffectShader = null)
        {
            if (slot == null || slot.Source == null || slot.Source.shader == null) throw new ArgumentException("Native material slot has no source shader.");
            string name = Name(slot.Role, NativeIdentity(roleEffectShader ?? slot.Source.shader.name), shaderType, numberBody)
                ?? NativeIdentity(slot.Source.shader.name);
            return Require(name);
        }
        public IReadOnlyList<string> MissingFamilies(IEnumerable<string> names)
        {
            if (names == null) throw new ArgumentNullException(nameof(names));
            var missing = new List<string>();
            foreach (string name in names.Select(NativeIdentity).Distinct(StringComparer.Ordinal))
            {
                Shader shader = sourceResolver(name);
                if (shader == null || !referenceTest && shader.name != SourceShaderName(name)) missing.Add(name);
            }
            return missing.AsReadOnly();
        }
        public static int Effect(string shaderName)
        {
            // CharaPartsHolder.GetShaderEffectType0x5062F20 checks these exact shader
            // identities, NOT whether an arbitrary shader name happens to end in Em/Rfl.
            switch (NativeIdentity(shaderName))
            {
                case "Gallop/3D/Chara/Toon/TSEREm": case "Gallop/3D/Chara/Toon/TSERAEm":
                case "Gallop/3D/Chara/ToonFace/TSEREm": case "Gallop/3D/Chara/ToonFace/TSERAEm":
                case "Gallop/3D/Chara/ToonHair/TSEREm": case "Gallop/3D/Chara/ToonHair/TSERAEm": return 0;
                case "Gallop/3D/Chara/Toon/TSERRfl": case "Gallop/3D/Chara/Toon/TSERARfl":
                case "Gallop/3D/Chara/ToonHair/TSERRfl": case "Gallop/3D/Chara/ToonHair/TSERARfl": return 1;
                default: return -1;
            }
        }
        public static string Name(LiveModelMaterialRole role, string sourceShader, int type, bool numberBody = false)
        {
            if (type < 0 || type > 10) throw new ArgumentOutOfRangeException(nameof(type));
            int effect = Effect(sourceShader);
            switch (role)
            {
                case LiveModelMaterialRole.Body: case LiveModelMaterialRole.BodyAlphaSecond: case LiveModelMaterialRole.BodyProp:
                case LiveModelMaterialRole.Attachment:
                    return numberBody && role == LiveModelMaterialRole.Body ? TrackSuit(type) : Body(type, effect);
                case LiveModelMaterialRole.BodyAlpha: case LiveModelMaterialRole.AttachmentAlpha: return Alpha(type, effect, false);
                case LiveModelMaterialRole.BodyBillboard:
                    // SetShader0x51A7640..76D6: shader kinds41/42/43; no emissive override.
                    return P + (type == 6 || type == 7 ? "NolineToon/TSERAB" : type == 3 || type == 4 ? "DitherNolineToon/TSERB" : "NolineToon/TSERB");
                case LiveModelMaterialRole.Hair: case LiveModelMaterialRole.HairAlphaSecond: case LiveModelMaterialRole.HairProp:
                case LiveModelMaterialRole.HairBillboard: return Hair(type, effect);
                case LiveModelMaterialRole.HairAlpha: return Alpha(type, effect, true);
                case LiveModelMaterialRole.Face: case LiveModelMaterialRole.FaceProp: case LiveModelMaterialRole.Jaw: return Face(type, effect);
                case LiveModelMaterialRole.Tail: return Body(type, -1);
                case LiveModelMaterialRole.Mayu:
                    return P + (type == 3 || type == 4 ? "DitherToonMayu" : type == 6 ? "ToonMayu/A"
                        : type == 8 ? "HologramToonMayu/A" : type == 9 ? "HologramToonOnly" : type == 10 ? "ScreenMappingToonMayu" : "ToonMayu");
                case LiveModelMaterialRole.Eye:
                    return P + (type == 1 || type == 2 ? "ToonEye/T" : type == 3 || type == 4 ? "DitherToonEye/T"
                        : type == 6 ? "ToonEye/TA" : type == 8 ? "HologramToonEye/TA" : type == 9 ? "HologramToonOnly"
                        : type == 10 ? "ScreenMappingToonEye/T" : "Unlit");
                case LiveModelMaterialRole.Cheek:
                    return P + (type == 3 || type == 4 ? "DitherMultiplyCheek" : type == 9 ? "HologramToonOnly" : "MultiplyCheek");
                default: return null;
            }
        }
        const string P = "Gallop/3D/Chara/";
        static string Body(int type, int effect)
        {
            // ModelController.GetBodyShader0x51990F0; type5 is deliberately Unlit here.
            if (type == 8) return P + "HologramToon/TSERA";
            if (type == 9) return P + "HologramToonOnly";
            if (type == 10) return P + "ScreenMappingToon/TSER";
            if (type == 0 || type == 5) return P + "Unlit";
            string family = type == 1 || type == 6 ? "Toon/" : type == 2 || type == 7 ? "NolineToon/"
                : type == 3 ? "DitherToon/" : "DitherNolineToon/";
            string suffix = type == 6 || type == 7 ? "TSERA" : "TSER";
            if (effect == 0) suffix += "Em";
            else if (effect == 1 && type != 3 && type != 4) suffix += "Rfl";
            return P + family + suffix;
        }
        static string Hair(int type, int effect)
        {
            if (type == 8) return P + "HologramToonHair/TSERA";
            if (type == 9) return P + "HologramToonOnly";
            if (type == 10) return P + "ScreenMappingToonHair/TSER";
            if (type == 0 || type == 5) return P + "Unlit";
            if (type == 4) return Body(type, effect == 0 ? 0 : -1);
            string family = type == 1 || type == 6 ? "ToonHair/" : type == 3 ? "DitherToonHair/" : "NolineToonHair/";
            string suffix = type == 6 || type == 7 ? "TSERA" : "TSER";
            if (effect == 0) suffix += "Em";
            else if (effect == 1 && type != 3) suffix += "Rfl";
            return P + family + suffix;
        }
        static string Face(int type, int effect)
        {
            if (type == 8) return P + "HologramToonFace/TSERA";
            if (type == 9) return P + "HologramToonOnly";
            if (type == 10) return P + "ScreenMappingToonFace/TSER";
            if (type == 0 || type == 5) return P + "Unlit";
            if (type == 4) return Body(type, effect == 0 ? 0 : -1);
            string family = type == 1 || type == 6 ? "ToonFace/" : type == 3 ? "DitherToonFace/" : "NolineToonFace/";
            string suffix = type == 6 || type == 7 ? "TSERA" : "TSER";
            return P + family + suffix + (effect == 0 ? "Em" : string.Empty);
        }
        static string Alpha(int type, int effect, bool hair)
        {
            if (type == 8 || type == 9 || type == 10) return hair ? Hair(type, effect) : Body(type, effect);
            if (type == 0 || type == 5) return P + "Unlit";
            if (type == 3 || type == 4) return P + "AlphaDitherNolineToon" + (hair ? "Hair/" : "/") + "TSER";
            return P + "AlphaNolineToon" + (hair ? "Hair/" : "/")
                + (type == 6 || type == 7 ? "TSERA" : "TSER") + (effect == 1 ? "Rfl" : string.Empty);
        }
        static string TrackSuit(int type)
        {
            // GetBodyTrackSuitShader0x51994B0 jump table1..7.
            if (type == 1) return P + "ToonColor/TSER";
            if (type == 3) return P + "DitherToonColor/TSER";
            if (type == 6) return P + "ToonColor/TSERA";
            if (type == 2 || type == 7) return P + "NolineToonColor/TSER";
            return P + "Unlit";
        }
    }
}
