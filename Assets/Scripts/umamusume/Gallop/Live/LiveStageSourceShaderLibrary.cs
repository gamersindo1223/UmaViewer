using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using UnityEngine;

namespace Gallop.Live
{
    /// <summary>
    /// Exact linkage for editable native Stage/Prop source ports. Native bundle shaders
    /// are immutable material templates and test oracles, never production fallback.
    /// Neon is an authored material role: resolve its actual main/back shader identity.
    /// </summary>
    public static class LiveStageSourceShaderLibrary
    {
        public const string SourcePrefix = "Hidden/UmaViewer/LiveNativeStage/";
        public const string ResourcePrefix = "LiveStageShaders/";
        public const string NativeBundleSha256 = "7decb8069bf0ccf2fd3bfc8db0b1085042637879720a4e209b3380bcb8db1ca3";

        // Generated from the pinned shader bundle's complete exact Stage/Prop identity
        // census, including hidden siblings; excludes only existing C/Monitor mappings.
        // This is a source linkage registry, not a per-song or guessed content whitelist.
        private static readonly string[] Identities =
        {
            "Gallop/3D/Live/Stage/Default",
            "Gallop/3D/Live/Stage/DefaultCutoff",
            "Gallop/3D/Live/Stage/DefaultEnvMap",
            "Gallop/3D/Live/Stage/DefaultEnvMapNoAmbient",
            "Gallop/3D/Live/Stage/DefaultNoAmbient",
            "Gallop/3D/Live/Stage/DefaultNoAmbientAlpha",
            "Gallop/3D/Live/Stage/DefaultShadow",
            "Gallop/3D/Live/Stage/DefaultShadowNoAmbient",
            "Gallop/3D/Live/Stage/DefaultStencil",
            "Gallop/3D/Live/Stage/DefaultTransparent",
            "Gallop/3D/Live/Stage/DefaultTransparentNoAmbient",
            "Gallop/3D/Live/Stage/DefaultUVAmbient",
            "Gallop/3D/Live/Stage/DefaultWave",
            "Gallop/3D/Live/Stage/DefaultWaveNoAmbient",
            "Gallop/3D/Live/Stage/Grass",
            "Gallop/3D/Live/Stage/LightAdd1",
            "Gallop/3D/Live/Stage/LightAdd1_UV",
            "Gallop/3D/Live/Stage/LightAdd1_UVAlphaMask",
            "Gallop/3D/Live/Stage/LightBlend",
            "Gallop/3D/Live/Stage/LightBlink",
            "Gallop/3D/Live/Stage/LightBlinkBlend",
            "Gallop/3D/Live/Stage/LightBlinkSimple",
            "Gallop/3D/Live/Stage/MultiUvsetsBlend",
            "Gallop/3D/Live/Stage/Shadow",
            "Gallop/3D/Live/Stage/StageAlphaMask",
            "Gallop/3D/Live/Stage/StageDefaultShadowPanel",
            "Gallop/3D/Live/Stage/StageDepthOnly",
            "Gallop/3D/Live/Stage/StageLightAdd1_UVAlphaMask_TransmittedLightMask",
            "Gallop/3D/Live/Stage/StageLightBlinkCutoff",
            "Gallop/3D/Live/Stage/StageLightBlinkFadeout",
            "Gallop/3D/Live/Stage/StageMirrorBallShine",
            "Gallop/3D/Live/Stage/StageSubTexDistortionTransparentWave",
            "Gallop/3D/Live/Stage/StageSubTexDistortionWave",
            "Gallop/3D/Live/Stage/StageSunCatcher",
            "Gallop/3D/Live/Stage/StageTransmittedLightMask",
            "Gallop/3D/Live/Stage/StageTrasparentAlphaAdditiveWave",
            "Gallop/3D/Live/Stage/StageTrasparentAlphaWave",
            "Gallop/3D/Live/Stage/TransparentAlpha (CutoffFog)",
            "Gallop/3D/Live/Stage/UnlitVcolorNoFog",
            "Gallop/3D/Live/Stage/VertexAlphaAdditiveUVNoAmbient",
            "Gallop/3D/Prop/AlphaNolineToon/TSER",
            "Gallop/3D/Prop/AlphaNolineToon/TSERA",
            "Gallop/3D/Prop/AlphaNolineToon/TSERACf",
            "Gallop/3D/Prop/AlphaNolineToon/TSERAEm",
            "Gallop/3D/Prop/AlphaNolineToon/TSERAEmCf",
            "Gallop/3D/Prop/AlphaNolineToon/TSERARfl",
            "Gallop/3D/Prop/AlphaNolineToon/TSERARflCf",
            "Gallop/3D/Prop/AlphaNolineToon/TSERCf",
            "Gallop/3D/Prop/AlphaNolineToon/TSEREm",
            "Gallop/3D/Prop/AlphaNolineToon/TSEREmCf",
            "Gallop/3D/Prop/AlphaNolineToon/TSERRfl",
            "Gallop/3D/Prop/AlphaNolineToon/TSERRflCf",
            "Gallop/3D/Prop/HologramToon/TSERA",
            "Gallop/3D/Prop/Text",
            "Gallop/3D/Prop/Toon/R",
            "Gallop/3D/Prop/Toon/TSER",
            "Gallop/3D/Prop/Toon/TSERA",
            "Gallop/3D/Prop/Toon/TSERAEm",
            "Gallop/3D/Prop/Toon/TSERARfl",
            "Gallop/3D/Prop/Toon/TSEREm",
            "Gallop/3D/Prop/Toon/TSERRfl",
            "Gallop/3D/Prop/Transparent/Toon/R",
            "Hidden/Gallop/3D/Live/Stage/Alpha",
            "Hidden/Gallop/3D/Prop/Transparent/Toon/Outline",
        };
        private static readonly HashSet<string> Supported = new HashSet<string>(Identities, StringComparer.Ordinal);
        private static readonly ReadOnlyCollection<string> ReadOnlyIdentities = Array.AsReadOnly(Identities);

