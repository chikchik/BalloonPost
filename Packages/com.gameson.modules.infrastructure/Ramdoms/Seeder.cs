using System;
using System.Threading;

namespace Gameson.Modules.Infrastructure.Randoms
{
    internal static class Seeder
    {
        private static int _seedIndex;

        public static uint GetSeed()
        {
            var tick = (uint)Environment.TickCount;

            uint useed;
            do
            {
                var seedIndex = (uint)Interlocked.Increment(ref _seedIndex);
                useed = tick + seedIndex;
            }
            while (useed == 0);

            return useed;
        }

        public static uint Normalize(int seed)
        {
            return (uint)(seed == 0 ? int.MaxValue : seed);
        }
    }
}