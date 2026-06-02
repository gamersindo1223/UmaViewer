namespace Gallop.Live
{
    // Port of the game's RandomRatioTable (dump.cs:954647 / RVA 0x7F7D86C, 0x7F7D9D0;
    // LIGHTING_PORT_BODIES.md §A1). A pre-computed, deterministic table shared across all
    // blink lights so each light (by index) and each H/S/V channel gets a stable-but-
    // different random ratio — that's what de-phases the lanterns so they don't all pulse
    // in lockstep. BlinkLightController.RandomLength = 64.
    public sealed class RandomRatioTable
    {
        private float[,] _values;
        private int _majorLength;
        private int _minorLength;

        public void Generate(int majorLength, int minorLength, int randomSeed = 0)
        {
            _majorLength = majorLength < 1 ? 1 : majorLength;
            _minorLength = minorLength < 1 ? 1 : minorLength;
            _values = new float[_majorLength, _minorLength];
            // Deterministic RNG (a stand-in for the game's RandomNumber) — same seed gives
            // the same de-phasing every run, which is what the table is for.
            var rng = new System.Random(randomSeed);
            for (int i = 0; i < _majorLength; i++)
            {
                for (int j = 0; j < _minorLength; j++)
                {
                    _values[i, j] = (float)rng.NextDouble();
                }
            }
        }

        // Returns a stable ratio in [0,1). Indices wrap so a light index past the table
        // length still gets a deterministic value.
        public float Get(int majorIndex, int minorIndex)
        {
            if (_values == null)
            {
                return 0f;
            }
            int maj = ((majorIndex % _majorLength) + _majorLength) % _majorLength;
            int min = ((minorIndex % _minorLength) + _minorLength) % _minorLength;
            return _values[maj, min];
        }
    }
}
