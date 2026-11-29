namespace Gameson.Modules.Infrastructure.Randoms
{
    internal struct InternalXorRandom
    {
        private const uint sv_ = 1812433253U;
        private const double _uintCount = ((double)uint.MaxValue) + 1;

        private RandomState _state;

        public RandomState State => _state;

        public InternalXorRandom(RandomState state)
        {
            _state = state;
        }

        public InternalXorRandom(uint seed)
        {
            _state.seed = seed;
            _state.seed0 = sv_ * (seed ^ (seed >> 30)) + 1U;
            _state.seed1 = sv_ * (_state.seed0 ^ (_state.seed0 >> 30)) + 1U;
            _state.seed2 = sv_ * (_state.seed1 ^ (_state.seed1 >> 30)) + 1U;
            _state.seed3 = sv_ * (_state.seed2 ^ (_state.seed2 >> 30)) + 1U;
        }

        public uint NextRawValue()
        {
            var t = _state.seed0 ^ (_state.seed0 << 11);

            _state.seed0 = _state.seed1;
            _state.seed1 = _state.seed2;
            _state.seed2 = _state.seed3;
            _state.seed3 = (_state.seed3 ^ (_state.seed3 >> 19)) ^ (t ^ (t >> 8));

            return _state.seed3;
        }

        public int Next()
        {
            var t = _state.seed0 ^ (_state.seed0 << 11);

            _state.seed0 = _state.seed1;
            _state.seed1 = _state.seed2;
            _state.seed2 = _state.seed3;
            _state.seed3 = (_state.seed3 ^ (_state.seed3 >> 19)) ^ (t ^ (t >> 8));

            return (int)(_state.seed3 & 0x7fffffff);
        }

        public double Sample()
        {
            var t = _state.seed0 ^ (_state.seed0 << 11);

            _state.seed0 = _state.seed1;
            _state.seed1 = _state.seed2;
            _state.seed2 = _state.seed3;
            _state.seed3 = (_state.seed3 ^ (_state.seed3 >> 19)) ^ (t ^ (t >> 8));

            return _state.seed3 / _uintCount;
        }

        public int Next(int maxValue)
        {
            var dvalue = (double)this.NextRawValue();
            var m = dvalue * maxValue / _uintCount;
            return (int)m;
        }

        public int Next(int minValue, int maxValue)
        {
            var dvalue = (double)this.NextRawValue();
            var m = dvalue * (maxValue - minValue) / _uintCount;
            return ((int)m) + minValue;
        }

        public void NextValues(int[] buffer)
        {
            for (var index = 0; index < buffer.Length; index++)
            {
                buffer[index] = this.Next();
            }
        }

        public void NextBytes(byte[] buffer)
        {
            var index = 0;
            var ceil = (buffer.Length / 4) * 4;
            while (index < ceil)
            {
                var value32 = this.NextRawValue();

                buffer[index++] = (byte)value32;
                buffer[index++] = (byte)(value32 >> 8);
                buffer[index++] = (byte)(value32 >> 16);
                buffer[index++] = (byte)(value32 >> 24);
            }

            if (index < buffer.Length)
            {
                var value32 = this.NextRawValue();
                buffer[index++] = (byte)value32;

                if (index < buffer.Length)
                {
                    buffer[index++] = (byte)(value32 >> 8);

                    if (index < buffer.Length)
                    {
                        buffer[index] = (byte)(value32 >> 16);
                    }
                }
            }
        }
    }
}