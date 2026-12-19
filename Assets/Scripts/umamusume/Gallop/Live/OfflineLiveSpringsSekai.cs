using System.Text.RegularExpressions;

namespace Gallop.Live
{
    internal sealed partial class OfflineLiveSprings
    {
        // Registered and merged heads can have different parents; use the original strand roots.
        static readonly Regex SekaiHair = Names("EX_(Left|Right)_BS_hair_[0-9]+");
        static Regex Sekai(string name) => name is "EX_Left_BS_hair_01" or "EX_Right_BS_hair_01" ? SekaiHair : null;
    }
}
