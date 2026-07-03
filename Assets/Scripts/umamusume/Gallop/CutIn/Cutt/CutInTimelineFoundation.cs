// ============================================================================
//  Gallop.CutIn.Cutt — FOUNDATION (spine) of the CutIn timeline data model.
//  Faithful Phase-1 port of the Gallop.CutIn.Cutt namespace from the
//  Uma Musume Windows/Steam build (dump_windows.cs). The serialized FIELD
//  names match the game's CutIn dump VERBATIM (Unity binds bundle MonoBehaviour
//  data by field name) — they DIFFER from the Live spine (_frame vs frame, etc).
//  Structural/behavioral template: Gallop.Live.Cutt.LiveTimelineWorkSheet.
//  Phase-1 scope = make the data DESERIALIZE/COMPILE. Non-trivial methods are
//  stubbed (return default) with a Phase-2 RVA TODO.
// ============================================================================
using UnityEngine;
using System;
using System.Collections.Generic;

namespace Gallop.CutIn.Cutt
{
    // ---- 1. CutInTimelineKeyDataType (79 members + Max=79, verbatim) --------
    public enum CutInTimelineKeyDataType
    {
        CameraPos = 0,
        CameraLookAt = 1,
        CameraFov = 2,
        CameraRoll = 3,
        Event = 4,
        CharacterModel = 5,
        CharacterMotion = 6,
        CameraMotion = 7,
        Sound = 8,
        Prefab = 9,
        BackGround = 10,
        PostEffect = 11,
        TimeScale = 12,
        CharacterFootSmoke = 13,
        Light = 14,
        Fog = 15,
        Wind = 16,
        CharacterShadow = 17,
        CameraParam = 18,
        CharacterSweat = 19,
        Reflection = 20,
        A2UConfig = 21,
        A2U = 22,
        A2UComposition = 23,
        CharacterCollision = 24,
        Word = 25,
        CharacterColor = 26,
        CharacterIK = 27,
        CharacterSpringCollision = 28,
        CameraTargetChara = 29,
        MultiLightShadow = 30,
        AdditionalLight = 31,
        MultiCameraEnable = 32,
        ConditionCameraParam = 33,
        CharacterEyeTarget = 34,
        CharaProp = 35,
        Audience = 36,
        CyalumeControl = 37,
        MobControl = 38,
        ChoreographyCyalume = 39,
        MonitorCameraEnable = 40,
        CharacterParts = 41,
        SupportCard = 42,
        MaskCamera = 43,
        MiniCharacterModel = 44,
        MiniCharacterMotion = 45,
        MiniCharacterColor = 46,
        MiniCharacterShadow = 47,
        MiniCharacterParts = 48,
        MiniCharacterWind = 49,
        MiniCharacterCollision = 50,
        MiniCharacterSpringCollision = 51,
        LightShafts = 52,
        BlinkLight = 53,
        MirrorScanLight = 54,
        LightProjection = 55,
        SpotLight = 56,
        CameraLayer = 57,
        CharacterDirt = 58,
        BackGround2D = 59,
        StencilMask = 60,
        UVScrollLight = 61,
        CharacterNode = 62,
        CharacterAura = 63,
        CharacterMotionBlend = 64,
        FovOffset = 65,
        GroupHeader = 66,
        SuperviseEyeMotion = 67,
        SuperviseEyebrowMotion = 68,
        SuperviseMouthMotion = 69,
        SuperviseEyeTarget = 70,
        CharacterHologram = 71,
        CameraBackGround = 72,
        CharacterScreenMapping = 73,
        CharacterAlpha = 74,
        AudienceCharacterModel = 75,
        AudienceCharacterMotion = 76,
        AudienceCharacterColor = 77,
        CharacterScaleFactor = 78,
        Max = 79,
    }

