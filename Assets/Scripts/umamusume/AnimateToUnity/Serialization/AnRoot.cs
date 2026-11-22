using System;
using System.Collections.Generic;
using UnityEngine;

namespace AnimateToUnity
{
    // Serialization carrier only. Fields verified from all three pf_fl_gacha_chara_name bundles.
    // Original MonoScript assembly is Plugins; this folder compiles into that same assembly.
    public sealed class AnRoot : MonoBehaviour
    {
        public AnRootParameter _parameter;
        public AnMeshParameterGroup _meshParameterGroup;
        public bool _ignoreMargin;
        public bool _isWriteAlphaChannel;
    }
}
