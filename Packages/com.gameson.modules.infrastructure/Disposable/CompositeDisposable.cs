using System;
using System.Collections.Generic;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Gameson
{
    public class CompositeDisposable : IDisposable
    {
        private List<IDisposable> disposables;
        private List<IDisposable> Disposables => disposables ??= new List<IDisposable>();

        private abstract class DisposableBase<T> : IObservableDisposable<T>
        {
            public event Action<IObservableDisposable> Disposed;
            public T Value => InnerObject;

            private bool _isDisposed;
            protected T InnerObject;

            public void Dispose()
            {
                if (_isDisposed)
                {
                    return;
                }

                OnDispose();

                _isDisposed = true;
                Disposed?.Invoke(this);
            }

            protected abstract void OnDispose();
        }

        private class DisposableAction : DisposableBase<Action>
        {
            public DisposableAction(Action disposeAction)
            {
                InnerObject = disposeAction;
            }

            protected override void OnDispose()
            {
                InnerObject?.Invoke();
                InnerObject = null;
            }
        }

        private class DisposableGameObject : DisposableBase<GameObject>
        {
            public DisposableGameObject(GameObject gameObject)
            {
                InnerObject = gameObject;
            }

            protected override void OnDispose()
            {
                Object.Destroy(InnerObject);
                InnerObject = null;
            }
        }

        public bool IsDisposed { get; private set; }

        public IDisposable Add(IDisposable disposable)
        {
            if (IsDisposed)
            {
                Debug.LogError("Try to add to disposed object");
                return null;
            }

            Disposables.Add(disposable);
            return disposable;
        }

        public IObservableDisposable Add(Action disposeAction)
        {
            if (IsDisposed)
            {
                Debug.LogError("Try to add to disposed object");
                return null;
            }

            var disposable = new DisposableAction(disposeAction);

            Disposables.Add(disposable);

            return disposable;
        }

        public IObservableDisposable Add(GameObject gameObject)
        {
            if (IsDisposed)
            {
                Debug.LogError("Try to add to disposed object");
                return null;
            }

            var disposable = new DisposableGameObject(gameObject);
            Disposables.Add(disposable);

            return disposable;
        }

        public void Remove(IDisposable disposable)
        {
            disposables?.Remove(disposable);
        }

        public void Dispose()
        {
            if (IsDisposed)
            {
                Debug.LogError("Try to dispose disposed composite object");
                return;
            }

            if (disposables != null)
            {
                while (disposables.Count > 0)
                {
                    var current = disposables[disposables.Count - 1];
                    current.Dispose();
                    if (disposables.Count > 0 && Equals(disposables[disposables.Count - 1], current))
                    {
                        disposables.RemoveAt(disposables.Count - 1);
                    }
                }
            }

            IsDisposed = true;
        }
    }
}