        public static IReadOnlyList<string> NativeShaderNames => ReadOnlyIdentities;

        public static string NativeIdentity(string name)
            => name != null && name.StartsWith(SourcePrefix, StringComparison.Ordinal)
                ? name.Substring(SourcePrefix.Length) : name;

        public static bool Contains(string name)
            => name != null && Supported.Contains(NativeIdentity(name));

        public static string SourceShaderName(string name)
            => SourcePrefix + RequireIdentity(name);

        public static string SourceResourcePath(string name)
            => ResourcePrefix + RequireIdentity(name).Replace("/", "__");

        public static Shader Require(Shader source)
        {
            if (source == null) throw new ArgumentNullException(nameof(source), "Stage material has no shader identity.");
            return Require(source.name);
        }

        public static Shader Require(string exactName)
        {
            string identity = RequireIdentity(exactName);
            string resource = ResourcePrefix + identity.Replace("/", "__");
            // Resources already caches assets. No session-owned shader clone, native
            // reference, Shader.Find alias, or cache retaining unloaded native bundles.
            var shader = Resources.Load<Shader>(resource);
            string expected = SourcePrefix + identity;
            if (shader == null || !string.Equals(shader.name, expected, StringComparison.Ordinal))
                throw new InvalidOperationException("Missing exact production stage shader '" + identity
                    + "' at Resources/" + resource + ". Expected '" + expected
                    + "'; compiled native originals and approximate double-sided shaders are not fallbacks.");
            if (!shader.isSupported)
                throw new InvalidOperationException("Production stage shader '" + identity
                    + "' is unsupported by the active graphics device. Native linkage must not silently fall back.");
            return shader;
        }

        private static string RequireIdentity(string name)
        {
            if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Stage shader identity is missing.", nameof(name));
            string identity = NativeIdentity(name);
            if (!Supported.Contains(identity))
                throw new InvalidOperationException("Unlinked native stage/prop shader family '" + identity
                    + "'. Resolve existing C/Monitor mappings first; unknown families require an exact source port.");
            return identity;
        }
    }
}
