using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;

namespace Gallop.Live.Cutt
{
    // Native LiveSettings.CreateDressDataExtension0x4D62CB0 reads CSV integer columns
    //0(record id, parsed but unused),1(dress id),2(Hand); last duplicate dress wins.
    public sealed class LiveNativeDressDataExtension
    {
        readonly Dictionary<int, int> hands;
        LiveNativeDressDataExtension(Dictionary<int, int> values) { hands = values; }
        public int? Hand(int dressId) => hands.TryGetValue(dressId, out int value) ? value : (int?)null;
        public static LiveNativeDressDataExtension Parse(string text)
        {
            if (text == null) throw new ArgumentNullException(nameof(text));
            var values = new Dictionary<int, int>();
            using (var reader = new StringReader(text))
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    var columns = Columns(line);
                    if (columns.Count < 3 || !int.TryParse(columns[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out _)
                        || !int.TryParse(columns[1], NumberStyles.Integer, CultureInfo.InvariantCulture, out int dress)
                        || !int.TryParse(columns[2], NumberStyles.Integer, CultureInfo.InvariantCulture, out int hand)) continue;
                    // Director.DressDataExtension.HandType metadata: None0, Moesode1.
                    if (hand == 0 || hand == 1) values[dress] = hand;
                }
            }
            return new LiveNativeDressDataExtension(values);
        }
        static List<string> Columns(string line)
        {
            var values = new List<string>(); var value = new System.Text.StringBuilder(); bool quoted = false;
            for (int i = 0; i < line.Length; i++)
            {
                char c = line[i];
                if (c == '"')
                {
                    if (quoted && i + 1 < line.Length && line[i + 1] == '"') { value.Append(c); i++; }
                    else quoted = !quoted;
                }
                else if (c == ',' && !quoted) { values.Add(value.ToString()); value.Clear(); }
                else value.Append(c);
            }
            values.Add(value.ToString()); return values;
        }
    }
}
