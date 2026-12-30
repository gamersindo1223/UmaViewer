using System;
using System.Collections.Generic;
using Gallop.Live.Cutt;
using UnityEngine;
using UnityEngine.Rendering;

namespace Gallop.Live
{
    // Supplied native movie frames, not a guessed generic texture fallback. Live UVMovie owner implements this.
    public interface ILiveMonitorMovie
    {
        bool IsLightMode { get; }
        Texture Texture { get; }
        Vector2 Offset { get; }
        Vector2 Scale { get; }
        void SetPlayStartFrame(int frame);
        void SetTime(float time, bool reverse);
        void SetImageNo(int imageNo);
    }

    public sealed class LiveMonitorSourceContext
    {
        // StaticVariableDefine.Live.LiveQualitySettings.IsMonitor. IsMonitorCamera affects source RT SIZE separately.
        public bool IsMonitor;
        public RenderTexture[] MonitorTextures;
        public RenderTexture SavedMainCameraTexture;
        public ILiveMonitorMovie[] Movies;
        public Func<int, (int charaId, int dressId)?> GetCharacter;
        public Texture ChampionsMeetingLogo;
        public Texture ChampionsMeetingGoalCapture;
        public Texture ChampionsMeetingGoalFallback;
        // Native monitorId==0, dispID==0 && colorFade.a>0; receives final compositor source, not this material's RT.
        public Action<bool> SetFinalCompositeToMonitorZero;
        public Action<string> ReportUnresolved;
        // Standalone teardown retargets only still-owned references, including named destinations.
        public Action<Texture, Texture> ReplaceTexture;
        // Transactional counterpart of ReplaceTexture. Preparation must not publish material state;
        // exact slot journals remain reversible until the entire render group completes.
        public Func<Texture, Texture, ILiveRenderResizeTransaction> PrepareTextureReplacement;
    }

    public static class LiveMonitorMaterialMath
    {
        // StageController..cctor0x4DBC350 copies float4(1,1,0,0) at0x63BDC50.
        public static readonly Vector4 IdentityUV = new Vector4(1, 1, 0, 0);
        // MonitorController.UpdateParam0x4D95270. Negative sizes remain negative; remainder is signed fmod.
        public static void NormalizeUV(ref Vector2 center, ref Vector2 scale, bool multi, out Vector2 offset)
        {
            if (multi)
            {
                scale.x = Mathf.Round(scale.x); scale.y = Mathf.Round(scale.y);
                if (scale.x == 0) scale.x = 1;
                if (scale.y == 0) scale.y = 1;
            }
            else
            {
                scale.x = Mathf.Clamp(scale.x, -1, 1); scale.y = Mathf.Clamp(scale.y, -1, 1);
            }
            float x = multi ? 0 : scale.x % 1f, y = multi ? 0 : scale.y % 1f;
            if (!multi && x == 0) x = 1;
            if (!multi && y == 0) y = 1;
            center.x = Mathf.Clamp(center.x, x - 1, 1 - x);
            center.y = Mathf.Clamp(center.y, y - 1, 1 - y);
            offset = new Vector2(center.x * .5f + .5f - scale.x * .5f, center.y * .5f + .5f - scale.y * .5f);
        }

        // LiveUtil.TransformAspectRatio0x380AAB0; uvScale/offset center crop, not stretch/letterbox.
        public static Vector4 AspectCrop(Vector2 sourceSize, float targetAspect)
        {
            float sourceAspect = sourceSize.x / sourceSize.y;
            Vector2 scale = Vector2.one, offset = Vector2.zero;
            if (targetAspect > sourceAspect)
            {
                scale.y = sourceSize.x / targetAspect / sourceSize.y;
                offset.y = (1 - scale.y) * .5f;
            }
            else
            {
                scale.x = sourceSize.y * targetAspect / sourceSize.x;
                offset.x = (1 - scale.x) * .5f;
            }
            return new Vector4(scale.x, scale.y, offset.x, offset.y);
        }
    }

    public sealed class LiveMonitorMaterialTarget
    {
        public readonly Material Material;
        public readonly int InitialRenderQueue;
        public readonly bool IsEnabledUVAdjust;
        public readonly bool HasFilterTexture;
        public readonly Vector2 FilterTextureBaseScale;
        private readonly Renderer renderer;
        private readonly bool checksRenderer;
        public bool IsAlive => Material != null && (!checksRenderer || (renderer != null && renderer.sharedMaterial == Material));

        public LiveMonitorMaterialTarget(Material runtime, int initialRenderQueue, bool uvAdjust, bool filter, Vector2 filterBase, Renderer renderer = null)
        {
            Material = runtime != null ? runtime : throw new ArgumentNullException(nameof(runtime));
            InitialRenderQueue = initialRenderQueue; IsEnabledUVAdjust = uvAdjust;
            HasFilterTexture = filter; FilterTextureBaseScale = filterBase;
            this.renderer = renderer; checksRenderer = renderer != null;
        }
    }

