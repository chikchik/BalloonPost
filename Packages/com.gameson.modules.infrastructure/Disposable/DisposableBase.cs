using System;
using System.Threading;
using UnityEngine;

namespace Gameson
{
    public abstract class DisposableBase : IObservableDisposable
    {
        public event Action<IObservableDisposable> Disposed;

        private CompositeDisposable CompositeDisposable => compositeDisposable ??= new CompositeDisposable();
        private CancellationTokenSource _cancellationTokenSource;

        public bool IsDisposed => CompositeDisposable.IsDisposed;
        public CancellationToken DisposeCancellationToken => (_cancellationTokenSource ??= new CancellationTokenSource()).Token;

        private CompositeDisposable compositeDisposable;
        private bool _disposing;

        protected IDisposable AddDisposable(IDisposable disposable)
        {
            if (disposable is IObservableDisposable observableDisposable)
            {
                observableDisposable.Disposed += HandleDisposed;
            }

            return CompositeDisposable.Add(disposable);
        }

        protected T AddDisposable<T>(T observableDisposable) where T : IObservableDisposable
        {
            observableDisposable.Disposed += HandleDisposed;
            CompositeDisposable.Add(observableDisposable);
            return observableDisposable;
        }

        protected IObservableDisposable AddDisposable(Action disposeAction)
        {
            var disposable = CompositeDisposable.Add(disposeAction);
            disposable.Disposed += HandleDisposed;
            return disposable;
        }

        protected IObservableDisposable AddDisposable(GameObject gameObject)
        {
            var disposable = CompositeDisposable.Add(gameObject);
            disposable.Disposed += HandleDisposed;
            return disposable;
        }

        protected void RemoveDisposable(IDisposable disposable)
        {
            CompositeDisposable.Remove(disposable);
        }

        public void Dispose()
        {
            _disposing = true;

            if (CompositeDisposable.IsDisposed)
            {
                Debug.LogError($"Object already disposed {GetType()} ");
                return;
            }

            compositeDisposable.Dispose();

            _cancellationTokenSource?.Cancel();

            OnDispose();

            Disposed?.Invoke(this);

            _disposing = false;
        }

        protected virtual void OnDispose()
        { }

        private void HandleDisposed(IObservableDisposable observableDisposable)
        {
            if (_disposing)
            {
                return;
            }

            RemoveDisposable(observableDisposable);
        }
    }
}