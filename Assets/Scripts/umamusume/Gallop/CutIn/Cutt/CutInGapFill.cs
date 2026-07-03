// Phase-1 gap-fill for the Gallop.CutIn.Cutt data model port.
// - The KeyDataValidValuePair<T> family (faithful; dump_windows.cs @491275+) used by many channel keys.
// - Minimal runtime placeholders for non-serialized types the data classes reference in fields/signatures
//   (these are RUNTIME objects, not .cutt data — Phase 2/3 replace them with UmaViewer's real handling).
// Field names are verbatim from dump.cs so Unity serialization binds correctly.
using System;
using UnityEngine;

namespace Gallop.CutIn.Cutt
{
    // ---- KeyDataValidValuePair<T> family (dump.cs 491275-491420) ----
    [Serializable]
    public class KeyDataValidValuePair<T>
    {
        public string _name;
        public bool _isValid;
        public T _value;

        public string Name => _name;
        public bool IsValid { get => _isValid; set => _isValid = value; }
        public T Value { get => _value; set => _value = value; }

        public KeyDataValidValuePair() { }
        public KeyDataValidValuePair(string name) { _name = name; }
        public KeyDataValidValuePair(string name, T defaultValue) { _name = name; _value = defaultValue; }
    }

    [Serializable] public class KeyBool : KeyDataValidValuePair<bool> { public KeyBool() { } public KeyBool(string n) : base(n) { } public KeyBool(string n, bool d) : base(n, d) { } }
    [Serializable] public class KeyString : KeyDataValidValuePair<string> { public KeyString() { } public KeyString(string n) : base(n) { } public KeyString(string n, string d) : base(n, d) { } }
    [Serializable] public class KeyFloat : KeyDataValidValuePair<float> { public KeyFloat() { } public KeyFloat(string n) : base(n) { } public KeyFloat(string n, float d) : base(n, d) { } }
    [Serializable]
    public class KeyFloatSlider : KeyDataValidValuePair<float>
    {
        public float _min;
        public float _max;
        public KeyFloatSlider() { }
        public KeyFloatSlider(string n) : base(n) { }
        public KeyFloatSlider(string n, float d) : base(n, d) { }
        public KeyFloatSlider(string n, float d, float min, float max) : base(n, d) { _min = min; _max = max; }
    }
    [Serializable] public class KeyVector2 : KeyDataValidValuePair<Vector2> { public KeyVector2() { } public KeyVector2(string n) : base(n) { } public KeyVector2(string n, Vector2 d) : base(n, d) { } }
    [Serializable] public class KeyVector3 : KeyDataValidValuePair<Vector3> { public KeyVector3() { } public KeyVector3(string n) : base(n) { } public KeyVector3(string n, Vector3 d) : base(n, d) { } }
    [Serializable] public class KeyColor : KeyDataValidValuePair<Color> { public KeyColor() { } public KeyColor(string n) : base(n) { } public KeyColor(string n, Color d) : base(n, d) { } }
    [Serializable] public class KeyInt : KeyDataValidValuePair<int> { public KeyInt() { } public KeyInt(string n) : base(n) { } public KeyInt(string n, int d) : base(n, d) { } }

    // ---- runtime placeholders (NOT serialized .cutt data; Phase 2/3 wire the real objects) ----
    // TimelineCharacter is the runtime per-character handle the controller builds; in UmaViewer it maps to
    // the loaded UmaContainerCharacter (wired in Phase 2). Placeholder so the data classes compile/bind.
    public class TimelineCharacter { }

    // CutInTimelineAttachModule: runtime attach helper used by TimelineKeyTransformData.AlterUpdateCharacterAttach.
    public class CutInTimelineAttachModule { }
}

// Global enum (dump.cs @263207, no namespace) — billboard rotation mode for camera-param keys.
// TODO verify member values via IDA (dump records 0x0 for all members).
public enum RotationType
{
    None = 0,
    Billboard = 1,
    BillboardConstrainXAxis = 2,
    BillboardConstrainYAxis = 3,
    BillboardConstrainZAxis = 4,
}

namespace Cute.Cri
{
    // CRI audio runtime handles referenced by sound/support-card keys — placeholders (UmaViewer uses its
    // own UmaViewerAudio path; these only need to exist for the data classes to compile).
    public class AudioPlayback { }
    public struct FadeCurve { }
}

namespace Gallop.MotionSe
{
    // TODO verify members via IDA.
    public enum MaterialType { None = 0 }
}
