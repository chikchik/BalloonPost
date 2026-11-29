using System.Collections.Generic;
using UnityEngine;
using Zenject;

namespace Gameson.Modules.Infrastructure.ObjectFactories
{
    public sealed class ZenjectObjectFactory : IObjectFactory, IComponentFactory, IPrefabFactory
    {
        private readonly DiContainer _diContainer;

        public ZenjectObjectFactory(DiContainer diContainer)
        {
            _diContainer = diContainer;
        }

        T IObjectFactory.Instantiate<T>() => _diContainer.Instantiate<T>();

        T IObjectFactory.Instantiate<T>(IEnumerable<object> ctorArgs) => _diContainer.Instantiate<T>(ctorArgs);

        T IComponentFactory.Instantiate<T>(GameObject target) => _diContainer.InstantiateComponent<T>(target);

        T IComponentFactory.Instantiate<T>(GameObject target, IEnumerable<object> ctorArgs) =>
            _diContainer.InstantiateComponent<T>(target, ctorArgs);

        GameObject IPrefabFactory.Instantiate(Object prefab) => _diContainer.InstantiatePrefab(prefab);

        GameObject IPrefabFactory.Instantiate(Object prefab, Transform parent) =>
            _diContainer.InstantiatePrefab(prefab, parent);

        GameObject IPrefabFactory.Instantiate(Object prefab, Vector3 position, Quaternion rotation, Transform parent) =>
            _diContainer.InstantiatePrefab(prefab, position, rotation, parent);

        T IPrefabFactory.Instantiate<T>(T prefab) => _diContainer.InstantiatePrefabForComponent<T>(prefab);

        T IPrefabFactory.Instantiate<T>(T prefab, Transform parent) =>
            _diContainer.InstantiatePrefabForComponent<T>(prefab, parent);

        T IPrefabFactory.Instantiate<T>(T prefab, Vector3 position, Quaternion rotation, Transform parent) =>
            _diContainer.InstantiatePrefabForComponent<T>(prefab, position, rotation, parent);
    }
}