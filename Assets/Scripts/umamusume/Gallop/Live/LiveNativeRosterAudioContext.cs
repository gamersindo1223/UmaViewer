using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using CriWareFormats;

namespace Gallop.Live
{
    /// <summary>Explicit native audio setup context. Labels are loaded from the installed
    /// ACF, not a guessed suffix. Shuffle state belongs to the caller/reference, not a
    /// fabricated seed or a random search through installed sound assets.</summary>
    public sealed class LiveNativeRosterAudioContext
    {
        public IReadOnlyList<string> SelectorLabels { get; }
        public IReadOnlyList<int> ShuffledCharacterIds { get; }
        public string Provenance { get; }
        public bool HasShuffle => ShuffledCharacterIds != null;

        LiveNativeRosterAudioContext(IEnumerable<string> labels, IEnumerable<int> shuffled, string provenance)
        {
            SelectorLabels = Array.AsReadOnly(labels.ToArray());
            ShuffledCharacterIds = shuffled == null ? null : Array.AsReadOnly(shuffled.ToArray());
            Provenance = provenance;
        }
        public string SelectorLabel(int songPartValue)
        {
            // October AudioManager.ctor0x491DD50 slot0 empty, positive part values
            // index its six-label array; ACF BGM_Selector supplies these ordered names.
            if (songPartValue < 0 || songPartValue >= SelectorLabels.Count)
                throw new InvalidDataException("Song-part selector is outside the authored BGM_Selector label range.");
            return SelectorLabels[songPartValue];
        }
        public static LiveNativeRosterAudioContext FromAcf(byte[] bytes)
        {
            if (bytes == null || bytes.Length == 0 || bytes.Length > 1024 * 1024)
                throw new ArgumentException("A bounded native ACF is required.", nameof(bytes));
            using (var stream = new MemoryStream(bytes, false))
            {
                var header = new UtfTable(stream, 0);
                var selectors = Subtable(header, stream, bytes.Length, "SelectorTable");
                var strings = Subtable(header, stream, bytes.Length, "StringValueTable");
                var rows = Enumerable.Range(0, checked((int)selectors.Rows))
                    .Where(row => Value<string>(selectors, row, "Name") == "BGM_Selector").ToArray();
                if (rows.Length != 1) throw new InvalidDataException("No unique native BGM_Selector in ACF.");
                int count = Value<ushort>(selectors, rows[0], "NumLabels");
                int first = Value<ushort>(selectors, rows[0], "LabelStartIndex");
                if (count <= 0 || first + count > strings.Rows) throw new InvalidDataException("Invalid ACF selector label range.");
                var labels = new List<string> { string.Empty };
                for (int i = 0; i < count; i++)
                {
                    string label = Value<string>(strings, first + i, "StringValue");
                    if (string.IsNullOrEmpty(label) || labels.Contains(label)) throw new InvalidDataException("Empty/duplicate ACF BGM selector label.");
                    labels.Add(label);
                }
                return new LiveNativeRosterAudioContext(labels, null, "Native ACF SelectorTable.BGM_Selector/StringValueTable");
            }
        }
        public static LiveNativeRosterAudioContext ReadInstalled(string persistentPath)
        {
            if (string.IsNullOrEmpty(persistentPath) || !Path.IsPathRooted(persistentPath))
                throw new ArgumentException("An explicit installed Persistent directory is required.", nameof(persistentPath));
            string path = Path.Combine(Directory.GetParent(persistentPath).FullName, "StreamingAssets", "sound_proj.acf");
            var file = new FileInfo(path);
            if (!file.Exists || file.Length <= 0 || file.Length > 1024 * 1024) throw new InvalidDataException("Required local bounded sound_proj.acf is absent/invalid.");
            return FromAcf(File.ReadAllBytes(path));
        }
        public LiveNativeRosterAudioContext WithShuffledCharacters(IEnumerable<int> ids, string provenance)
        {
            if (ids == null) throw new ArgumentNullException(nameof(ids));
            if (string.IsNullOrWhiteSpace(provenance)) throw new ArgumentException("Explicit shuffle/reference provenance is required.", nameof(provenance));
            int[] copied = ids.ToArray();
            if (copied.Any(id => id <= 0) || copied.Distinct().Count() != copied.Length)
                throw new ArgumentException("Shuffled native character identities must be positive and unique.", nameof(ids));
            return new LiveNativeRosterAudioContext(SelectorLabels, copied, Provenance + "; " + provenance);
        }
        public LiveNativeRosterAudioContext WithNativeShuffle(IReadOnlyList<int> rawCharacterIds, Func<int, int, int> range)
        {
            if (rawCharacterIds == null) throw new ArgumentNullException(nameof(rawCharacterIds));
            if (range == null) throw new ArgumentNullException(nameof(range));
            int[] ids = rawCharacterIds.ToArray();
            // GetCharacterDataListShuffle(false)0x3751810 -> generic0xAC9870..AC9940:
            // full raw dictionary values, reverse Fisher-Yates, native Random.Range(0,n).
            // No local-asset filter, current-date filter, ID sorting or synthetic seed.
            for (int n = ids.Length; n > 1;)
            {
                int pick = range(0, n);
                if (pick < 0 || pick >= n) throw new ArgumentOutOfRangeException(nameof(range), "Native Range result is outside [0,n).");
                --n;
                int value = ids[pick]; ids[pick] = ids[n]; ids[n] = value;
            }
            return WithShuffledCharacters(ids, "Native raw master dictionary-order Fisher-Yates/Range context");
        }
        internal static T Value<T>(UtfTable table, int row, string name) => LiveNativeRosterSoundBank.Value<T>(table, row, name);
        static UtfTable Subtable(UtfTable header, Stream stream, int length, string name)
        {
            var data = Value<VLData>(header, 0, name);
            if (data.Size == 0 || (long)data.Offset + data.Size > length) throw new InvalidDataException("Invalid ACF " + name);
            return new UtfTable(stream, data.Offset);
        }
    }
}
