using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;

/// <summary>Decoded native sound-controller behavior, not per-song authored data.</summary>
public static class GachaAudioNative
{
    // RaceSkillCutInHelper.OnPlayEnvSound/StopEnv 0x4713540/0x47173B0 and
    // CutInSoundController.PlayBgm/CleanupBgm 0x4802B30/0x48020D0 pass 0.5 seconds
    // to AudioManager.Stop. The authored _stopFadeDurationMilliseconds applies to SE only.
    public const int DefaultStopMilliseconds = 500;
}

/// <summary>Prepared once per cut. CueId is the authored CRI identifier, never a filename suffix.</summary>
public sealed class GachaVoiceCue
{
    public int LotteryId, SystemTextId, CueId;
    public string SheetName;
}

public static class GachaVoiceResolver
{
    private sealed class Candidate
    {
        public int Weight, Priority, Gender;
        public GachaVoiceCue Cue;
    }

    /// <summary>
    /// Local read-only master lookup. No user/account state, gallery unlocking, network, or gacha draw.
    /// A randomized audio alternative (if authored) is selected ONCE during preparation, not on seek.
    /// </summary>
    public static GachaVoiceCue Resolve(IDbConnection connection, int cardId, int charaId,
        Func<int, int> next = null)
    {
        if (connection == null || connection.State != ConnectionState.Open)
            throw new InvalidOperationException("an open local master database is required for gacha voice");
        if (cardId <= 0 || charaId <= 0) throw new ArgumentOutOfRangeException(nameof(cardId));
        var candidates = new List<Candidate>();
        // GachaCutInHelper.OnPlayVoiceGacha 0x4704690 takes the CONTEXT chara/card, not VoiceData
        // chara/skill. 0x44B34B0 -> 0x44B1500 -> 0x3412510 supplies trigger=8000, rarity/param1=0.
        // 0x3412650 concatenates common/chara rows; 0x341B190 keeps card_id==0 || card_id==card.
        // Native query 0x3416270 / resource string: character_id=? AND voice_id=sys_text_id.
        using (IDbCommand command = connection.CreateCommand())
        {
            command.CommandText = @"SELECT l.id, l.per, l.priority, l.sys_text_id,
                    t.cue_sheet, t.cue_id, t.gender
                FROM character_system_lottery l
                LEFT JOIN character_system_text t ON t.character_id=@chara AND t.voice_id=l.sys_text_id
                WHERE l.trigger=8000 AND l.chara_id IN (0,@chara) AND l.card_id IN (0,@card)
                ORDER BY CASE WHEN l.chara_id=0 THEN 0 ELSE 1 END, l.id";
            Add(command, "@chara", charaId); Add(command, "@card", cardId);
            using (IDataReader reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    candidates.Add(new Candidate
                    {
                        Weight = Convert.ToInt32(reader[1], CultureInfo.InvariantCulture),
                        Priority = Convert.ToInt32(reader[2], CultureInfo.InvariantCulture),
                        // No account's trainer gender is read. Never arbitrarily select a gendered line.
                        Gender = reader.IsDBNull(6) ? 0 : Convert.ToInt32(reader[6], CultureInfo.InvariantCulture),
                        Cue = new GachaVoiceCue
                        {
                            LotteryId = Convert.ToInt32(reader[0], CultureInfo.InvariantCulture),
                            SystemTextId = Convert.ToInt32(reader[3], CultureInfo.InvariantCulture),
                            SheetName = reader.IsDBNull(4) ? null : Convert.ToString(reader[4], CultureInfo.InvariantCulture),
                            CueId = reader.IsDBNull(5) ? -1 : Convert.ToInt32(reader[5], CultureInfo.InvariantCulture)
                        }
                    });
                }
            }
        }
        if (candidates.Count == 0)
            throw new InvalidOperationException($"no native trigger-8000 voice row for card {cardId}, chara {charaId}");
        // 0x3413660: maximum priority starts at zero (0x341B150/170), then weighted 'per'.
        int priority = 0;
        foreach (var row in candidates) priority = Math.Max(priority, row.Priority);
        int total = 0;
        foreach (var row in candidates)
        {
            if (row.Priority != priority) continue;
            if (row.Weight < 0) throw new InvalidOperationException("negative native voice weight");
            if (row.Gender != 0) throw new NotSupportedException("native gacha voice requires trainer-gender context; no account is consulted");
            total = checked(total + row.Weight);
        }
        if (total == 0) throw new InvalidOperationException("native gacha voice has no positive eligible weight");
        int roll = next == null ? new Random().Next(total) : next(total);
        if (roll < 0 || roll >= total) throw new ArgumentOutOfRangeException(nameof(next));
        foreach (var row in candidates)
        {
            if (row.Priority != priority) continue;
            roll -= row.Weight;
            if (roll >= 0) continue;
            if (string.IsNullOrEmpty(row.Cue.SheetName) || row.Cue.CueId < 0)
                throw new InvalidOperationException($"character_system_text({charaId}, {row.Cue.SystemTextId}) missing/unplayable; no replacement voice");
            return row.Cue;
        }
        throw new InvalidOperationException("invalid native voice selection");
    }

    private static void Add(IDbCommand command, string name, int value)
    {
        IDbDataParameter parameter = command.CreateParameter();
        parameter.ParameterName = name; parameter.Value = value;
        command.Parameters.Add(parameter);
    }
}

