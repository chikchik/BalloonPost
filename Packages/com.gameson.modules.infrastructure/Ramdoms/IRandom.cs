namespace Gameson.Modules.Infrastructure.Randoms
{
    public interface IRandom
    {
        RandomState State { get; }

        int Next();

        int Next(int maxValue);

        int Next(int minValue, int maxValue);

        double NextDouble();

        IRandom Clone();
    }
}