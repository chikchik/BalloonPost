using Cysharp.Threading.Tasks;
using System;
using System.Threading;
using UnityEngine;

namespace Gameson
{
    public class AsyncActionWork : Work
    {
        private Func<CancellationToken, UniTask> _action;

        public AsyncActionWork(Func<CancellationToken, UniTask> action)
        {
            _action = action;
        }

        protected override void OnDispose()
        {
            _action = null;

            base.OnDispose();
        }

        public override UniTask Run()
        {
            try
            {
                return _action != null
                    ? _action.Invoke(DisposeCancellationToken)
                    : UniTask.CompletedTask;
            }
            catch (Exception e) when (e is not OperationCanceledException)
            {
                Debug.LogException(e);
            }

            return UniTask.CompletedTask;
        }
    }
}