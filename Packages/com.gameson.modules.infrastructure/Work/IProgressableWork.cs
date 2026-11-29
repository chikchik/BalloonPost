namespace Gameson
{
    public interface IProgressableWork : IWork
    {
        float Progress { get; }
    }
}