    // ---- 2. TimelineKeyAttribute ------------------------------------------
    [Flags]
    public enum TimelineKeyAttribute
    {
        Disable = 1,
        CameraDelayEnable = 2,
        CameraDelayInherit = 4,
        KeyCommonBitMask = 32768,
        KeySubClassBitHead = 65536,
        KeySubClassBitTail = 8388608,
        // TODO verify values via IDA (dump records 0x0 for every member)
    }

    // ---- 3. CutInInterpolateType ------------------------------------------
    public enum CutInInterpolateType
    {
        None = 0,
        Linear = 1,
        Curve = 2,
        Ease = 3,
        // TODO verify members/values via IDA (dump shows None first)
    }

    // ---- 4. TimelineKeyDataListAttr ---------------------------------------
    public enum TimelineKeyDataListAttr
    {
        Disable = 1
    }

    // ---- 5. FootSmokeType -------------------------------------------------
    public enum FootSmokeType
    {
        None = 0,
        Normal = 1,
        // TODO verify (dump: None/Turf/Dirt/Slope/Beach — ordinals unknown)
    }

    // ---- 6. PlayRequireType -----------------------------------------------
    // dump_windows.cs `enum PlayRequireType` members: All / Suceess / Failure.
    public enum PlayRequireType
    {
        All = 0,
        Suceess = 1,
        Failure = 2,
        // TODO verify values via IDA (dump records 0x0 for every member)
    }

    // ---- 7. InterpolateParameter ------------------------------------------
    [Serializable]
    public class InterpolateParameter
    {
        public CutInInterpolateType _interpolateType;
        public UnityEngine.AnimationCurve _curve;
        public Gallop.Live.Cutt.LiveTimelineEasing.Type _easingType;
        public bool _isPrevCurveLink;
        public bool _isNextCurveLink;
        public bool _isUseTimeUpdate;
    }

    // ---- 8. CutInTimelineKey ----------------------------------------------
    [Serializable]
    public abstract class CutInTimelineKey
    {
        public int _frame;
        public TimelineKeyAttribute _attribute;

        public virtual CutInTimelineKeyDataType dataType => CutInTimelineKeyDataType.Max;

        public int frame => _frame;

        private double _framesecond = -999;

        public double FrameSecond
        {
            get
            {
                if (_framesecond == -999)
                {
                    _framesecond = (double)_frame / 60;
                }
                return _framesecond;
            }
            set => _framesecond = value;
        }
    }

    // ---- 9. CutInTimelineKeyWithInterpolateBase ---------------------------
    [Serializable]
    public abstract class CutInTimelineKeyWithInterpolateBase : CutInTimelineKey
    {
        public InterpolateParameter[] _params;

        public CutInInterpolateType GetInterpolateType(int i)
            => (_params != null && i < _params.Length) ? _params[i]._interpolateType : CutInInterpolateType.None;

        public UnityEngine.AnimationCurve GetCurve(int i)
            => (_params != null && i < _params.Length) ? _params[i]._curve : null;
    }

    // ---- 10. TimelineKeyWithInterpolate -----------------------------------
    [Serializable]
    public abstract class TimelineKeyWithInterpolate : CutInTimelineKeyWithInterpolateBase
    {
    }

    // ---- 11. TimelineKeyWithInterpolates ----------------------------------
    [Serializable]
    public class TimelineKeyWithInterpolates : CutInTimelineKeyWithInterpolateBase
    {
        public int INTERPOLATE_NUM;
    }

    // ---- 12. FindKeyResult ------------------------------------------------
    public struct FindKeyResult
    {
        public CutInTimelineKey key;
        public int index;
    }

    // ---- 13. ITimelineKeyDataList -----------------------------------------
    // Minimal mirror of Gallop.Live.Cutt.ILiveTimelineKeyDataList — only the
    // members the TimelineKeyDataListTemplate<T> implements.
    public interface ITimelineKeyDataList
    {
        int Count { get; }

        CutInTimelineKeyIndex TimeKeyIndex { get; }

        CutInTimelineKeyIndex FindCurrentKey(float currentTime);