/// <summary>Cut-in fades use Cute.Cri.FadeCurve, NOT CriAtomEx.CurveType or camera interpolation.</summary>
public sealed class GachaAudioFade
{
    public float From { get; private set; }
    public float Target { get; private set; }
    public double Start { get; private set; }
    public double Duration { get; private set; }
    public int Curve { get; private set; }

    public GachaAudioFade(float initial) { From = Target = initial; }
    public static bool Supports(int curve) => curve >= 0 && curve <= 6;

    public void Set(float target, double time, int milliseconds, int curve)
    {
        if (!Supports(curve) || milliseconds < 0) throw new ArgumentOutOfRangeException(nameof(curve));
        From = Evaluate(time); Target = target; Start = time; Duration = milliseconds / 1000d; Curve = curve;
    }
    public float Evaluate(double time)
    {
        if (Duration <= 0 || time >= Start + Duration) return Target;
        if (time <= Start) return From;
        return Sample(From, Target, (float)((time - Start) / Duration), Curve);
    }

    public static float Sample(float from, float to, float t, int curve)
    {
        if (!Supports(curve)) throw new ArgumentOutOfRangeException(nameof(curve));
        t = Math.Max(0f, Math.Min(1f, t));
        float u = 1f - t, weight;
        // TimelineKeySoundData.cctor 0x48D2980 maps 0..6 directly to Cute.Cri.FadeCurve.
        // AudioFader.GetFadeCurveFunc 0x846EE0; lambda native RVAs below (some absent in Hex-Rays,
        // decoded directly from GameAssembly_rebased_fresh.dll instructions).
        switch (curve)
        {
            case 0: weight = t; break;                         // 0x853970 Linear
            case 1: weight = t * t * t; break;                 // 0x853760 EaseInCubic
            case 2: weight = 1f - u * u * u; break;            // 0x853780 EaseOutCubic
            case 3: weight = t < .5f ? 4f * t * t * t : 1f - 4f * u * u * u; break; // 0x8537B0
            case 4: weight = Expo(t - 1f); break;             // 0x853820
            case 5: weight = 1f - Expo(-t); break;             // 0x853870
            default: weight = t < .5f ? Expo(t + t - 1f) * .5f : 1f - Expo(1f - t - t) * .5f; break; // 0x8538C0
        }
        return from + (to - from) * weight;
    }
    // 0x846E50: x <= -1 => 0; otherwise pow(2,10*x). Double constants at 0x185C55C18/0x185C66C78.
    private static float Expo(float x) => x <= -1f ? 0f : (float)Math.Pow(2d, 10d * x);
}
