using System;
using Gallop.Live.Cutt;
using Gallop.RenderPipeline;
using UnityEngine;
using UnityEngine.Rendering;
using static Gallop.Live.Cutt.LiveTimelineDefine;

namespace Gallop.Live
{
    public static class NativeProjectionConsumer
    {
        // October StageController.UpdateLightProjectionAnimation0x4DB60F0: ceil, strict >
        // modulo trigger, and the authored native Y divisor (DivY, NOT DivX) are intentional.
        public static Vector4 AnimationUV(LightProjectionUpdateInfo info)
        {
            if (info.AnimationMaxCut <= 0) return new Vector4(info.AnimationScaleUV.x, info.AnimationScaleUV.y, info.AnimationOffsetUV.x, info.AnimationOffsetUV.y);
            if (info.AnimationDivX <= 0 || info.AnimationDivY <= 0) return Vector4.one;
            int frame = 0;
            if (info.AnimationTime > 0f)
            {
                float t = info.ProgressTime;
                if (t > info.AnimationTime) t -= (int)(t / info.AnimationTime) * info.AnimationTime;
                frame = Mathf.CeilToInt((t / info.AnimationTime) * info.AnimationMaxCut);
            }
            return new Vector4(1f / info.AnimationDivX, 1f / info.AnimationDivY,
                (float)(frame % info.AnimationDivX) / info.AnimationDivX,
                1f - (float)(frame / info.AnimationDivY) / info.AnimationDivY);
        }

        public static void Apply(ILiveProjector projector, LightProjectionUpdateInfo info, Vector3 position, Texture texture)
        {
            if (projector?.Component == null) return;
            var transform = projector.Component.transform;
            transform.localPosition = position; transform.localRotation = info.rotation; transform.localScale = info.scale;
            projector.IsActiveAndEnabled = info.isEnable;
            projector.OverrideIgnoreLayer = info.OverrideIgnoreLayer; projector.OverrideLayerMask = info.OverrideLayerMask;
            projector.BacksideOff = info.BacksideOff; projector.CharacterOnly = info.ProjectionToCharacterModelOnly;
            if (projector is CustomProjector normal)
            {
                normal.OrthoGraphic = info.orthographic; normal.OrthoGraphicSize = info.orthographicSize;
                normal.NearClipPlane = info.nearClipPlane; normal.FarClipPlane = info.farClipPlane; normal.FieldOfView = info.fieldOfView;
            }
            else if (projector is MirrorBallProjector mirror)
            {
                mirror.MirrorBallProjectionRadius = info.MirrorBallProjectionRadius;
                mirror.MirrorBallFallOffPower = info.MirrorBallFallOffPower;
                mirror.MirrorBallRotationAxis = info.MirrorBallRotateAxis;
                mirror.MirrorBallLoopRotationValue = info.MirrorBallRotateValue;
                mirror.MirrorBallIsLoopRotation = info.MirrorBallIsLoopRotation;
                mirror.MirrorBallLoopRotationSpeed = info.MirrorBallLoopRotationSpeed;
                mirror.MirrorBallUVOffset = info.MirrorBallUVOffset; mirror.MirrorBallUVScale = info.MirrorBallUVScale;
                mirror.MirrorBallUseCubeMap = info.MirrorBallUseCubeMap; mirror.MirrorBallBacksideFeather = info.MirrorBallBacksideFeather;
                mirror.AppTime = info.ProgressTime;
            }
            var material = projector.AcquireRuntimeMaterial(); if (material == null) return;
            material.SetColor("_ProjectorMulColor0", info.color); material.SetFloat("_ProjectorColorPower", info.colorPower);
            if (texture != null) material.SetTexture("_LightTex", texture); // missing native texture holds previous binding.
            ApplyBlend(material, info.LightBlendMode);
        }

        public static void ApplyAnimation(LightProjection projection, LightProjectionUpdateInfo info,
            Func<int, Texture> texture, LiveMovieLibrary movies)
        {
            if (projection == null || !projection.IsAnimationProjection || projection.Material == null) return;
            var material = projection.Material;
            if (info.AnimationTextureId == -1) { material.SetTexture("_AnimationTex", null); return; }
            Vector4 uv;
            if (info.UseMonitorMovie)
            {
                if (movies == null || !movies.TryGetExact(info.AnimationTextureId - 1, out var movie, true)) return;
                // Native borrows monitor-published current texture/ST; no mutable playback cursor call.
                material.SetTexture("_AnimationTex", movie.Texture);
                uv = new Vector4(movie.Scale.x, movie.Scale.y, movie.Offset.x, movie.Offset.y);
            }
            else
            {
                var value = texture?.Invoke(info.AnimationTextureId);
                if (value != null) material.SetTexture("_AnimationTex", value);
                uv = AnimationUV(info);
            }
            material.SetVector("_UVAdjust", uv);
        }

        public static void ApplyBlend(Material material, LightBlendMode mode)
        {
            if (material == null) return;
            BlendMode source, destination;
            switch (mode)
            {
                case LightBlendMode.Addition: source = BlendMode.One; destination = BlendMode.One; break;
                case LightBlendMode.Multiply: source = BlendMode.DstColor; destination = BlendMode.One; break; // native0x380184D
                case LightBlendMode.SoftAddition: source = BlendMode.OneMinusDstColor; destination = BlendMode.One; break;
                case LightBlendMode.AlphaBlend: source = BlendMode.SrcAlpha; destination = BlendMode.OneMinusSrcAlpha; break;
                case LightBlendMode.Multiply0: source = BlendMode.DstColor; destination = BlendMode.Zero; break;
                case LightBlendMode.Multiply2x: source = BlendMode.DstColor; destination = BlendMode.SrcColor; break;
                default: throw new ArgumentOutOfRangeException(nameof(mode));
            }
            if (material.HasProperty("_SrcBlend")) material.SetInt("_SrcBlend", (int)source);
            if (material.HasProperty("_DstBlend")) material.SetInt("_DstBlend", (int)destination);
        }
    }
}
