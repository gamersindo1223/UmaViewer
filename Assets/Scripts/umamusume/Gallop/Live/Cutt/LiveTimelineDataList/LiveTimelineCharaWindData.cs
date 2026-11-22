using System;
using UnityEngine;

namespace Gallop
{
    // Named artifacts/dump.cs TypeDefIndex 25380. Native wind-controller payload,
    // not Gallop.CutIn.Cutt's existing data carrier and not a DynamicBone force.
    [Serializable]
    public sealed class CySpringWindParam
    {
        // CySpringController.Parts: Head=0, Body=1, Tail=2, NumParts=3.
        public const int NativePartCount = 3;
        [SerializeField] private bool _isEnableVertical;
        [SerializeField] private bool _isEnableHorizontal;
        [SerializeField] private float _verticalCycle;
        [SerializeField] private float _horizontalCycle;
        [SerializeField] private float _verticalAngleWidth;
        [SerializeField] private float _horizontalAngleWidth;
        [SerializeField] private int _partsMask = int.MaxValue;
        [SerializeField] private float[] _powerScaleArray = { 1f, 1f, 1f };
        [SerializeField] private Vector3 _direction;
        [SerializeField] private Vector3 _right;
        [SerializeField] private bool _isLocalDirection;

        // Constructor: old 0x451A570, current 0x49AD480, corroborated by raw payloads.
        // Do NOT call ResetParam: its defaults are deliberately different.
        public bool IsEnableVertical { get => _isEnableVertical; set => _isEnableVertical = value; }
        public bool IsEnableHorizontal { get => _isEnableHorizontal; set => _isEnableHorizontal = value; }
        public float VerticalCycle { get => _verticalCycle; set => _verticalCycle = value; }
        public float HorizontalCycle { get => _horizontalCycle; set => _horizontalCycle = value; }
        public float VerticalAngleWidth { get => _verticalAngleWidth; set => _verticalAngleWidth = value; }
        public float HorizontalAngleWidth { get => _horizontalAngleWidth; set => _horizontalAngleWidth = value; }
        public int PartsMask { get => _partsMask; set => _partsMask = value; }
        public float[] PowerScaleArray { get => _powerScaleArray; set => _powerScaleArray = value; }
        public Vector3 Direction
        {
            get => _direction;
            set
            {
                _direction = value;
                // set_Direction old 0x451A790: Cross(up, direction), NOT normalized.
                _right = Vector3.Cross(Vector3.up, value);
            }
        }
        public Vector3 Right { get => _right; set => _right = value; }
        public bool IsLocalDirection { get => _isLocalDirection; set => _isLocalDirection = value; }

        internal void CopyFrom(CySpringWindParam source)
        {
            Validate(source);
            Validate(this);
            _isEnableVertical = source._isEnableVertical;
            _isEnableHorizontal = source._isEnableHorizontal;
            _verticalCycle = source._verticalCycle;
            _horizontalCycle = source._horizontalCycle;
            _verticalAngleWidth = source._verticalAngleWidth;
            _horizontalAngleWidth = source._horizontalAngleWidth;
            _partsMask = source._partsMask;
            _direction = source._direction;
            _right = source._right; // Copy 0x4519DB0 preserves authored Right verbatim.
            _isLocalDirection = source._isLocalDirection;
            Array.Copy(source._powerScaleArray, _powerScaleArray, NativePartCount);
        }

        internal static void Validate(CySpringWindParam value)
        {
            if (value == null) throw new ArgumentNullException(nameof(value));
            if (value._powerScaleArray == null || value._powerScaleArray.Length != NativePartCount)
                throw new ArgumentException("Native wind requires Head/Body/Tail scales; do not pad or broadcast.", nameof(value));
        }
    }
}

namespace Gallop.Live.Cutt
{
    // Named artifacts/dump.cs TypeDefIndex 28374, 28823, 28844; channel ordinal 97.
    [Serializable]
    public sealed class LiveTimelineKeyCharaWind : LiveTimelineKeyWithInterpolate
    {
        public bool IsEnableWind;
        public CySpringWindParam WindParam = new CySpringWindParam();
        public LiveTimelineKeyCharaWind() { dataType = LiveTimelineDefine.LiveTimelineKeyDataType.CharaWind; }
    }