        CutInTimelineKey this[int index] { get; set; }

        TimelineKeyDataListAttr attribute { get; set; }

        void Add(CutInTimelineKey item);

        void Clear();

        CutInTimelineKey At(int index);

        CutInTimelineKey[] ToArray();

        bool HasAttribute(TimelineKeyDataListAttr attr);

        FindKeyResult FindKeyCached(float frame, bool ignoreCache);

        FindKeyResult FindCurrentKey(int frame);

        FindKeyResult FindCurrentKeyNeighbor(float frame, int baseIndex);
    }

    // ---- 14. CutInTimelineKeyIndex ----------------------------------------
    [Serializable]
    public class CutInTimelineKeyIndex
    {
        public int index = -1;
        public CutInTimelineKey prevKey;
        public CutInTimelineKey key;
        public CutInTimelineKey nextKey;
    }

    // ---- 15. TimelineKeyDataListTemplate<T> -------------------------------
    [Serializable]
    public class TimelineKeyDataListTemplate<T> : ITimelineKeyDataList where T : CutInTimelineKey
    {
        [SerializeField]
        private TimelineKeyDataListAttr _attribute;

        [SerializeField]
        private string _description;

        [SerializeField]
        private Color _baseColor;

        [SerializeField]
        private int _groupId;

        public List<T> thisList = new List<T>();

        private int _lastFindIndex = -1;

        public CutInTimelineKeyIndex thisTimeKeyIndex = new CutInTimelineKeyIndex();

        public CutInTimelineKeyIndex TimeKeyIndex => thisTimeKeyIndex;

        public TimelineKeyDataListAttr attribute
        {
            get => _attribute;
            set => _attribute = value;
        }

        public CutInTimelineKey this[int index]
        {
            get => thisList[index];
            set => thisList[index] = value as T;
        }

        public int Count => thisList.Count;

        public CutInTimelineKeyIndex FindCurrentKey(float currentTime)
        {
            if (thisList.Count > 0)
            {
                int ret = BinarySearchKey(0, thisList.Count - 1, currentTime);
                if (ret == -1)
                {
                    return null;
                }
                thisTimeKeyIndex.index = ret;
                thisTimeKeyIndex.key = thisList[ret];

                thisTimeKeyIndex.nextKey = (ret + 1 != thisList.Count) ? thisList[ret + 1] : null;
                thisTimeKeyIndex.prevKey = (ret - 1 >= 0) ? thisList[ret - 1] : null;
                return thisTimeKeyIndex;
            }

            return null;
        }

        public int BinarySearchKey(int low, int high, float time)
        {
            float frame = time * 60;
            int mid = (low + high) / 2;

            if (high < 0)
            {
                return -1;
            }
            else if (low == high || (frame >= thisList[mid]._frame && frame < thisList[mid + 1]._frame))
            {
                return mid;
            }
            else
            {
                if (frame >= thisList[mid]._frame)
                {
                    return BinarySearchKey(mid + 1, high, time);
                }
                else
                {
                    return BinarySearchKey(low, mid - 1, time);
                }
            }
        }

        public void Add(CutInTimelineKey item)
        {
            thisList.Add(item as T);
        }

        public void Clear()
        {
            thisList.Clear();
        }

        public CutInTimelineKey At(int index)
        {
            return (index >= 0 && index < thisList.Count) ? thisList[index] : null;
        }

        public CutInTimelineKey[] ToArray()
        {
            return thisList.ToArray();
        }

        public bool HasAttribute(TimelineKeyDataListAttr attr)
        {
            return (attribute & attr) == attr;
        }

        public FindKeyResult FindKeyCached(float frame, bool forceRefind)
        {
            FindKeyCached(frame, forceRefind, out var current, out var _);
            return current;
        }

