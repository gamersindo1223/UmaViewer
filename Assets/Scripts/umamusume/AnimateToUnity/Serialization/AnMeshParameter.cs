using System;
using System.Collections.Generic;
using UnityEngine;

namespace AnimateToUnity
{
    // Serialization carrier only. Fields verified from all three pf_fl_gacha_chara_name bundles.
    // Original MonoScript assembly is Plugins; this folder compiles into that same assembly.
    public sealed class AnMeshParameter : ScriptableObject
    {
        public string _id;
        public List<AnCustomMeshInfoParameter> _customMeshInfoParameterList;
        public List<AnMeshInfoParameterGroup> _meshParameterGroupList;
    }
}
