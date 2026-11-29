using Cysharp.Threading.Tasks;
using System;
using UnityEngine;

namespace Gameson
{
    public class ActionWork : Work
    {
        private readonly Action _action;

        public ActionWork(Action action)
        {
            _action = action;
        }

        public override UniTask Run()
        {
            try
            {
                _action?.Invoke();
            }
            catch (Exception e) when (e is not OperationCanceledException)
            {
                Debug.LogException(e);
            }

            return UniTask.CompletedTask;
        }
    }
}