using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.IO;
using static ModelViewer.Core.GmdlFolder;

namespace ModelViewer.Core
{
    internal sealed class JsonVal
    {
        public enum Kind { Null, Bool, Number, String, Array, Object }

        public Kind Type;
        public bool BoolVal;
        public double NumVal;
        public string StrVal;
        public List<JsonVal> ArrVal;
        public Dictionary<string, JsonVal> ObjVal;

        public static readonly JsonVal Null = new JsonVal { Type = Kind.Null };

        public JsonVal this[string key] =>
            (Type == Kind.Object && ObjVal != null && ObjVal.TryGetValue(key, out var v)) ? v : Null;

        public JsonVal this[int index] =>
            (Type == Kind.Array && ArrVal != null && index >= 0 && index < ArrVal.Count) ? ArrVal[index] : Null;

        public int Count =>
            Type == Kind.Array ? (ArrVal?.Count ?? 0) :
            Type == Kind.Object ? (ObjVal?.Count ?? 0) : 0;

        public bool IsNull => Type == Kind.Null;
        public string AsString(string def = "") => Type == Kind.String ? (StrVal ?? def) : def;
        public bool AsBool(bool def = false) => Type == Kind.Bool ? BoolVal : (Type == Kind.Number ? NumVal != 0.0 : def);
        public double AsDouble(double def = 0.0) => Type == Kind.Number ? NumVal : def;
        public float AsFloat(float def = 0f) => Type == Kind.Number ? (float)NumVal : def;
        public int AsInt(int def = 0)
        {
            if (IsNull) return def;
            Require(Type == Kind.Number && NumVal == Math.Truncate(NumVal) && NumVal >= int.MinValue && NumVal <= int.MaxValue, "Invalid integer.");
            return (int)NumVal;
        }

        public float[] AsFloatArray()
        {
            if (Type != Kind.Array || ArrVal == null) return Array.Empty<float>();
            var r = new float[ArrVal.Count];
            for (int i = 0; i < ArrVal.Count; i++) r[i] = ArrVal[i].AsFloat();
            return r;
        }

        internal static readonly UTF8Encoding Utf8 = new UTF8Encoding(false, true);

        public static JsonVal Parse(string json)
        {
            int pos = 0, left = 65536;
            var value = ParseValue(json, ref pos, 0, ref left);
            SkipWs(json, ref pos);
            Require(pos == json.Length, "Trailing JSON content.");
            return value;
        }

        static void SkipWs(string s, ref int p)
        {
            int n = s.Length;
            while (p < n)
            {
                char c = s[p];
                if (c == ' ' || c == '\t' || c == '\r' || c == '\n' || c == '\uFEFF') p++;
                else break;
            }
        }

        static JsonVal ParseValue(string s, ref int p, int depth, ref int left)
        {
            SkipWs(s, ref p);
            Require(p < s.Length && depth <= 24 && --left >= 0, "Invalid JSON or complexity limit.");
            char c = s[p];
            if (c == '{') return ParseObject(s, ref p, depth, ref left);
            if (c == '[') return ParseArray(s, ref p, depth, ref left);
            if (c == '"') return new JsonVal { Type = Kind.String, StrVal = ParseString(s, ref p) };
            if (c == 't' && p + 4 <= s.Length && s.Substring(p, 4) == "true") { p += 4; return new JsonVal { Type = Kind.Bool, BoolVal = true }; }
            if (c == 'f' && p + 5 <= s.Length && s.Substring(p, 5) == "false") { p += 5; return new JsonVal { Type = Kind.Bool, BoolVal = false }; }
            if (c == 'n' && p + 4 <= s.Length && s.Substring(p, 4) == "null") { p += 4; return Null; }
            return ParseNumber(s, ref p);
        }

        static JsonVal ParseObject(string s, ref int p, int depth, ref int left)
        {
            p++; // '{'
            var dict = new Dictionary<string, JsonVal>(StringComparer.Ordinal);
            SkipWs(s, ref p);
            if (p < s.Length && s[p] == '}') { p++; return new JsonVal { Type = Kind.Object, ObjVal = dict }; }
            while (p < s.Length)
            {
                SkipWs(s, ref p);
                if (p >= s.Length || s[p] != '"') break;
                string key = ParseString(s, ref p);
                SkipWs(s, ref p);
                Require(p < s.Length && s[p++] == ':' && !dict.ContainsKey(key), "Invalid or duplicate JSON key.");
                dict.Add(key, ParseValue(s, ref p, depth + 1, ref left));
                SkipWs(s, ref p);
                if (p < s.Length && s[p] == '}') { p++; return new JsonVal { Type = Kind.Object, ObjVal = dict }; }
                Require(p < s.Length && s[p++] == ',', "Invalid object separator.");
            }
            throw new InvalidDataException("Unterminated object.");
        }