    // A control consumer over explicitly bound materials/sources. It never discovers a source by object name.
    public sealed class LiveMonitorControlConsumer
    {
        private readonly Dictionary<int, (int index, List<LiveMonitorMaterialTarget> targets)> groups
            = new Dictionary<int, (int, List<LiveMonitorMaterialTarget>)>();
        private readonly LiveMonitorSourceContext context;
        public LiveMonitorControlConsumer(LiveMonitorSourceContext context)
            => this.context = context ?? throw new ArgumentNullException(nameof(context));

        public void AddResolvedSlot(int monitorId, LiveMonitorMaterialTarget target)
        {
            // Stage constants .cctor0x578CD80 + LabelToIDDictionary0x4D7D770: "Monitor"+'A'..'Z'.
            if ((uint)monitorId >= 26) throw new ArgumentOutOfRangeException(nameof(monitorId));
            if (target == null) throw new ArgumentNullException(nameof(target));
            int hash = LiveBgColor2Evaluator.NameHash("Monitor" + (char)('A' + monitorId));
            if (!groups.TryGetValue(hash, out var group)) group = (monitorId, new List<LiveMonitorMaterialTarget>());
            group.targets.Add(target); groups[hash] = group;
        }

        public void Apply(ref MonitorControlUpdateInfo info)
        {
            // Native0x4DB7910 rejects negative dispID before touching materials, including queue/blend.
            if (info.dispID < 0 || !groups.TryGetValue(info.TimelineNameHash, out var group)) return;
            foreach (var target in group.targets)
            {
                if (!target.IsAlive) continue;
                Apply(target, group.index, ref info);
            }
        }

        private void Apply(LiveMonitorMaterialTarget target, int monitorId, ref MonitorControlUpdateInfo info)
        {
            var material = target.Material;
            if (monitorId == 0) context.SetFinalCompositeToMonitorZero?.Invoke(info.dispID == 0 && info.colorFade.a > 0);
            // ShaderManager.PropertyId317/318/503, 0x4DB8CB0. Optional uniforms are checked, never invented.
            if (material.HasProperty("_BlendFactor")) material.SetFloat("_BlendFactor", info.blendFactor);
            if (target.HasFilterTexture) material.SetTextureScale("_FilterTex", target.FilterTextureBaseScale * info.FilterTexScale);
            if (target.IsEnabledUVAdjust) material.SetVector("_UVAdjust", LiveMonitorMaterialMath.IdentityUV);
            if (info.IsUseMonitorCamera)
            {
                bool capture = context.IsMonitor || info.IsForcedUseMonitorCamera;
                Texture texture;
                if (capture)
                {
                    if (context.MonitorTextures == null || (uint)info.dispID >= context.MonitorTextures.Length)
                        texture = null;
                    else texture = context.MonitorTextures[info.dispID];
                }
                else texture = context.SavedMainCameraTexture;
                if (texture != null)
                {
                    Vector2 center = info.pos, size = info.size;
                    LiveMonitorMaterialMath.NormalizeUV(ref center, ref size, info.multiFlag, out var offset);
                    material.mainTexture = texture; texture.wrapMode = TextureWrapMode.Clamp;
                    material.mainTextureOffset = offset; material.mainTextureScale = size;
                    material.SetColor("_ColorFade", info.colorFade);
                    //0x4DB7CB0 COLOR_CLEAR; authored BaseColor only belongs to extra-content routes.
                    material.SetColor("_BaseColor", Color.clear);
                    SetUVAdjust(target, texture);
                    if (capture) info.UseMonitorCameraIndex = info.dispID;
                }
                else context.ReportUnresolved?.Invoke("Monitor source unavailable: " + info.dispID);
            }
            else if (info.ExtraContent != LiveTimelineKeyMonitorControlData.ExtraContent.None)
            {
                //0x4DB7FE0/0x4DB8370: logo and goal have different native UV rules.
                bool goal = info.ExtraContent == LiveTimelineKeyMonitorControlData.ExtraContent.ChampionsMeetingGoal;
                bool capturedGoal = goal && context.ChampionsMeetingGoalCapture != null;
                Texture texture = goal ? (capturedGoal ? context.ChampionsMeetingGoalCapture : context.ChampionsMeetingGoalFallback)
                    : info.ExtraContent == LiveTimelineKeyMonitorControlData.ExtraContent.ChampionsMeetingLogo ? context.ChampionsMeetingLogo : null;
                if (texture != null)
                {
                    var scale = new Vector2(1f / info.size.x, (float)texture.width / texture.height / info.AspectRatio / info.size.y);
                    // Native captured-goal top alignment is 0.95 - scale.y (0x4DB852D, float0x3F733333).
                    float y = capturedGoal ? .95f - scale.y : (1 - scale.y) * .5f;
                    material.mainTexture = texture; texture.wrapMode = TextureWrapMode.Clamp;
                    material.mainTextureOffset = new Vector2((1 - scale.x) * .5f - scale.x * info.pos.x, y - scale.y * info.pos.y);
                    material.mainTextureScale = scale;
                    material.SetColor("_ColorFade", info.colorFade);
                    material.SetFloat("_Alpha", info.CrossFadeRate);
                    material.SetColor("_BaseColor", info.BaseColor);
                    SetUVAdjust(target, texture);
                }
                else context.ReportUnresolved?.Invoke("Monitor extra-content owner unavailable: " + info.ExtraContent);
            }
            else
            {
                ApplyMovie(target, ResolveMovieIndex(info), info.textureLabel, info);
                ApplyMovie(target, info.DispID2 - 1, "_FadeTex", info);
                material.SetColor("_ColorFade", info.colorFade);
                material.SetFloat("_Alpha", info.CrossFadeRate);
            }
            material.renderQueue = info.IsRenderQueue ? info.RenderQueueNo : target.InitialRenderQueue;
            //0x3801900 writes neither unless BOTH blend properties exist; disabled flag holds previous pair.
            if (info.IsEnabledBlendMode && material.HasProperty("_SrcBlend") && material.HasProperty("_DstBlend"))
            {
                material.SetFloat("_SrcBlend", (float)info.SrcBlendMode);
                material.SetFloat("_DstBlend", (float)info.DstBlendMode);
            }
        }

