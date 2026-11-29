using Gameson.Modules.Infrastructure.Randoms;

namespace VLab.System
{
    public static class RandomExtensions
    {
        public static bool TossCoin(this IRandom random) => random.Next(2) == 0;
    }
}