        static JsonVal ParseArray(string s, ref int p, int depth, ref int left)
        {
            p++; // '['
            var list = new List<JsonVal>();
            SkipWs(s, ref p);
            if (p < s.Length && s[p] == ']') { p++; return new JsonVal { Type = Kind.Array, ArrVal = list }; }
            while (p < s.Length)
            {
                list.Add(ParseValue(s, ref p, depth + 1, ref left));
                SkipWs(s, ref p);
                if (p < s.Length && s[p] == ']') { p++; return new JsonVal { Type = Kind.Array, ArrVal = list }; }
                Require(p < s.Length && s[p++] == ',', "Invalid array separator.");
            }
            throw new InvalidDataException("Unterminated array.");
        }

        static string ParseString(string s, ref int p)
        {
            p++; // '"'
            int start = p;
            int n = s.Length;
            while (p < n)
            {
                char c = s[p];
                Require(c >= 32 && p - start <= 1024, "Invalid or oversized JSON string.");
                if (c == '"')
                {
                    string res = s.Substring(start, p - start);
                    p++;
                    return res;
                }
                if (c == '\\') break;
                p++;
            }
            var sb = new StringBuilder(p - start + 32);
            sb.Append(s, start, p - start);
            while (p < n)
            {
                char c = s[p++];
                Require(c >= 32 && sb.Length <= 1024, "Invalid or oversized JSON string.");
                if (c == '"')
                {
                    string result = sb.ToString();
                    Utf8.GetByteCount(result); // Reject unpaired escaped surrogates.
                    return result;
                }
                if (c == '\\' && p < n)
                {
                    char e = s[p++];
                    switch (e)
                    {
                        case '"': sb.Append('"'); break;
                        case '\\': sb.Append('\\'); break;
                        case '/': sb.Append('/'); break;
                        case 'b': sb.Append('\b'); break;
                        case 'f': sb.Append('\f'); break;
                        case 'n': sb.Append('\n'); break;
                        case 'r': sb.Append('\r'); break;
                        case 't': sb.Append('\t'); break;
                        case 'u':
                            if (p + 4 <= n && int.TryParse(s.Substring(p, 4), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out int cp))
                            {
                                sb.Append((char)cp);
                                p += 4;
                            }
                            else throw new InvalidDataException("Invalid Unicode escape.");
                            break;
                        default: throw new InvalidDataException("Invalid JSON escape.");
                    }
                }
                else sb.Append(c);
            }
            throw new InvalidDataException("Unterminated JSON string.");
        }

        static JsonVal ParseNumber(string s, ref int p)
        {
            int start = p;
            void Digits(ref int i)
            {
                int first = i;
                while (i < s.Length && s[i] >= '0' && s[i] <= '9') i++;
                Require(i > first, "Missing JSON digits.");
            }
            if (p < s.Length && s[p] == '-') p++;
            if (p < s.Length && s[p] == '0') p++;
            else Digits(ref p);
            if (p < s.Length && s[p] == '.') { p++; Digits(ref p); }
            if (p < s.Length && (s[p] == 'E' || s[p] == 'e'))
            {
                p++;
                if (p < s.Length && (s[p] == '-' || s[p] == '+')) p++;
                Digits(ref p);
            }
            if (p - start > 48 || !double.TryParse(s.Substring(start, p - start), NumberStyles.Float,
                CultureInfo.InvariantCulture, out double v) || !(Math.Abs(v) <= 1e12))
                throw new InvalidDataException("Invalid JSON number.");
            return new JsonVal { Type = Kind.Number, NumVal = v };
        }

        public static string Escape(string s)
        {
            if (string.IsNullOrEmpty(s)) return "";
            var sb = new StringBuilder(s.Length + 8);
            for (int i = 0; i < s.Length; i++)
            {
                char c = s[i];
                switch (c)
                {
                    case '"': sb.Append("\\\""); break;
                    case '\\': sb.Append("\\\\"); break;
                    case '\b': sb.Append("\\b"); break;
                    case '\f': sb.Append("\\f"); break;
                    case '\n': sb.Append("\\n"); break;
                    case '\r': sb.Append("\\r"); break;
                    case '\t': sb.Append("\\t"); break;
                    default:
                        if (c < 0x20) sb.Append("\\u").Append(((int)c).ToString("x4"));
                        else sb.Append(c);
                        break;
                }
            }
            return sb.ToString();
        }
    }
}
