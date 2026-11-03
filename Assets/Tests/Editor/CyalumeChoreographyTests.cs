using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using Gallop.Live.Cyalume;
using NUnit.Framework;

public class CyalumeChoreographyTests
{
    private const string Header = "time,move_type,bpm,color_pattern,color1,color2,color3,color4,color5,width1,width2,width3,width4,width5\n";

    private static string Row(string time, string move = "Oioi", string bpm = "180", string pattern = "Random2",
        string color = "Pink01", string width = "")
    {
        return string.Join(",", new[] { time, move, bpm, pattern, color, "Blue01", "", "", "", width, "", "", "", "" }) + "\n";
    }

    private static CyalumeChoreography Parse(string records)
    {
        Assert.That(CyalumeChoreography.TryParse(Header + records, out var data, out string error), Is.True, error);
        return data;
    }

    [TestCase(null)]
    [TestCase("")]
    [TestCase(" \r\n")]
    public void AbsentCsvDoesNotCreateFallback(string csv)
    {
        Assert.That(CyalumeChoreography.TryParse(csv, out var data, out _), Is.False);
        Assert.That(data, Is.Null);
        Assert.That(new CyalumeChoreographyPlayback(data).TrySample(1f, 16, out _), Is.False);
    }

    [Test]
    public void NamedReorderedQuotedHeaderUsesInvariantCultureAndMilliseconds()
    {
        var previous = CultureInfo.CurrentCulture;
        try
        {
            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("fr-FR");
            string csv = "\uFEFF\"BPM\",\"move_type\",time,color_pattern,color1,color2,color3,color4,color5,width1,width2,width3,width4,width5,note\r\n"
                + "\"165.5\",Oioi,1250,Random2,Pink01,Blue01,,,,0.25,,,,,\"comma, quote \"\" and\nnewline\"\r\n";
            Assert.That(CyalumeChoreography.TryParse(csv, out var data, out string error), Is.True, error);
            Assert.That(data.Rows[0].StartTime, Is.EqualTo(1.25f));
            Assert.That(data.Rows[0].PlaySpeed, Is.EqualTo(165.5f / 180f));
        }
        finally { CultureInfo.CurrentCulture = previous; }
    }

    [Test]
    public void InvalidHeadersOrQuotesDoNotSilentlyUseColumnOrdinals()
    {
        Assert.That(CyalumeChoreography.TryParse(Header.Replace("bpm", "missing") + Row("0"), out _, out _), Is.False);
        Assert.That(CyalumeChoreography.TryParse(Header.Replace("bpm", "time") + Row("0"), out _, out _), Is.False);
        Assert.That(CyalumeChoreography.TryParse(Header + "\"unterminated", out _, out _), Is.False);
    }

    [TestCase("NaN")]
    [TestCase("Infinity")]
    [TestCase("-Infinity")]
    [TestCase("1e100")]
    public void NonFiniteNumbersAreRejected(string value)
    {
        Assert.That(CyalumeChoreography.TryParse(Header + Row("0", bpm: value), out _, out _), Is.False);
        Assert.That(CyalumeChoreography.TryParse(Header + Row("0", width: value), out _, out _), Is.False);
    }

    [Test]
    public void TimeMustBeIntegerMillisecondsAndOrdered()
    {
        Assert.That(CyalumeChoreography.TryParse(Header + Row("0.5"), out _, out _), Is.False);
        Assert.That(CyalumeChoreography.TryParse(Header + Row("100") + Row("0"), out _, out _), Is.False);
        var data = Parse(Row("0") + Row("0", bpm: "90"));
        Assert.That(data.FindRow(0f), Is.EqualTo(1));
        Assert.That(data.FindRow(-1f), Is.EqualTo(-1));
    }

    [Test]
    public void PatternIdentityIgnoresTimeAndBpmButIncludesMovementAndWidths()
    {
        var data = Parse(Row("0") + Row("10", bpm: "165") + Row("20", move: "Lala")
            + Row("30", width: "0.5") + Row("40"));
        Assert.That(data.HasReliablePatternIds, Is.True);
        Assert.That(data.PatternCount, Is.EqualTo(3));
        Assert.That(data.Rows[0].PatternId, Is.EqualTo(0));
        Assert.That(data.Rows[1].PatternId, Is.EqualTo(0));
        Assert.That(data.Rows[2].PatternId, Is.EqualTo(1));
        Assert.That(data.Rows[3].PatternId, Is.EqualTo(2));
        Assert.That(data.Rows[4].PatternId, Is.EqualTo(0));
    }

