using System;

namespace Gameson.Modules.Infrastructure.Randoms
{
    [Serializable]
    public struct RandomState
    {
        public uint seed;
        public uint seed0;
        public uint seed1;
        public uint seed2;
        public uint seed3;
    }
}