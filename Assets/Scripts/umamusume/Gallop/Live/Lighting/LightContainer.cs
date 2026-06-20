using Gallop.Live.Cutt;
using UnityEngine;

namespace Gallop.Live
{
    // Port of BlinkLightController.LightContainer (dump.cs:948657; pulse math in
    // LIGHTING_PORT_BODIES.md §A3). One container = one pulsing light within a blink
    // group. SetUpdateInfo() copies the per-light timeline state; Update() advances the
    // wait/rise/hold/fall/interval envelope and the per-light HSV jitter.
    public sealed class LightContainer
    {
        private const float TimeMin = 0.05f;

        // Random-table channels (minor index).
        private const int ChInterval = 0;
        private const int ChHue = 1;
        private const int ChSat = 2;
        private const int ChVal = 3;

        private readonly int _index;
        private readonly RandomRatioTable _randomTable;

        private float _progressTime;
        private int _keyIndex;
        private BlinkLightPattern _pattern;
        private float _power;
        private float _powerMin;
        private float _powerMax;
        private float _powerDiff;
        private int _loopCountMax;
        private float _waitTime;
        private float _turnOnTime;
        private float _turnOffTime;
        private float _keepTime;
        private float _intervalTime;
        private float _loopTime;
        private float _currentPower;
        private float _currentHRatio;
        private float _currentSRatio;
        private float _currentVRatio;
        private int _loopCount;

        public LightContainer(int index, RandomRatioTable randomTable)
        {
            _index = index;
            _randomTable = randomTable;
        }

        public float CurrentPower => _currentPower;
        public float CurrentHRatio => _currentHRatio;
        public float CurrentSRatio => _currentSRatio;
        public float CurrentVRatio => _currentVRatio;
        public int LoopCount => _loopCount;

        private float GetIntervalTimeRandomRatio() => _randomTable != null ? _randomTable.Get(_index, ChInterval) : 1f;
        private float GetColorHRandomRatio() => _randomTable != null ? _randomTable.Get(_index, ChHue) : 0f;
        private float GetColorSRandomRatio() => _randomTable != null ? _randomTable.Get(_index, ChSat) : 0f;
        private float GetColorVRandomRatio() => _randomTable != null ? _randomTable.Get(_index, ChVal) : 0f;

        // RVA 0x7F56044 — copy this light's slice of the update info, then prime the envelope.
        public void SetUpdateInfo(ref BlinkLightUpdateInfo info, int containerCount)
        {
            _progressTime = info.progressTime;
            _keyIndex = info.keyIndex;
            _pattern = info.pattern;
            _power = (info.powerArray != null && info.powerArray.Length > 0)
                ? info.powerArray[_index % info.powerArray.Length]
                : info.powerMax;
            _powerMin = info.powerMin;
            _powerMax = info.powerMax;
            _powerDiff = Mathf.Max(_powerMax - _powerMin, 0f);
            _loopCountMax = info.loopCount;
            _waitTime = Mathf.Max(info.waitTime, 0f);
            _turnOnTime = Mathf.Max(info.turnOnTime, TimeMin);
            _turnOffTime = Mathf.Max(info.turnOffTime, TimeMin);
            _keepTime = Mathf.Max(info.keepTime, 0f);
            _intervalTime = Mathf.Max(info.intervalTime, 0f);

            switch (_pattern)
            {
                case BlinkLightPattern.None:
                    _waitTime = 0f;
                    break;
                case BlinkLightPattern.Random:
                    // Per-light interval jitter (0.5x..1.5x) so lights fall out of phase.
                    _intervalTime *= 0.5f + GetIntervalTimeRandomRatio();
                    _waitTime = _intervalTime;
                    break;
                case BlinkLightPattern.Ascend:
                    // Authentic (decoded sub_184987110): the per-light stagger is info.waitTime * index,
                    // NOT intervalTime. 1083 sets intervalTime=0 but waitTime=0.20, so the old
                    // `_intervalTime * _index` gave ZERO stagger -> every light pulsed in perfect sync
                    // (all glow / all black at once). Using waitTime spreads the lights into a chase so the
                    // kantou bases / paper lanterns twinkle independently.
                    _waitTime = Mathf.Max(info.waitTime, 0f) * _index;
                    break;
                case BlinkLightPattern.Descend:
                    _waitTime = Mathf.Max(info.waitTime, 0f) * (containerCount - 1 - _index);
                    break;
            }

            _loopTime = _turnOnTime + _turnOffTime + _keepTime + _intervalTime;
            Update();
        }

        // RVA 0x7F55EB8 — the pulse envelope.
        public void Update()
        {
            // No valid pulsing pattern -> hold the authored power, no jitter.
            if (_pattern == BlinkLightPattern.None || (uint)(_pattern - 1) >= 3u)
            {
                _currentPower = _power;
                _currentHRatio = _currentSRatio = _currentVRatio = 0f;
                return;
            }

            if (_waitTime > 0f && _progressTime < _waitTime)
            {
                _currentPower = 0f;
                _loopCount = 0;
                return;
            }

            if (_loopTime <= 0f)
            {
                _currentPower = _powerMax;
                return;
            }

            float t = (_progressTime - _waitTime) / _loopTime;
            int loopIdx = (int)t;
            _loopCount = loopIdx;

            bool finished;
            bool isLastLoop;
            if (_loopCountMax < 1)
            {
                finished = false;
                isLastLoop = false;
            }
            else if (loopIdx >= _loopCountMax)
            {
                isLastLoop = false;
                _loopCount = _loopCountMax - 1;
                finished = true;
            }
            else
            {
                finished = false;
                isLastLoop = (loopIdx == _loopCountMax - 1);
            }

            _currentHRatio = GetColorHRandomRatio();
            _currentSRatio = GetColorSRandomRatio();
            _currentVRatio = GetColorVRandomRatio();

            if (finished)
            {
                _currentPower = 0f;
                return;
            }

            float local = (_progressTime - _waitTime) - _loopTime * loopIdx;
            if (local < _turnOnTime)                                    // RISE
            {
                float r = local / _turnOnTime;
                _currentPower = (loopIdx != 0) ? _powerMin + r * _powerDiff : r * _powerMax;
            }
            else if (local < _turnOnTime + _keepTime)                  // HOLD
            {
                _currentPower = _powerMax;
            }
            else if (local < _turnOnTime + _keepTime + _turnOffTime)   // FALL
            {
                float r = 1f - (local - (_turnOnTime + _keepTime)) / _turnOffTime;
                _currentPower = (!isLastLoop) ? _powerMin + r * _powerDiff : r * _powerMax;
            }
            else                                                       // INTERVAL (off between loops)
            {
                _currentPower = (!isLastLoop) ? _powerMin : 0f;
            }
        }
    }
}
