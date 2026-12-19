using System;
using System.Text.RegularExpressions;

namespace Gallop.Live
{
    internal sealed partial class OfflineLiveSprings
    {
        // Registered split-head rig, tools/fidelity/review_rehearsal.py: Hair_back_01_L.
        static readonly Regex CgssHair = Names("Hair_back_[0-9]+_[A-Za-z0-9_]+");
        static Regex Cgss(string anchor, string name) =>
            anchor == "Head" && name.StartsWith("Hair_back_01_", StringComparison.Ordinal) ? CgssHair : null;
    }
}