        private int ResolveMovieIndex(MonitorControlUpdateInfo info)
        {
            int result = info.dispID;
            bool checkedId = false;
            if (info.ChangeUVSettingArray != null && context.GetCharacter != null)
                foreach (var setting in info.ChangeUVSettingArray)
                {
                    if (setting == null || !setting.IsChangeUVSetting || setting.DispID < 0 || setting.ConditionArray == null) continue;
                    bool matches = true;
                    for (int i = 0; i < setting.ConditionArray.Length; i++)
                    {
                        var condition = setting.ConditionArray[i];
                        if (condition == null || !condition.IsCheck) continue;
                        if (condition.CharaId <= 0 && condition.DressId <= 0) continue;
                        checkedId = true;
                        var character = context.GetCharacter(i);
                        if (!character.HasValue || (condition.CharaId > 0 && condition.CharaId != character.Value.charaId)
                            || (condition.DressId > 0 && condition.DressId != character.Value.dressId)) { matches = false; break; }
                    }
                    if (matches) { result = setting.DispID; break; }
                }
            int index = result - 1;
            return checkedId && context.Movies != null && (uint)index < context.Movies.Length && context.Movies[index] != null
                ? index : info.dispID - 1;
        }

        private void ApplyMovie(LiveMonitorMaterialTarget target, int index, string label, MonitorControlUpdateInfo info)
        {
            if (index < 0) return;
            var movies = context.Movies;
            if (movies == null) { context.ReportUnresolved?.Invoke("Monitor UVMovie owner unavailable"); return; }
            // Windows 0x4A1AB30/0x49C8560: no authored rows means no texture write; UpdateMonitor still applies the fade.
            if (movies.Length == 0) return;
            //0x4DB7E4D: out-of-range or unloaded slot falls back to authored movie slot0, not an arbitrary texture.
            if (index >= movies.Length) index = 0;
            var movie = movies[index] ?? movies[0];
            if (movie == null || movie is ILiveMovieFrameSource ready && !ready.IsReady) return;
            var material = target.Material;
            // Monitor controls publish the controller cursor; projected lighting consumes this
            // CURRENT Texture/ST later in native stage order. Post uses nonmutating Sample separately.
            if (movie.IsLightMode) movie.SetImageNo(string.IsNullOrEmpty(label) ? info.LightImageNo : info.LightImageNo2);
            else { movie.SetPlayStartFrame(info.playStartOffsetFrame); movie.SetTime(info.speed * info.progressTime, info.reversePlayFlag); }
            Texture texture = movie.Texture; Vector2 offset = movie.Offset, scale = movie.Scale;
            // Publication above happens even if this material omits the named destination.
            if (!string.IsNullOrEmpty(label) && !material.HasProperty(label)) return;
            if (string.IsNullOrEmpty(label))
            {
                material.mainTexture = texture; material.mainTextureOffset = offset; material.mainTextureScale = scale;
            }
            else
            {
                material.SetTexture(label, texture); material.SetTextureOffset(label, offset); material.SetTextureScale(label, scale);
                if (target.HasFilterTexture) material.SetTextureScale("_FilterTex", target.FilterTextureBaseScale * info.FilterTexScale);
            }
        }

        private static void SetUVAdjust(LiveMonitorMaterialTarget target, Texture texture)
        {
            if (!target.IsEnabledUVAdjust) return;
            float width = target.Material.GetFloat("_MonitorWidth"), height = target.Material.GetFloat("_MonitorHeight");
            target.Material.SetVector("_UVAdjust", width >= 1 && height >= 1
                ? LiveMonitorMaterialMath.AspectCrop(new Vector2(texture.width, texture.height), width / height) : LiveMonitorMaterialMath.IdentityUV);
        }
    }
}
