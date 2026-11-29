using Cysharp.Threading.Tasks;
using System;
using System.Collections.Generic;

namespace Gameson
{
    public static class TaskExtensions
    {
        public static async UniTask OnComplete(this UniTask task, Action callback)
        {
            await task;

            callback?.Invoke();
        }

        public static async void OnComplete<T>(this UniTask<T> task, Action<T> callback)
        {
            await task;

            callback?.Invoke(task.GetAwaiter().GetResult());
        }

        public static bool IsAllCompleted(this IEnumerable<UniTask> tasks)
        {
            foreach (var task in tasks)
                if (task.Status == UniTaskStatus.Pending)
                    return false;
            return true;
        }
    }
}