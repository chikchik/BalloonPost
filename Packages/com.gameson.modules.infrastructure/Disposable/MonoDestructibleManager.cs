using System;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

namespace Gameson
{
    public class MonoDestructibleManager : IDisposable
    {
        private readonly List<IMonoDestructible> _destructibles;

        public MonoDestructibleManager(
            [Inject(Optional = true, Source = InjectSources.Local)]
            List<IMonoDestructible> destructibles)
        {
            _destructibles = destructibles;
        }

        public void Dispose()
        {
            foreach (var destructible in _destructibles)
            {
                if (destructible is MonoBehaviour monoBehaviour && monoBehaviour != null)
                {
                    destructible.Destroy();
                }
            }
        }
    }
}
