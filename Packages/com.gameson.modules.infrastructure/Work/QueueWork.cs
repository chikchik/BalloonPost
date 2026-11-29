using Cysharp.Threading.Tasks;
using System;
using System.Collections.Generic;

namespace Gameson
{
    public class QueueWork : Work
    {
        private readonly Queue<IWork> _works = new();

        private bool _isRunning;

        public bool IsRunning => _isRunning;

        protected override void OnDispose()
        {
            while (_works.Count > 0)
            {
                var work = _works.Dequeue();
                if (work is IDisposable disposableWork)
                    disposableWork.Dispose();
            }

            _works.Clear();

            base.OnDispose();
        }

        public override async UniTask Run()
        {
            if (_isRunning)
                return;

            _isRunning = true;

            while (_works.Count > 0 && !IsDisposed)
            {
                var work = _works.Peek();
                await work.Run();
                _works.Dequeue();
            }

            _isRunning = false;
        }

        public QueueWork AddWork(IWork work)
        {
            _works.Enqueue(work);

            return this;
        }
    }
}