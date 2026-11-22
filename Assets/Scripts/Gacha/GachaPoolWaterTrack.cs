using System;
using System.Collections.Generic;
using Gallop;
using Gallop.CutIn.Cutt;
using UnityEngine;

// October TimelineBackGroundData.AlterUpdatePoolWater 0x5008E70. This owns only
// timeline scalar uploads; the replay session owns water rendering and cameras.
public sealed class GachaPoolWaterTrack
{
    readonly PoolWater[] waters;
    readonly Baseline[] initial;

    readonly struct Channel
    {
        public readonly int Index;
        public readonly Func<TimelineKeyBackGroundData, KeyFloat> Field;
        public readonly Action<PoolWater, float> Upload;

        public Channel(int index, Func<TimelineKeyBackGroundData, KeyFloat> field,
            Action<PoolWater, float> upload)
        {
            Index = index;
            Field = field;
            Upload = upload;
        }
    }

    // Native enum: artifacts/dump.cs:1170129-1170134. Upload order comes from
    // 0x5008E70, not the enum order: wave scale (16) precedes distance fade (13-15).
    static readonly Channel[] Channels =
    {
        new Channel(11, key => key?.PoolWaterClipPlaneOffset, (water, value) => water.clipPlaneOffset = value),
        new Channel(12, key => key?.PoolWaterPlaneOffsetY, (water, value) => water.waterPlaneOffsetY = value),
        new Channel(16, key => key?.PoolWaterWaveScale, (water, value) => water.waveScale = value),
        new Channel(13, key => key?.PoolWaterDistanceFadeByNear, (water, value) => water.distanceFadeByNear = value),
        new Channel(14, key => key?.PoolWaterDistanceFadeByFar, (water, value) => water.distanceFadeByFar = value),
        new Channel(15, key => key?.PoolWaterDistanceFadeByAlpha, (water, value) => water.distanceFadeByAlpha = value)
    };

    readonly struct Baseline
    {
        readonly float clip, planeY, wave, near, far, alpha;

        public Baseline(PoolWater water)
        {
            clip = water.clipPlaneOffset;
            planeY = water.waterPlaneOffsetY;
            wave = water.waveScale;
            near = water.distanceFadeByNear;
            far = water.distanceFadeByFar;
            alpha = water.distanceFadeByAlpha;
        }

        public void Restore(PoolWater water)
        {
            water.clipPlaneOffset = clip;
            water.waterPlaneOffsetY = planeY;
            water.waveScale = wave;
            water.distanceFadeByNear = near;
            water.distanceFadeByFar = far;
            water.distanceFadeByAlpha = alpha;
        }
    }

    public GachaPoolWaterTrack(GameObject root)
    {
        if (root == null) throw new ArgumentNullException(nameof(root));
        waters = root.GetComponentsInChildren<PoolWater>(true);
        initial = new Baseline[waters.Length];
        for (int i = 0; i < waters.Length; i++) initial[i] = new Baseline(waters[i]);
    }

    public void Evaluate(IReadOnlyList<TimelineKeyBackGroundData> keys, float time)
    {
        if (waters.Length == 0) return;
        int frame = GachaTimelineMath.Frame(time);
        int index = GachaTimelineMath.Find(keys, frame);
        // AlterUpdate 0x500A280 does not dispatch water commands before a current key.
        if (index < 0) return;
        foreach (var channel in Channels)
        {
            // Same native sparse scalar pair / destination parameter / curTime=0
            // calculation as mirrors. Keep original key identities and global index;
            // filtering invalid keys would incorrectly turn gaps into direct uploads.
            if (!GachaMirrorTrack.TrySampleFloat(keys, index, channel.Index, frame,
                channel.Field, out float value)) continue;
            foreach (var water in waters)
                if (water != null) channel.Upload(water, value);
            // Commit each native channel before sampling the next, rather than
            // discarding an already-applied prefix if a later command is unsupported.
        }
    }

    // Viewer lifecycle restoration, not a timeline command or renderer reset.
    // Invalid scalar gaps retain actual uploads; a destination-only seek cannot
    // invent unsampled history. Reset restores each component's authored baseline.
    public void Reset()
    {
        for (int i = 0; i < waters.Length; i++)
            if (waters[i] != null) initial[i].Restore(waters[i]);
    }
}
