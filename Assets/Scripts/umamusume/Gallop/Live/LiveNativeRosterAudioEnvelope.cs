using System;

namespace Gallop.Live
{
    /// <summary>Authored attack/release shape. CRI parameter TLV36/40 maps to time
    /// milliseconds and curve/strength (0x79E21/0x7A28B); Curve0..4 uses0xEF6E0.</summary>
    public sealed class LiveNativeRosterAudioEnvelope
    {
        public int DurationMilliseconds { get; }
        public int CurveType { get; }
        public float Strength { get; }
        public LiveNativeRosterAudioEnvelope(int durationMilliseconds,int curveType,float strength)
        {
            if(durationMilliseconds<0||curveType<0||curveType>4||float.IsNaN(strength)||float.IsInfinity(strength))
                throw new ArgumentOutOfRangeException("Native envelope fields");
            DurationMilliseconds=durationMilliseconds;CurveType=curveType;Strength=strength;
        }
        public float AttackAt(float elapsedMilliseconds)=>DurationMilliseconds==0?1:
            LiveNativeRosterAudioGraph.Curve(CurveType,elapsedMilliseconds/DurationMilliseconds,Strength);
        public float ReleaseAt(float elapsedMilliseconds)=>DurationMilliseconds==0?0:
            1-LiveNativeRosterAudioGraph.Curve(CurveType,elapsedMilliseconds/DurationMilliseconds,Strength);
    }
}