    [Test]
    public void AuthoredM1083CsvResolvesPatternsAndAnimatesWithNonReadableMesh()
    {
        // Runtime TextAsset: live/musicscores/m1083/m1083_cyalume, supplied by the integration capture.
        string csv = Header
            + "0,Oioi,0,Random2,Pink01,Blue01,Green01,,,,,,,\n"
            + "1,Oioi,165,Random2,Pink01,Blue01,Green01,,,,,,,\n"
            + "39150,Oioi,160,Random2,Pink01,Blue01,Green01,,,,,,,\n"
            + "56500,Lala,165,Random2,Pink01,Blue01,Green01,,,,,,,\n"
            + "86767,Oioi,165,Random2,Pink01,Blue01,Green01,,,,,,,\n"
            + "114450,Lala,165,Random2,Pink01,Blue01,Green01,,,,,,,\n";
        var assets = new Dictionary<string, string> { { "live/musicscores/m1083/m1083_cyalume", csv } };
        Assert.That(CyalumeChoreography.TryResolveResource(assets,
            "Live/MusicScores/m1083/m1083_cyalume", out string resolved), Is.True);
        Assert.That(CyalumeChoreography.TryParse(resolved, out var data, out string error), Is.True, error);
        Assert.That(data.Rows.Count, Is.EqualTo(6));
        Assert.That(data.HasReliablePatternIds, Is.True);
        Assert.That(data.UsesTextureColors, Is.True);
        Assert.That(data.PatternCount, Is.EqualTo(2));
        Assert.That(CyalumeChoreography.IsAtlasCompatible(16, 1024, true, false,
            float.PositiveInfinity, float.NegativeInfinity, 1f), Is.True);

        var player = new CyalumeChoreographyPlayback(data);
        int[] ids = { 0, 0, 0, 1, 0, 1 };
        float[] times = { 0f, 0.001f, 39.15f, 56.5f, 86.767f, 114.45f };
        float[] bpms = { 0f, 165f, 160f, 165f, 165f, 165f };
        int[] advancedFrames = { 0, 11, 10, 11, 11, 11 };
        for (int i = 0; i < data.Rows.Count; i++)
        {
            Assert.That(data.Rows[i].PatternId, Is.EqualTo(ids[i]), "pattern at row " + i);
            Assert.That(data.Rows[i].ColorCount, Is.EqualTo(2));
            Assert.That(data.Rows[i].StartTime, Is.EqualTo(times[i]));
            Assert.That(data.Rows[i].PlaySpeed, Is.EqualTo(bpms[i] / 180f));
            Assert.That(player.TrySample(times[i], 16, out var transition), Is.True);
            Assert.That(transition.RowIndex, Is.EqualTo(i));
            Assert.That(transition.PatternRowIndex, Is.EqualTo(i));
            Assert.That(transition.Frame, Is.Zero);
            float elapsed = i == 0 ? 0.0005f : 0.5f;
            Assert.That(player.TrySample(times[i] + elapsed, 16, out var advanced), Is.True);
            Assert.That(advanced.RowIndex, Is.EqualTo(i));
            Assert.That(advanced.Frame, Is.EqualTo(advancedFrames[i]), "frame at row " + i);
            Assert.That(advanced.OffsetY, Is.EqualTo(1f - advancedFrames[i] / 16f));
        }
    }

    [Test]
    public void UnresolvedColorAliasesDisableBindingInsteadOfInventingPalette()
    {
        var data = Parse(Row("0") + Row("10", color: "UnknownColor"));
        Assert.That(data.HasReliablePatternIds, Is.False);
        Assert.That(data.Rows[1].PlaySpeed, Is.EqualTo(1f));
    }

