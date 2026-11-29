namespace Gameson
{
    public abstract class ProgressableWork : Work, IProgressableWork
    {
        public virtual float Progress { get; protected set; }
    }
}