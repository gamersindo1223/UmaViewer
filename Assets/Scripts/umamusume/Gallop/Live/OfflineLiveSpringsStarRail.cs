using System.Text.RegularExpressions;

namespace Gallop.Live
{
    internal sealed partial class OfflineLiveSprings
    {
        // StarRail skeleton.json: both hairA_01_JNT and Hair_BL_00_JNT occur. Keep group joints
        // (skirt_JNT, headwearM_JNT, ClothL_All_JNT) fixed and start their strands independently.
        static readonly Regex RailHair = Names("([Hh]air(Part)?[A-Z]*|earring[A-Z]*|headwear[A-Z]|HatT)(_[a-zA-Z0-9]{1,3})*_[0-9]+_JNT");
        static readonly Regex RailSkirt = Names("([Ss]kirt(Part|Back|Front)?(Left|Right)?|[Rr]ibbon)[A-Z]*(_[A-Z]+)*_[0-9]+_JNT");
        static readonly Regex RailSleeve = Names("Sleeve[A-Z]+_JNT|(Sleeve|Cloth(Sec)?|[Rr]ibbon)[A-Z]+(_[a-z]|_End)?_[0-9]+_JNT");
        static readonly Regex RailTrim = Names("(belt|[Rr]ibbon|FlowerRibbon|Coat)[A-Z]*(_[A-Za-z])*_[0-9]+_JNT");

        static Regex StarRail(string anchor) => anchor switch
        {
            "Head_M" or "headwearM_JNT" or "Hat_00_JNT" => RailHair,
            "Root_M" or "Skirt_JNT" or "skirt_JNT" => RailSkirt,
            "Elbow_L" or "Elbow_R" or "ShoulderPart1_L" or "ShoulderPart1_R" or
            "breast_L" or "breast_R" or "ClothL_All_JNT" or "ClothR_All_JNT" => RailSleeve,
            "Spine1_M" or "Neck_M" or "Shoulder_L" or "Shoulder_R" or "ChestFower_R_00_JNT" or
            "ChestFower_L_00_JNT" or "ButterflyM_00_JNT" => RailTrim,
            _ => null
        };
    }
}