        public void FindKeyCached(float frame, bool forceRefind, out FindKeyResult current, out FindKeyResult next)
        {
            if (forceRefind || _lastFindIndex < 0)
            {
                FindKey(out current, out next, frame);
            }
            else
            {
                FindCurrentKeyNeighbor(frame, _lastFindIndex, out current, out next);
            }
            _lastFindIndex = current.index;
        }

        public FindKeyResult FindCurrentKey(int frame)
        {
            FindKey(out var ret, out var _, frame);
            return ret;
        }

        public void FindKey(out FindKeyResult ret, out FindKeyResult next, float frame)
        {
            int count = thisList.Count;
            if (count == 0)
            {
                ret.index = -1;
                ret.key = null;
                next.index = -1;
                next.key = null;
            }
            else
            {
                BinSearch(out ret, out next, frame, 0, count - 1, count);
            }
        }

        private void BinSearch(out FindKeyResult ret, out FindKeyResult next, float frame, int indexS, int indexE, int listSize)
        {
            int num = (indexE - indexS >> 1) + indexS;
            T val = thisList[num];
            if (num + 1 < listSize)
            {
                T val2 = thisList[num + 1];
                if (val._frame <= frame && frame < val2._frame)
                {
                    ret.key = val;
                    ret.index = num;
                    next.key = val2;
                    next.index = num + 1;
                    return;
                }
                if (frame < val._frame)
                {
                    indexE = num;
                    if (indexE > indexS)
                    {
                        BinSearch(out ret, out next, frame, indexS, indexE, listSize);
                        return;
                    }
                }
                else
                {
                    indexS = num + 1;
                    if (indexS <= indexE)
                    {
                        BinSearch(out ret, out next, frame, indexS, indexE, listSize);
                        return;
                    }
                }
            }
            else if (val._frame <= frame)
            {
                ret.key = val;
                ret.index = num;
                next.key = null;
                next.index = -1;
                return;
            }
            ret.key = null;
            ret.index = -1;
            next.key = null;
            next.index = -1;
        }

        public FindKeyResult FindCurrentKeyNeighbor(float frame, int baseIndex)
        {
            FindCurrentKeyNeighbor(frame, baseIndex, out var ret, out var _);
            return ret;
        }

        public void FindCurrentKeyNeighbor(float frame, int baseIndex, out FindKeyResult ret, out FindKeyResult next)
        {
            ret.key = null;
            ret.index = -1;
            next.key = null;
            next.index = -1;
            CutInTimelineKey curKey = null;
            CutInTimelineKey nxtKey = null;
            int count = thisList.Count;
            int num = 0;
            bool flag = false;
            while (!flag)
            {
                flag = true;
                int num2 = baseIndex + num;
                int num3 = num2 + 1;
                if (num2 < count)
                {
                    curKey = thisList[num2];
                    nxtKey = null;
                    if (num3 < count)
                    {
                        nxtKey = thisList[num3];
                    }
                    if (curKey._frame <= frame)
                    {
                        if (nxtKey == null)
                        {
                            ret.key = curKey;
                            ret.index = num2;
                            break;
                        }
                        if (frame < nxtKey._frame)
                        {
                            ret.key = curKey;
                            ret.index = num2;
                            next.key = nxtKey;
                            next.index = num3;
                            break;
                        }
                    }
                    flag = false;
                }
                if (num > 0)
                {
                    num2 = baseIndex - num;
                    num3 = num2 + 1;
                    if (num2 >= 0)
                    {
                        curKey = thisList[num2];
                        nxtKey = null;
                        if (num3 < count)
                        {
                            nxtKey = thisList[num3];
                        }
                        if (curKey._frame <= frame)
                        {
                            if (nxtKey == null)
                            {
                                ret.key = curKey;
                                ret.index = num2;
                                break;
                            }
                            if (frame < nxtKey._frame)
                            {
                                ret.key = curKey;
                                ret.index = num2;
                                next.key = nxtKey;
                                next.index = num3;
                                break;
                            }
                        }
                        flag = false;
                    }
                }
                num++;
            }
        }
    }
}
