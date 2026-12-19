using System;
using System.Text.RegularExpressions;

namespace Gallop.Live
{
    internal sealed partial class OfflineLiveSprings
    {
        // SilverPalace skeleton.json: *_main are fixed pivots. Only numbered dyn_ branches move.
        const string SilverSegment = "_[0-9]+(_[a-z])*(_end)?";
        static readonly Regex SilverHair = Names("dyn_hair[0-9]+" + SilverSegment);
        static readonly Regex SilverCord = Names("dyn_glassescord" + SilverSegment);
        static readonly Regex SilverSleeve = Names("dyn_(in|back|top|front)sleeve" + SilverSegment);
        static readonly Regex SilverStrap = Names("dyn_shouldergirdle_[a-z]" + SilverSegment);
        static readonly Regex SilverSkirt = Names("dyn_((back|front|side|frontside)skirt(up)?|bow(up|dw)|string[a-z]|" +
            "(belt|front|[Il]ron)chain|(back|side|sideback|frontflower)acc)" + SilverSegment);

        static Regex SilverPalace(string anchor) => anchor switch
        {
            "dyn_hair_main" => SilverHair,
            "head" => SilverCord,
            "lowerarm_l" or "lowerarm_r" => SilverSleeve,
            "spine_01" or "clavicle_l" or "clavicle_r" => SilverStrap,
            "skirt_main" => SilverSkirt,
            _ => null
        };

        // The unweighted *_end markers supply the actual length and direction, including single-joint
        // sleeves. Use DynamicBone's virtual tip representation so it never writes to these markers.
        static void SilverPalaceEnds(DynamicBone spring)
        {
            foreach (var particle in spring.Particles)
            {
                var bone = particle.Transform;
                if (bone.childCount != 0 || !bone.name.EndsWith("_end", StringComparison.Ordinal)) continue;
                particle.m_EndOffset = particle.RestLocalPosition;
                particle.m_Transform = null;
            }
        }
    }
}
