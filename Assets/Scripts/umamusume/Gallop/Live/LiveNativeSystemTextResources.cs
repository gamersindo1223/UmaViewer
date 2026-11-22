using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using Gallop.Live.Cutt;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Gallop.Live
{
    public readonly struct LiveNativeSystemFacePart
    {
        public readonly int Index;
        public readonly float Weight;
        public LiveNativeSystemFacePart(int index, float weight) { Index = index; Weight = weight; }
    }

    /// <summary>Immutable face_type_data row, never the preview's mutable emotion target.</summary>
    public sealed class LiveNativeSystemTextFacePreset
    {
        public readonly string Label, InverseFaceType;
        public readonly int MouthShapeType, SetFaceGroup;
        // Native FaceGroupType minus two: EyeR, EyeL, EyebrowR, EyebrowL, Mouth.
        readonly LiveNativeSystemFacePart[][] groups;
        public IReadOnlyList<LiveNativeSystemFacePart> Group(int index) => Array.AsReadOnly(groups[index]);

        public LiveNativeSystemTextFacePreset(string label, string eyebrowL, string eyebrowR,
            string eyeL, string eyeR, string mouth, int mouthShapeType = 0,
            string inverseFaceType = "", int setFaceGroup = 0)
        {
            Label = label; MouthShapeType = mouthShapeType; InverseFaceType = inverseFaceType;
            SetFaceGroup = setFaceGroup;
            groups = new[] { ParseParts(eyeR, 0), ParseParts(eyeL, 0),
                ParseParts(eyebrowR, 1), ParseParts(eyebrowL, 1), ParseParts(mouth, 2) };
        }

        // MasterFaceTypeData.CreateFaceParts0x37632A0/GetFacePartsIndex0x37635C0.
        // Split '|'; optional '__' integer percentage; explicit Base__n is omitted.
        // Bare Base remains index zero. Failed enum parsing is native Base, not a guessed label.
        public static LiveNativeSystemFacePart[] ParseParts(string text, int groupSet)
        {
            if (text == null) throw new ArgumentNullException(nameof(text));
            var parts = new List<LiveNativeSystemFacePart>();
            foreach (string item in text.Split('|'))
            {
                int separator = item.IndexOf("__", StringComparison.Ordinal);
                string name = separator < 0 ? item : item.Substring(0, separator);
                float weight = separator < 0 ? 1f : (float)int.Parse(item.Substring(separator + 2), CultureInfo.InvariantCulture) / 100f;
                if (separator >= 0 && name == "Base") continue;
                int index = 0;
                switch (groupSet)
                {
                    case 0: if (Enum.TryParse(name, out LiveTimelineDefine.FacialEyeId eye)) index = (int)eye; break;
                    case 1: if (Enum.TryParse(name, out LiveTimelineDefine.FacialEyebrowId brow)) index = (int)brow; break;
                    case 2: if (Enum.TryParse(name, out LiveTimelineDefine.FacialMouthId mouth)) index = (int)mouth; break;
                }
                parts.Add(new LiveNativeSystemFacePart(index, weight));
            }
            if (parts.Count == 0) parts.Add(new LiveNativeSystemFacePart(0, 1f));
            return parts.ToArray();
        }
    }

    public sealed class LiveNativeSystemTextFaceMaster
    {
        readonly IDbConnection connection;
        readonly Dictionary<string, LiveNativeSystemTextFacePreset> cache = new Dictionary<string, LiveNativeSystemTextFacePreset>(StringComparer.Ordinal);
        public LiveNativeSystemTextFaceMaster(IDbConnection readOnlyConnection)
        {
            if (readOnlyConnection == null || readOnlyConnection.State != ConnectionState.Open)
                throw new ArgumentException("An already-open read-only master connection is required.", nameof(readOnlyConnection));
            connection = readOnlyConnection;
        }
        public LiveNativeSystemTextFacePreset Get(string label)
        {
            if (string.IsNullOrEmpty(label)) return null;
            if (cache.TryGetValue(label, out var preset)) return preset;
            using (var command = connection.CreateCommand())
            {
                // October literal16408 / MasterFaceTypeData.Get0x37636F0.
                command.CommandText = "SELECT eyebrow_l,eyebrow_r,eye_l,eye_r,mouth,mouth_shape_type,inverce_face_type,set_face_group FROM face_type_data WHERE label=@label";
                var parameter = command.CreateParameter(); parameter.ParameterName = "@label";
                parameter.Value = label; command.Parameters.Add(parameter);
                using (var row = command.ExecuteReader())
                {
                    if (row.Read())
                    {
                        string Text(int i) => row.IsDBNull(i) ? string.Empty : Convert.ToString(row.GetValue(i), CultureInfo.InvariantCulture);
                        preset = new LiveNativeSystemTextFacePreset(label, Text(0), Text(1), Text(2), Text(3), Text(4),
                            Convert.ToInt32(row.GetValue(5), CultureInfo.InvariantCulture), Text(6), Convert.ToInt32(row.GetValue(7), CultureInfo.InvariantCulture));
                        if (row.Read()) throw new InvalidOperationException("Duplicate face_type_data label: " + label);
                    }
                }
            }
            // Missing label (notably the special None animation label) is native null.
            cache.Add(label, preset); return preset;
        }
    }

    public sealed class LiveNativeSystemTextAssets
    {
        public readonly LiveNativeSystemTextFacePreset Preset;
        public readonly DrivenKeyAnimation Face, Ear;
        public readonly AnimationClip Tail;
        public LiveNativeSystemTextAssets(LiveNativeSystemTextFacePreset preset,
            DrivenKeyAnimation face, DrivenKeyAnimation ear, AnimationClip tail)
        { Preset = preset; Face = face; Ear = ear; Tail = tail; }
    }

    /// <summary>Exact index-backed resources. The caller owns installed bundle/DB lifetimes.</summary>
    public sealed class LiveNativeSystemTextResources : IDisposable
    {
        // SimpleModelController constants/GetFacialMotion0x352C130/GetEarMotionName0x352C070.
        public const string FacialAnimationLabel = "None";
        public const string EarIdleName = "EarIdle";
        public const string FaceFormat = "3d/Motion/Event/Facial/Chara/chr{0:D4}_00/anm_eve_chr{0:D4}_00_{1}_face_driven";
        public const string EarFormat = "3d/Motion/Event/Facial/Type00/anm_eve_type00_{0}_driven";
        readonly LiveResourceIndex index;
        readonly Func<LiveResourceLocation, Type, Object> read;
        readonly Func<string, LiveNativeSystemTextFacePreset> faceMaster;
        readonly Dictionary<(int, int, int, bool), LiveNativeSystemTextAssets> sets = new Dictionary<(int, int, int, bool), LiveNativeSystemTextAssets>();
        readonly Dictionary<(string, Type), Object> assets = new Dictionary<(string, Type), Object>();
        readonly Dictionary<AnimationClip, AnimationClip> sampling = new Dictionary<AnimationClip, AnimationClip>();
        bool disposed;

        public LiveNativeSystemTextResources(LiveResourceIndex index,
            Func<LiveResourceLocation, Type, Object> read,
            Func<string, LiveNativeSystemTextFacePreset> faceMaster)
        {
            this.index = index ?? throw new ArgumentNullException(nameof(index));
            this.read = read ?? throw new ArgumentNullException(nameof(read));
            this.faceMaster = faceMaster ?? throw new ArgumentNullException(nameof(faceMaster));
        }
        public static string FacePath(LiveNativeMotionSet set, int characterId) => set != null && set.FaceType == FacialAnimationLabel
            ? string.Format(CultureInfo.InvariantCulture, FaceFormat, characterId, set.BodyMotion) : null;
        public static string EarPath(LiveNativeMotionSet set) => set != null && set.EarMotion != EarIdleName
            ? string.Format(CultureInfo.InvariantCulture, EarFormat, set.EarMotion) : null;
        public static string TailPath(LiveNativeMotionSet set) => set != null && !string.IsNullOrEmpty(set.TailMotion)
            ? string.Format(CultureInfo.InvariantCulture, LiveTailMotionLibrary.EventTailMotionFormat, set.TailMotion) : null;

        public LiveNativeSystemTextAssets Resolve(int systemTextId, LiveNativeMotionSet set, int motionCharacterId, bool second)
        {
            RequireAlive(); if (set == null) throw new ArgumentNullException(nameof(set));
            var key = (systemTextId, set.Id, motionCharacterId, second);
            if (sets.TryGetValue(key, out var result)) return result;
            result = new LiveNativeSystemTextAssets(faceMaster(set.FaceType),
                Load<DrivenKeyAnimation>(FacePath(set, motionCharacterId)),
                Load<DrivenKeyAnimation>(EarPath(set)), Load<AnimationClip>(TailPath(set)));
            sets.Add(key, result); return result;
        }
        public void Preload(IEnumerable<LiveNativeSystemTextFrame> frames)
        {
            RequireAlive(); if (frames == null) throw new ArgumentNullException(nameof(frames));
            foreach (var frame in frames)
            {
                if (!frame.UseOverrideFacialMotion) continue;
                Resolve(frame.Text.VoiceId, frame.Primary, frame.MotionCharacterId, false);
                if (frame.IsSecond) Resolve(frame.Text.VoiceId, frame.Selected, frame.MotionCharacterId, true);
            }
        }
        T Load<T>(string path) where T : Object
        {
            if (path == null) return null;
            var key = (path, typeof(T));
            if (assets.TryGetValue(key, out var cached)) return (T)cached;
            var resolution = index.Resolve(path);
            if (resolution.Status != LiveResourceStatus.Found)
                throw new InvalidOperationException("System-text resource " + resolution.Status + ": " + path);
            var result = read(resolution.Location, typeof(T)) as T;
            if (result == null) throw new InvalidOperationException("System-text resource has no exact " + typeof(T).Name + ": " + path);
            if (result is DrivenKeyAnimation driven && driven.clip == null)
                throw new InvalidOperationException("System-text DrivenKeyAnimation has no authored clip: " + path);
            assets.Add(key, result); return result;
        }
        public AnimationClip SamplingClip(AnimationClip source)
        {
            RequireAlive(); if (source == null) throw new ArgumentNullException(nameof(source));
            if (source.legacy) return source;
            if (!sampling.TryGetValue(source, out var clone))
            {
                clone = Object.Instantiate(source); clone.name = source.name; clone.legacy = true;
                clone.hideFlags = HideFlags.HideAndDontSave; sampling.Add(source, clone);
            }
            return clone;
        }
        public static LiveNativeSystemTextResources FromInstalled(IReadOnlyDictionary<string, UmaDatabaseEntry> installed,
            IDbConnection master, IEnumerable<LiveResourceBinding> containerBindings = null)
        {
            if (installed == null) throw new ArgumentNullException(nameof(installed));
            var faces = new LiveNativeSystemTextFaceMaster(master);
            return new LiveNativeSystemTextResources(new LiveResourceIndex(installed.Keys, containerBindings), (location, type) =>
            {
                var entry = installed[location.CatalogKey];
                if (!File.Exists(entry.Path)) throw new FileNotFoundException("System-text bundle is not installed.", entry.Path);
                var bundle = UmaAssetManager.LoadAssetBundle(entry);
                if (bundle == null) throw new InvalidOperationException("System-text bundle failed: " + entry.Name);
                if (!string.IsNullOrEmpty(location.AssetPath)) return bundle.LoadAsset(location.AssetPath, type);
                string exactName = location.CatalogKey.Substring(location.CatalogKey.LastIndexOf('/') + 1);
                Object found = null;
                foreach (var item in bundle.LoadAllAssets(type))
                {
                    if (!string.Equals(item.name, exactName, StringComparison.OrdinalIgnoreCase)) continue;
                    if (found != null) throw new InvalidOperationException("Ambiguous system-text asset: " + location.CatalogKey);
                    found = item;
                }
                return found;
            }, faces.Get);
        }
        void RequireAlive() { if (disposed) throw new ObjectDisposedException(nameof(LiveNativeSystemTextResources)); }
        public void Dispose()
        {
            if (disposed) return; disposed = true;
            var failures = new List<Exception>();
            foreach (var clone in sampling.Values)
                try { LiveNativeMotionClipLibrary.DestroyOwned(clone); } catch (Exception cleanup) { failures.Add(cleanup); }
            sampling.Clear(); assets.Clear(); sets.Clear(); // Never destroy borrowed clip/DrivenKey/master data.
            if (failures.Count != 0) throw new AggregateException("Native system-text sampling clip teardown failed.", failures);
        }
    }
}
