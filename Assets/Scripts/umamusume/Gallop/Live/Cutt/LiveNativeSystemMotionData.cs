using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using UnityEngine;

namespace Gallop.Live.Cutt
{
    public sealed class LiveNativeMotionSet
    {
        public int Id, BodyMotionType, BodyMotionPathSegment, BodyMotionPlayType, Cheek, EyeDefault, TailMotionType;
        public string BodyMotion, FaceType, EarMotion, TailMotion;
    }
    public sealed class LiveNativeSystemText
    {
        public int CharacterId, VoiceId, MotionSet, MotionSecondSet, MotionSecondStart;
    }
    // Read-only exact native tables. Connection ownership remains with the caller.
    public sealed class LiveNativeMotionMaster
    {
        readonly IDbConnection connection;
        readonly Dictionary<int, LiveNativeMotionSet> sets = new Dictionary<int, LiveNativeMotionSet>();
        readonly Dictionary<(int, int), LiveNativeSystemText> texts = new Dictionary<(int, int), LiveNativeSystemText>();
        public LiveNativeMotionMaster(IDbConnection connection)
        {
            if (connection == null || connection.State != ConnectionState.Open)
                throw new ArgumentException("An open read-only native master connection is required.", nameof(connection));
            this.connection = connection;
        }
        public LiveNativeMotionSet MotionSet(int id)
        {
            if (sets.TryGetValue(id, out var value)) return value;
            using (var command = connection.CreateCommand())
            {
                command.CommandText = "SELECT id,body_motion,body_motion_type,body_motion_path_segment,body_motion_play_type,face_type,cheek,eye_default,ear_motion,tail_motion,tail_motion_type FROM chara_motion_set WHERE id=@id";
                Add(command, "@id", id);
                using (var reader = command.ExecuteReader())
                {
                    if (!reader.Read()) return null;
                    value = new LiveNativeMotionSet { Id = Int(reader, 0), BodyMotion = Text(reader, 1), BodyMotionType = Int(reader, 2),
                        BodyMotionPathSegment = Int(reader, 3), BodyMotionPlayType = Int(reader, 4), FaceType = Text(reader, 5),
                        Cheek = Int(reader, 6), EyeDefault = Int(reader, 7), EarMotion = Text(reader, 8), TailMotion = Text(reader, 9), TailMotionType = Int(reader, 10) };
                    if (reader.Read()) throw new InvalidOperationException("Duplicate native chara_motion_set id " + id);
                }
            }
            sets.Add(id, value); return value;
        }
        public LiveNativeSystemText SystemText(int character, int voice)
        {
            var key = (character, voice); if (texts.TryGetValue(key, out var value)) return value;
            using (var command = connection.CreateCommand())
            {
                command.CommandText = "SELECT character_id,voice_id,motion_set,motion_second_set,motion_second_start FROM character_system_text WHERE character_id=@chara AND voice_id=@voice";
                Add(command, "@chara", character); Add(command, "@voice", voice);
                using (var reader = command.ExecuteReader())
                {
                    if (!reader.Read()) return null;
                    value = new LiveNativeSystemText { CharacterId = Int(reader, 0), VoiceId = Int(reader, 1), MotionSet = Int(reader, 2),
                        MotionSecondSet = Int(reader, 3), MotionSecondStart = Int(reader, 4) };
                    if (reader.Read()) throw new InvalidOperationException("Duplicate native character_system_text row.");
                }
            }
            texts.Add(key, value); return value;
        }
        static int Int(IDataRecord row, int column) => Convert.ToInt32(row.GetValue(column), CultureInfo.InvariantCulture);
        static string Text(IDataRecord row, int column) => row.IsDBNull(column) ? string.Empty : Convert.ToString(row.GetValue(column), CultureInfo.InvariantCulture);
        static void Add(IDbCommand command, string name, int value)
        { var parameter = command.CreateParameter(); parameter.ParameterName = name; parameter.Value = value; command.Parameters.Add(parameter); }
    }

    public static class LiveNativeSystemMotionPaths
    {
        // SimpleModelController.GetBodyMotionName0x352BED0, helpers0x3530160/0x3530880.
        // Personality1 and Common3 intentionally share Type00; no personality guess.
        public static IReadOnlyList<string> Body(LiveNativeMotionSet set, int characterId)
        {
            if (set == null) throw new ArgumentNullException(nameof(set));
            string name = set.BodyMotion ?? throw new InvalidOperationException("Native motion-set body name is null.");
            bool mirror = name.Contains("_mirror");
            name = name.Replace("_mirror", string.Empty);
            if (set.BodyMotionPlayType == 3)
                return new[] { "3d/Motion/Event/Body/Type00/Plus/anm_eve_type00_" + set.BodyMotion }; //0x338E130/literal3522; Add keeps the authored name unchanged.
            string[] suffixes;
            switch (set.BodyMotionPlayType)
            {
                case 1: suffixes = new[] { string.Empty }; break;
                case 2: suffixes = new[] { "_S", "_loop", "_E" }; break;
                case 4: suffixes = new[] { "_loop" }; break;
                default: return Array.Empty<string>();
            }
            var result = new List<string>();
            foreach (var suffix in suffixes)
            {
                string path;
                if (set.BodyMotionType == 2)
                    path = string.Format(CultureInfo.InvariantCulture, "3d/Motion/Event/Body/Chara/chr{0:D4}_00/anm_eve_chr{0:D4}_00_{1}{2}", characterId, name, suffix);
                else if (set.BodyMotionType == 1 || set.BodyMotionType == 3)
                {
                    string directory, prefix;
                    if (set.BodyMotionPathSegment == 1) { directory = "3d/Motion/Event/Body/Type00/"; prefix = "anm_eve_type"; }
                    else if (set.BodyMotionPathSegment == 2) { directory = "3d/Motion/TrainingMenu/Body/Type00/"; prefix = "anm_trm_type"; }
                    else { directory = string.Empty; prefix = string.Empty; }
                    path = directory + prefix + "00_" + name + suffix;
                }
                else return Array.Empty<string>();
                result.Add(path + (mirror ? "_mirror" : string.Empty));
            }
            // Unique body motion adds an authored pose clip after the normal state slots.
            if (set.BodyMotionType == 2)
                result.Add(string.Format(CultureInfo.InvariantCulture, "3d/Motion/Event/Body/Chara/chr{0:D4}_00/anm_eve_chr{0:D4}_00_{1}_pose{2}", characterId, name, mirror ? "_mirror" : string.Empty));
            return result;
        }
    }
}
