using Cysharp.Threading.Tasks;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Gameson
{
    public class ComplexProgressableWork : ProgressableWork
    {
        private readonly bool _parallel;
        private readonly List<KeyValuePair<IWork, float>> _works = new();
        private float _sumWeight;

        public override float Progress
        {
            get
            {
                if (_sumWeight == 0f)
                    return 0f;

                float sumProgress = 0f;
                foreach (var (work, weight) in _works)
                {
                    if (work is IProgressableWork progressableWork)
                    {
                        float relativeWeight = weight / _sumWeight;
                        float relativeProgress = Mathf.Lerp(0f, relativeWeight, progressableWork.Progress);

                        sumProgress += relativeProgress;
                    }
                }

                return sumProgress;
            }

            protected set
            {
                base.Progress = value;
            }
        }

        public ComplexProgressableWork(bool parallel)
        {
            _parallel = parallel;
        }

        protected override void OnDispose()
        {
            foreach (var (work, _) in _works)
                if (work is IDisposable disposableWork)
                    disposableWork.Dispose();

            base.OnDispose();
        }

        public override async UniTask Run()
        {
            if (_parallel)
            {
                var tasks = new List<UniTask>();
                foreach (var (work, _) in _works)
                    tasks.Add(work.Run());

                await UniTask.WaitUntil(() => tasks.IsAllCompleted(), cancellationToken: DisposeCancellationToken);
                tasks.Clear();
            }
            else
            {
                foreach (var (work, _) in _works)
                    await work.Run();
            }

            Progress = 1f;
        }

        public ComplexProgressableWork AddWork(IWork work)
        {
            _works.Add(new(work, 0f));

            return this;
        }

        public ComplexProgressableWork AddWork(IProgressableWork work, float weight)
        {
            _sumWeight += weight;

            _works.Add(new(work, weight));

            return this;
        }
    }
}