    [Serializable]
    public sealed class LiveTimelineKeyCharaWindDataList : LiveTimelineKeyDataListTemplate<LiveTimelineKeyCharaWind> { }

    [Serializable]
    public sealed class LiveTimelineCharaWindData
    {
        // Native LiveTimelineCharaWindData.DATA_LIST_SIZE, TypeDefIndex28844.
        public const int SerializedSlotCount = 20;
        // October .ctor0x4E289B0 constructs every list, including empty late actor slots.
        // Retain that invariant before EditorJsonUtility/bundle deserialization as well.
        public LiveTimelineKeyCharaWindDataList centerKeys = new LiveTimelineKeyCharaWindDataList();
        public LiveTimelineKeyCharaWindDataList left1Keys = new LiveTimelineKeyCharaWindDataList();
        public LiveTimelineKeyCharaWindDataList right1Keys = new LiveTimelineKeyCharaWindDataList();
        public LiveTimelineKeyCharaWindDataList left2Keys = new LiveTimelineKeyCharaWindDataList();
        public LiveTimelineKeyCharaWindDataList right2Keys = new LiveTimelineKeyCharaWindDataList();
        public LiveTimelineKeyCharaWindDataList place06Keys = new LiveTimelineKeyCharaWindDataList();
        public LiveTimelineKeyCharaWindDataList place07Keys = new LiveTimelineKeyCharaWindDataList();
        public LiveTimelineKeyCharaWindDataList place08Keys = new LiveTimelineKeyCharaWindDataList();
        public LiveTimelineKeyCharaWindDataList place09Keys = new LiveTimelineKeyCharaWindDataList();
        public LiveTimelineKeyCharaWindDataList place10Keys = new LiveTimelineKeyCharaWindDataList();
        public LiveTimelineKeyCharaWindDataList place11Keys = new LiveTimelineKeyCharaWindDataList();
        public LiveTimelineKeyCharaWindDataList place12Keys = new LiveTimelineKeyCharaWindDataList();
        public LiveTimelineKeyCharaWindDataList place13Keys = new LiveTimelineKeyCharaWindDataList();
        public LiveTimelineKeyCharaWindDataList place14Keys = new LiveTimelineKeyCharaWindDataList();
        public LiveTimelineKeyCharaWindDataList place15Keys = new LiveTimelineKeyCharaWindDataList();
        public LiveTimelineKeyCharaWindDataList place16Keys = new LiveTimelineKeyCharaWindDataList();
        public LiveTimelineKeyCharaWindDataList place17Keys = new LiveTimelineKeyCharaWindDataList();
        public LiveTimelineKeyCharaWindDataList place18Keys = new LiveTimelineKeyCharaWindDataList();
        public LiveTimelineKeyCharaWindDataList place19Keys = new LiveTimelineKeyCharaWindDataList();
        public LiveTimelineKeyCharaWindDataList place20Keys = new LiveTimelineKeyCharaWindDataList();
        [NonSerialized] private LiveTimelineKeyCharaWindDataList[] cache;

        public LiveTimelineKeyCharaWindDataList GetKeyList(int index)
        {
            if (index < 0 || index >= SerializedSlotCount) return null;
            return GetKeyListArray()[index];
        }

        public LiveTimelineKeyCharaWindDataList[] GetKeyListArray()
        {
            // Stable cache, refreshed in place so rebinding cannot retain old lists.
            // Native DATA_LIST_SIZE=20; slots follow serialized position order, not masks.
            if (cache == null) cache = new LiveTimelineKeyCharaWindDataList[SerializedSlotCount];
            cache[0] = centerKeys; cache[1] = left1Keys; cache[2] = right1Keys;
            cache[3] = left2Keys; cache[4] = right2Keys; cache[5] = place06Keys;
            cache[6] = place07Keys; cache[7] = place08Keys; cache[8] = place09Keys;
            cache[9] = place10Keys; cache[10] = place11Keys; cache[11] = place12Keys;
            cache[12] = place13Keys; cache[13] = place14Keys; cache[14] = place15Keys;
            cache[15] = place16Keys; cache[16] = place17Keys; cache[17] = place18Keys;
            cache[18] = place19Keys; cache[19] = place20Keys;
            return cache;
        }
    }
}
