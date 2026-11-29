using System;
using System.Collections.Generic;

namespace Gameson.Modules.Infrastructure.Randoms
{
    public sealed class XorRandom : Random, IRandom
    {
        private InternalXorRandom _random;

        public RandomState State => _random.State;

        /// <summary>
        /// Constructor.
        /// </summary>
        /// <remarks>
        /// Seed value is internal tick count.
        /// </remarks>
        public XorRandom()
        {
            _random = new InternalXorRandom(Seeder.GetSeed());
        }

        /// <summary>
        /// Constructor.
        /// </summary>
        /// <param name="seed">Random seed value.</param>
        public XorRandom(int seed)
        {
            _random = new InternalXorRandom(Seeder.Normalize(seed));
        }

        /// <summary>
        /// Constructor.
        /// </summary>
        /// <param name="state">Random state value.</param>
        public XorRandom(RandomState state)
        {
            _random = new InternalXorRandom(state);
        }

        /// <summary>
        /// Get next random value.
        /// </summary>
        /// <returns>32bit random value.</returns>
        public override int Next()
        {
            return _random.Next();
        }

        /// <summary>
        /// Get next random value.
        /// </summary>
        /// <param name="maxValue">Maximum value.</param>
        /// <returns>32bit random value.</returns>
        public override int Next(int maxValue)
        {
            return _random.Next(maxValue);
        }

        /// <summary>
        /// Get next random value.
        /// </summary>
        /// <param name="minValue">Minimum value.</param>
        /// <param name="maxValue">Maximum value.</param>
        /// <returns>32bit random value.</returns>
        public override int Next(int minValue, int maxValue)
        {
            return _random.Next(minValue, maxValue);
        }

        /// <summary>
        /// Get random values.
        /// </summary>
        /// <param name="buffer">Random value fill target.</param>
        public void NextValues(int[] buffer)
        {
            if (buffer == null)
            {
                throw new ArgumentNullException("buffer");
            }

            _random.NextValues(buffer);
        }

        /// <summary>
        /// Get random values.
        /// </summary>
        /// <param name="buffer">Random value fill target.</param>
        public override void NextBytes(byte[] buffer)
        {
            if (buffer == null)
            {
                throw new ArgumentNullException("buffer");
            }

            _random.NextBytes(buffer);
        }

        /// <summary>
        /// Get next random value.
        /// </summary>
        /// <returns>Floating point value.</returns>
        protected override double Sample()
        {
            return _random.Sample();
        }

        internal double InternalSample()
        {
            return _random.Sample();
        }

        /// <summary>
        /// Generate random sequence.
        /// </summary>
        /// <param name="count">Number of random values.</param>
        /// <returns>Random sequence.</returns>
        public static IEnumerable<int> Sequence(int count)
        {
            var r = new XorRandom();

            for (var index = 0; index < count; index++)
            {
                yield return r.Next();
            }
        }

        /// <summary>
        /// Generate random sequence.
        /// </summary>
        /// <param name="count">Number of random arrays.</param>
        /// <param name="bytes">Bytes on array.</param>
        /// <returns>Random sequence.</returns>
        public static IEnumerable<byte[]> BytesSequence(int count, int bytes)
        {
            var r = new XorRandom();

            for (var index = 0; index < count; index++)
            {
                var buffer = new byte[bytes];
                r.NextBytes(buffer);
                yield return buffer;
            }
        }

        /// <summary>
        /// Generate random sequence.
        /// </summary>
        /// <param name="count">Number of random arrays.</param>
        /// <param name="values">Values on array.</param>
        /// <returns>Random sequence.</returns>
        public static IEnumerable<int[]> ValuesSequence(int count, int values)
        {
            var r = new XorRandom();

            for (var index = 0; index < count; index++)
            {
                var buffer = new int[values];
                r.NextValues(buffer);
                yield return buffer;
            }
        }

        public IRandom Clone()
        {
            return new XorRandom(_random.State);
        }
    }
}