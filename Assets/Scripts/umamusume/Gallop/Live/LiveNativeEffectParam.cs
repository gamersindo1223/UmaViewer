using System;
using UnityEngine;

namespace Gallop
{
    // Exact umamusume/Gallop.EffectParam serialization identity (October TDI15225).
    // In LiveEffectController this is data, NOT ModelController's separate EffectTransForm
    // initializer. The source reader admits the native live no-op configuration explicitly:
    // Start0x3C0A670, Update0x3C0ABC0 and LateUpdate0x3C0AA00 operate only _billboardParam
    // and _camOffset; current installed live source has both empty. Do not attach Root/Position
    // or apply _isCharaScale merely because those dormant initialization fields are present.
    public sealed class EffectParam : MonoBehaviour
    {
        [Serializable]
        public sealed class TransFormParam
        {
            public GameObject _obj;
            public string _positionNodeName;
            public Vector3 _positionOffset;
            public string _rotationNodeName;
            public bool _enable_rotX, _enable_rotY, _enable_rotZ;
            public Vector3 _rotationOffset;
        }
        [Serializable]
        public sealed class BillboardParam
        {
            public enum Type { None, X_Only, Y_Only, Z_Only, All }
            public GameObject _obj;
            public Type _type;
        }
        [Serializable]
        public struct CamOffset
        {
            public GameObject _obj;
            public float _length;
            public Vector3 _originPos;
            public bool _isPosSet;
        }
        public int _seId;
        public bool _isCharaScale;
        public TransFormParam[] _transFormParam;
        public BillboardParam[] _billboardParam;
        public CamOffset[] _camOffset;
        public GameObject _rightFoot, _leftFoot;
        public Renderer[] _lightProbeTargetRenderer;
    }
}