    [Test]
    public void PatternIdsClampToNativeMaximum()
    {
        var csv = new StringBuilder();
        for (int i = 0; i < CyalumeChoreography.MaxPatterns + 2; i++)
            csv.Append(Row(i.ToString(CultureInfo.InvariantCulture), width: i.ToString(CultureInfo.InvariantCulture)));
        var data = Parse(csv.ToString());
        Assert.That(data.HasReliablePatternIds, Is.True);
        Assert.That(data.PatternCount, Is.EqualTo(CyalumeChoreography.MaxPatterns));
        Assert.That(data.Rows[data.Rows.Count - 1].PatternId, Is.EqualTo(CyalumeChoreography.MaxPatterns - 1));
    }

    [Test]
    public void ZeroBpmIsStationaryAndNonDefaultBpmControlsRate()
    {
        var player = new CyalumeChoreographyPlayback(Parse(Row("0", bpm: "0") + Row("1000", bpm: "90")));
        Assert.That(player.TrySample(0f, 16, out _), Is.True);
        Assert.That(player.TrySample(0.5f, 16, out var stopped), Is.True);
        Assert.That(stopped.Frame, Is.Zero);
        Assert.That(player.TrySample(1f, 16, out _), Is.True);
        Assert.That(player.TrySample(1.25f, 16, out var slow), Is.True);
        Assert.That(slow.Frame, Is.EqualTo(3));
    }

    [Test]
    public void ForwardPhaseIsAnchoredAtObservedRowTransitionNotStartTime()
    {
        var player = new CyalumeChoreographyPlayback(Parse(Row("0") + Row("1000")));
        player.TrySample(0f, 16, out _);
        player.TrySample(0.25f, 16, out var before);
        Assert.That(before.Frame, Is.EqualTo(6));
        player.TrySample(1.25f, 16, out var transition);
        Assert.That(transition.Frame, Is.Zero);
        player.TrySample(1.5f, 16, out var after);
        Assert.That(after.Frame, Is.EqualTo(6));
        player.TrySample(1.5f, 16, out var repeated);
        Assert.That(repeated.Frame, Is.EqualTo(after.Frame));
        Assert.That(after.OffsetY, Is.EqualTo(1f - 6f / 16f));
    }

    [Test]
    public void BackwardsTimeResetsPhaseAndNegativeTimeDoesNotAnimate()
    {
        var player = new CyalumeChoreographyPlayback(Parse(Row("0")));
        player.TrySample(0f, 16, out _);
        player.TrySample(0.5f, 16, out _);
        player.TrySample(0.25f, 16, out var reset);
        Assert.That(reset.Frame, Is.Zero);
        Assert.That(player.TrySample(-0.1f, 16, out _), Is.False);
        player.TrySample(0.25f, 16, out var restarted);
        Assert.That(restarted.Frame, Is.Zero);
    }

    [Test]
    public void StopAndPauseRetainPatternAndUseNativePreviousRowTiming()
    {
        var player = new CyalumeChoreographyPlayback(Parse(Row("0", bpm: "90")
            + Row("500", move: "Pause", bpm: "0") + Row("1000", move: "Stop", bpm: "0")));
        player.TrySample(0f, 16, out _);
        player.TrySample(0.75f, 16, out var paused);
        Assert.That(paused.Frame, Is.EqualTo(6));
        Assert.That(paused.PatternRowIndex, Is.Zero);
        player.TrySample(0.9f, 16, out var stillPaused);
        Assert.That(stillPaused.Frame, Is.EqualTo(6));
        player.TrySample(1.5f, 16, out var stopped);
        Assert.That(stopped.Frame, Is.Zero);
        Assert.That(stopped.PatternRowIndex, Is.Zero);
        player.Reset();
        player.TrySample(0.75f, 16, out var directSeek);
        Assert.That(directSeek.Frame, Is.EqualTo(6));
        Assert.That(directSeek.PatternRowIndex, Is.EqualTo(-1));
    }

    [Test]
    public void PauseUsesItsOwnSpeedWhenPreviousSpeedIsNotPositive()
    {
        var player = new CyalumeChoreographyPlayback(Parse(Row("0", bpm: "0") + Row("500", move: "Pause", bpm: "90")));
        player.TrySample(0.75f, 16, out var paused);
        Assert.That(paused.Frame, Is.EqualTo(6));
        var firstPause = new CyalumeChoreographyPlayback(Parse(Row("0", move: "Pause")));
        firstPause.TrySample(1f, 16, out var first);
        Assert.That(first.Frame, Is.Zero);
    }

