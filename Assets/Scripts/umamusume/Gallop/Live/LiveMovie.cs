using System;
using UnityEngine;

namespace Gallop.Live
{
    // Supplemental API: existing ILiveMonitorMovie implementations/test doubles remain valid.
    public interface ILiveMovieFrameSource : ILiveMonitorMovie
    {
        bool IsReady { get; }
        bool IsLoadAlways { get; }
        bool HasMask { get; }
        Texture MaskTexture { get; }
        int FrameCount { get; }
        float FramesPerSecond { get; }
        int CurrentFrame { get; }
        bool IsPlaying(float time);
        LiveMovieFrame Sample(float time, bool reverse, int playStartFrame = 0);
        LiveMovieFrame SampleRawTime(float time, bool reverse);
        LiveMovieFrame SampleImage(int imageNo);
    }

    public readonly struct LiveMovieFrame
    {
        public readonly Texture Texture, MaskTexture;
        public readonly Vector2 Offset, Scale;
        public readonly int FrameIndex, TextureIndex;
        public bool IsReady => Texture != null;
        public Vector4 ST => new Vector4(Scale.x, Scale.y, Offset.x, Offset.y);
        public LiveMovieFrame(Texture texture, Texture mask, Vector2 offset, Vector2 scale, int frame, int textureIndex)
        { Texture = texture; MaskTexture = mask; Offset = offset; Scale = scale; FrameIndex = frame; TextureIndex = textureIndex; }
    }

    // Exact JSON names, including the game's Freme spelling. dump.cs TDI28931..28933.
    [Serializable] public sealed class LiveMovieVector2 { public double x, y; }
    [Serializable] public sealed class LiveMovieFrameInfo
    {
        public double Fps;
        public int Count;
        public double StartOffsetSec, EndOffsetSec;
        public bool IsLoop;
        public double StartLoopSec, EndLoopSec;
        public int LoopCount;
        public LiveMovieVector2 Size;
    }
    [Serializable] public sealed class LiveMovieData
    {
        public string Name;
        public int ImageCount, FremePerImage, FremePerWidth;
        public LiveMovieFrameInfo FrameInfo;
        public bool ExistMaskTex;

        public static LiveMovieData Parse(string json)
        {
            if (string.IsNullOrEmpty(json)) throw new FormatException("Empty native UVMovie JSON.");
            var data = JsonUtility.FromJson<LiveMovieData>(json);
            data?.Validate();
            return data ?? throw new FormatException("Null native UVMovie JSON.");
        }
        public void Validate()
        {
            var f = FrameInfo;
            if (ImageCount <= 0 || FremePerImage <= 0 || FremePerWidth <= 0 || f == null || f.Size == null
                || f.Count <= 0 || !Finite(f.Fps) || f.Fps <= 0 || !Finite(f.Size.x) || !Finite(f.Size.y)
                || f.Size.x <= 0 || f.Size.y <= 0 || f.Size.x > 1 || f.Size.y > 1
                || !Finite(f.StartOffsetSec) || !Finite(f.EndOffsetSec) || !Finite(f.StartLoopSec) || !Finite(f.EndLoopSec))
                throw new FormatException("Invalid native UVMovie atlas/frame metadata.");
            // Light metadata retains the original movie Count although only manually selected
            // light cells are packed. Capacity belongs to the Standard playback constructor.
            double end = f.EndLoopSec > 0 ? f.EndLoopSec : f.Count / f.Fps;
            if (f.IsLoop && (f.StartLoopSec < 0 || end <= f.StartLoopSec || end > f.Count / f.Fps))
                throw new FormatException("Invalid native UVMovie loop interval.");
        }
        private static bool Finite(double v) => !double.IsNaN(v) && !double.IsInfinity(v);
    }

    // CPU port of October UVMovieController 0x4E0C1E0..0x4E0D380. Borrowed textures are never
    // mutated or destroyed. Library asset leases own lifetime; sampling does not share a playback cursor.
    public sealed class LiveMovie : ILiveMovieFrameSource
    {
        private readonly LiveMovieData data;
        private readonly Texture2D[] textures, masks;
        private readonly Vector2 pixelOffset, scale;
        private readonly float duration, start, end, loopStart, loopEnd, totalLoops;
        private LiveMovieFrame current;
        private int playStartFrame;
        public bool IsLightMode { get; }
        public bool IsLoadAlways { get; }
        public bool IsReady
        {
            get
            {
                for (int i = 0; i < textures.Length; i++)
                    if (textures[i] == null || (HasMask && masks[i] == null)) return false;
                return true;
            }
        }
        public bool HasMask => data.ExistMaskTex;
        public Texture Texture => current.Texture;
        public Texture MaskTexture => current.MaskTexture;
        public Vector2 Offset => current.Offset;
        public Vector2 Scale => current.Scale;
        public int CurrentFrame => current.FrameIndex;
        public int FrameCount => data.FrameInfo.Count;
        public float FramesPerSecond { get; }

