using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Gameson
{
    public class DelayWork : ProgressableWork
    {
        private readonly float _delay;

        public DelayWork(float delay)
        {
            _delay = delay;
        }

        public override async UniTask Run()
        {
            float startTime = Time.time;

            while (Progress < 1f && !IsDisposed)
            {
                Progress = (Time.time - startTime) / _delay;

                await UniTask.WaitForEndOfFrame(cancellationToken: DisposeCancellationToken);
            }
        }
    }
}