    [TestCase(8, 3)]
    [TestCase(16, 6)]
    [TestCase(32, 12)]
    public void FrameCalculationUsesAuthoredN(int frames, int expected)
    {
        Assert.That(CyalumeChoreographyPlayback.TryCalculateFrame(0.25f, 1f, frames, out int frame), Is.True);
        Assert.That(frame, Is.EqualTo(expected));
    }

    [Test]
    public void InvalidNAndNonFiniteClockCannotProduceOffsets()
    {
        Assert.That(CyalumeChoreographyPlayback.TryCalculateFrame(1f, 1f, 0, out _), Is.False);
        Assert.That(CyalumeChoreographyPlayback.TryCalculateFrame(1f, 1f, -1, out _), Is.False);
        Assert.That(CyalumeChoreographyPlayback.TryCalculateFrame(float.NaN, 1f, 16, out _), Is.False);
        Assert.That(CyalumeChoreographyPlayback.TryCalculateFrame(float.MaxValue, 1f, 16, out _), Is.False);
        Assert.That(CyalumeChoreographyPlayback.TryCalculateFrame(-0.25f, 1f, 16, out int negative), Is.True);
        Assert.That(negative, Is.Zero);
        Assert.That(CyalumeChoreographyPlayback.TryCalculateFrame(0.25f, -1f, 16, out int reverse), Is.True);
        Assert.That(reverse, Is.Zero);
    }

    [Test]
    public void AtlasValidationRejectsMismatchedNWithoutChangingUvScale()
    {
        Assert.That(CyalumeChoreography.IsAtlasCompatible(16, 1024, 0.9375f, 1f, 1f), Is.True);
        Assert.That(CyalumeChoreography.IsAtlasCompatible(32, 1024, 0.9375f, 1f, 1f), Is.False);
        Assert.That(CyalumeChoreography.IsAtlasCompatible(0, 1024, 0.9375f, 1f, 1f), Is.False);
        Assert.That(CyalumeChoreography.IsAtlasCompatible(16, 1023, 0.9375f, 1f, 1f), Is.False);
        Assert.That(CyalumeChoreography.IsAtlasCompatible(16, 1024, 0f, 1f, 0.0625f), Is.True);
    }

    [Test]
    public void NonReadableMeshUsesDeclaredUvChannelWithoutInventingUvValues()
    {
        Assert.That(CyalumeChoreography.IsAtlasCompatible(16, 1024, true, false,
            float.PositiveInfinity, float.NegativeInfinity, 1f), Is.True);
        Assert.That(CyalumeChoreography.IsAtlasCompatible(16, 1024, false, false, 0f, 0f, 1f), Is.False);
        Assert.That(CyalumeChoreography.IsAtlasCompatible(0, 1024, true, false, 0f, 0f, 1f), Is.False);
        Assert.That(CyalumeChoreography.IsAtlasCompatible(16, 1023, true, false, 0f, 0f, 1f), Is.False);
        Assert.That(CyalumeChoreography.IsAtlasCompatible(16, 1024, true, true,
            float.PositiveInfinity, float.NegativeInfinity, 1f), Is.False);
    }

    [Test]
    public void ResourceResolutionIsCaseInsensitiveAndNeverSubstitutesAnotherSong()
    {
        var assets = new Dictionary<string, int> { { "live/musicscores/m2000/m2000_cyalume", 7 } };
        Assert.That(CyalumeChoreography.TryResolveResource(assets, "Live/MusicScores/m2000/m2000_cyalume", out int found), Is.True);
        Assert.That(found, Is.EqualTo(7));
        Assert.That(CyalumeChoreography.TryResolveResource(assets, "live/musicscores/m3000/m3000_cyalume", out _), Is.False);
        assets.Add("Live/MusicScores/m2000/m2000_cyalume", 8);
        Assert.That(CyalumeChoreography.TryResolveResource(assets, "live/musicscores/m2000/m2000_cyalume", out _), Is.False);
    }
}
