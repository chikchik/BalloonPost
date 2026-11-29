using System;

namespace Gameson
{
    public interface IObservableDisposable : IDisposable
    {
        event Action<IObservableDisposable> Disposed;
    }

    public interface IObservableDisposable<out T> : IObservableDisposable
    {
        T Value { get; }
    }
}