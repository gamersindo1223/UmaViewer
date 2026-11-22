using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Gallop.Live
{
    /// <summary>CRI GraphTable scalar port. Provenance: installed cri_ware_unity.dll
    ///0x69F88 (version/type encoding),0x68E68 (BE points/endpoints/interpolation),
    ///0xEF6E0 (curve polynomials). No Unity curve or guessed /10000 on modern data.</summary>
    public sealed class LiveNativeRosterAudioGraph
    {
        readonly float[] controls, values, strengths;
        readonly byte[] modes;
        readonly bool hasCurveBlob;
        public int Type { get; }
        public int PointCount => controls.Length;
        public IReadOnlyList<float> Controls => Array.AsReadOnly(controls);
        public IReadOnlyList<float> Values => Array.AsReadOnly(values);
        public IReadOnlyList<byte> AuthoredCurveModes => Array.AsReadOnly(modes);
        public IReadOnlyList<float> AuthoredCurveStrengths => Array.AsReadOnly(strengths);
        LiveNativeRosterAudioGraph(int type, float[] controls, float[] values, byte[] modes, float[] strengths, bool hasCurveBlob)
        { Type=type; this.controls=controls; this.values=values; this.modes=modes; this.strengths=strengths; this.hasCurveBlob=hasCurveBlob; }

        public static LiveNativeRosterAudioGraph Read(int type, uint acbVersion, byte[] controls, byte[] destinations, byte[] curve)
        {
            if (controls == null || destinations == null || curve == null) throw new ArgumentNullException("GraphTable blobs");
            if (controls.Length == 0 || controls.Length % 4 != 0 || controls.Length > 4096 * 4)
                throw new InvalidDataException("Invalid bounded GraphTable controls.");
            int count=controls.Length/4;
            bool old=acbVersion<0x01410100;
            if (destinations.Length != count*(old?2:4) || (curve.Length!=0 && curve.Length!=count*2))
                throw new InvalidDataException("GraphTable destination/curve shape disagrees with native version.");
            float divisor=LegacyDivisor(type);
            var x=new float[count];var y=new float[count];var modes=new byte[count];var strengths=new float[count];
            for(int i=0;i<count;i++)
            {
                x[i]=Float(controls,i*4);
                y[i]=old?(short)((destinations[i*2]<<8)|destinations[i*2+1])/divisor:Float(destinations,i*4);
                modes[i]=curve.Length==0?(byte)0:curve[i*2];
                strengths[i]=curve.Length==0?1:curve[i*2+1]*0.01f;
                if(!Finite(x[i])||!Finite(y[i])||(i>0&&x[i]<x[i-1])||modes[i]>4)
                    throw new InvalidDataException("Invalid native graph point/curve mode.");
            }
            return new LiveNativeRosterAudioGraph(type,x,y,modes,strengths,curve.Length!=0);
        }
        public float Sample(float control)
        {
            if(!Finite(control))throw new ArgumentOutOfRangeException(nameof(control));
            int upper=0;
            while(upper<controls.Length && control>controls[upper])upper++;
            if(upper==0)return values[0];
            if(upper==controls.Length)return values[values.Length-1];
            float length=controls[upper]-controls[upper-1];
            if(length<=0)return values[upper];
            float delta=control-controls[upper-1];
            //0x68FF6 tests the actual Curve blob pointer: present -> (dy/dx)*dt,
            // absent -> ratio through mode0/strength1. Preserve the native branch and
            // operation order even when it seems redundant; do not apply guessed easing.
            return hasCurveBlob
                ? values[upper-1]+((values[upper]-values[upper-1])/length)*delta
                : values[upper-1]+Curve(0,delta/length,1)*(values[upper]-values[upper-1]);
        }
        public static float Curve(int mode,float ratio,float strength)
        {
            //0xEF6E0 clamps ratio0..1/strength0..2, then exact native piecewise polynomials.
            float x=Math.Max(0,Math.Min(1,ratio)),s=Math.Max(0,Math.Min(2,strength));
            switch(mode)
            {
                case 0:return x;
                case 1:return s<=1?x*((1-s)+s*x):x*x*((2-s)+(s-1)*x*x);
                case 2:
                    if(s<=1)return x*(1+s*(1-x));
                    float r=x*(2-x);return r*(r+s*(1-r));
                case 3:
                    if(s<=1)return x*((1-s)+(3-2*x)*s*x);
                    float k=8-6*s;
                    return x<=0.5f?x*x*(2+k*(0.5f-x)):1-(1-x)*(1-x)*(2+k*(x-0.5f));
                case 4:
                    if(s<=1)return x<=0.5f?x*(1+s-2*s*x):x+s*(1+x*(2*x-3));
                    float q=4*x*(x-1);
                    return x<=0.5f?q*0.5f*(q-q*s-s):1-q*0.5f*(q-s-q*s);
                default:throw new ArgumentOutOfRangeException(nameof(mode));
            }
        }
        static float LegacyDivisor(int type)
        {
            //0x69F88 graph-type units. Volume Type1 uses10000; signed destinations retained.
            switch(type)
            {
                case 2:case 36:case 37:case 41:case 42:return 1;
                case 6:case 43:case 44:case 45:case 46:case 47:case 48:case 49:case 50:case 51:return 100;
                case 15:case 56:return 10;
                case 38:return 1000;
                default:return 10000;
            }
        }
        static float Float(byte[] b,int p)=>BitConverter.ToSingle(BitConverter.GetBytes(
            ((uint)b[p]<<24)|((uint)b[p+1]<<16)|((uint)b[p+2]<<8)|b[p+3]),0);
        static bool Finite(float value)=>!float.IsNaN(value)&&!float.IsInfinity(value);
    }
}