        public LiveMovie(LiveMovieData data, Texture2D[] textures, Texture2D[] masks, bool lightMode, bool isLoadAlways)
        {
            this.data = data ?? throw new ArgumentNullException(nameof(data)); data.Validate();
            if (!lightMode && (long)data.ImageCount * data.FremePerImage < data.FrameInfo.Count)
                throw new FormatException("Standard UVMovie frame count exceeds its authored atlas capacity.");
            if (textures == null || textures.Length != data.ImageCount) throw new ArgumentException("Preserve every authored atlas slot.", nameof(textures));
            if (data.ExistMaskTex && (masks == null || masks.Length != data.ImageCount)) throw new ArgumentException("Authored UVMovie masks are missing.", nameof(masks));
            this.textures = (Texture2D[])textures.Clone(); this.masks = masks == null ? null : (Texture2D[])masks.Clone();
            if (!IsReady) throw new ArgumentException("UVMovie atlas or mask texture is not loaded.");
            IsLightMode = lightMode; IsLoadAlways = isLoadAlways;
            // Init_*0x4E0C4BA/0x4E0C998: point textures have no inset; other filters use FIRST
            // atlas half-texel offset + one-texel shrink. Do not inset each cell by an invented margin.
            pixelOffset = textures[0].filterMode == FilterMode.Point ? Vector2.zero
                : new Vector2(1f / (textures[0].width * 2f), 1f / (textures[0].height * 2f));
            scale = new Vector2((float)data.FrameInfo.Size.x, (float)data.FrameInfo.Size.y) - pixelOffset * 2;
            var f = data.FrameInfo;
            FramesPerSecond = (float)f.Fps; duration = (float)(f.Count / f.Fps);
            start = (float)f.StartOffsetSec; end = (float)f.EndOffsetSec;
            loopStart = (float)f.StartLoopSec; loopEnd = f.EndLoopSec > 0 ? (float)f.EndLoopSec : duration;
            totalLoops = (loopEnd - loopStart) * f.LoopCount;
            current = lightMode ? SampleImage(0) : Sample(0, false);
        }

        // Start0x4E0D1E0 uses LiveQualitySettings.IsMonitor, not timeline play mode.
        public static bool SelectLightMode(bool isMonitor, int playConditionValue) => !isMonitor && playConditionValue != 1;
        public void SetPlayStartFrame(int frame) => playStartFrame = frame;
        public void SetTime(float time, bool reverse) { if (!IsLightMode) current = Sample(time, reverse, playStartFrame); }
        public void SetImageNo(int imageNo) { if (IsLightMode) current = SampleImage(imageNo); }

        // UpdateSetTime adds ONLY a positive play-start (converted via authored DOUBLE Fps), then
        // subtracts StartOffsetSec and clamps at zero. GetParamFromTime deliberately does neither.
        public LiveMovieFrame Sample(float time, bool reverse, int playStartFrame = 0)
        {
            RequireFinite(time);
            float playStart = (float)(playStartFrame / data.FrameInfo.Fps);
            if (playStart > 0) time += playStart;
            time = time >= start ? time - start : 0;
            return SampleRawTime(time, reverse);
        }
        public LiveMovieFrame SampleRawTime(float time, bool reverse)
        {
            RequireFinite(time);
            if (!IsReady) return default;
            // Light initialization does not create an animation clock. It is a manual atlas;
            // raw-time consumers receive its first image, never an invented animated light sequence.
            if (IsLightMode) return SampleImage(0);
            // SetupFrameOffset0x4E0CDE0: strict > at loop end; truncation (not round/floor),
            // signed remainder; finite loops continue from loop START after the repeated duration.
            float a = reverse ? duration - loopEnd : loopStart;
            float b = reverse ? duration - loopStart : loopEnd;
            if (!data.FrameInfo.IsLoop) { if (time > duration) time = duration; }
            else if (time > b)
            {
                time -= b;
                if (data.FrameInfo.LoopCount <= 0) time = time % (b - a) + a;
                else time = (time > totalLoops ? time - totalLoops : time % (b - a)) + a;
            }
            float sampleTime = reverse ? duration - time : time;
            int frame = (int)(sampleTime * FramesPerSecond);
            if (frame >= FrameCount) frame = FrameCount - 1;
            if (frame < 0) throw new ArgumentOutOfRangeException(nameof(time), "Native movie sample precedes frame zero.");
            int atlas = frame / data.FremePerImage;
            return Frame(atlas, frame - atlas * data.FremePerImage, frame);
        }
        public LiveMovieFrame SampleImage(int imageNo)
        {
            if (!IsReady) return default;
            // SetupMaterial_Light0x4E0CF60 always samples texture/mask[0]; it does not roll
            // imageNo into a second atlas or clamp the authored UV coordinate.
            return Frame(0, imageNo, imageNo);
        }
        private LiveMovieFrame Frame(int atlas, int cell, int frame)
        {
            var size = data.FrameInfo.Size;
            var offset = new Vector2((cell % data.FremePerWidth) * (float)size.x,
                (cell / data.FremePerWidth) * (float)size.y) + pixelOffset;
            return new LiveMovieFrame(textures[atlas], HasMask ? masks[atlas] : null, offset, scale, frame, atlas);
        }
        public bool IsPlaying(float time)
        {
            // 0x4E0CD20: finite-loop duration test uses totalLoops, not movie duration+loops.
            if (!IsReady || time < 0 || float.IsNaN(time)) return false;
            return data.FrameInfo.IsLoop
                ? data.FrameInfo.LoopCount <= 0 || time <= end + start + totalLoops
                : time <= end + start + duration;
        }
        private static void RequireFinite(float value)
        { if (float.IsNaN(value) || float.IsInfinity(value)) throw new ArgumentOutOfRangeException(nameof(value)); }
    }
}
