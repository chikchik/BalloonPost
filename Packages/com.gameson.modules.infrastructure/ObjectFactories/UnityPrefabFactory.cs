using UnityEngine;

namespace Gameson.Modules.Infrastructure.ObjectFactories
{
    public sealed class UnityPrefabFactory : IPrefabFactory
    {
        GameObject IPrefabFactory.Instantiate(Object prefab) =>
            (GameObject)Object.Instantiate(prefab);

        GameObject IPrefabFactory.Instantiate(Object prefab, Transform parent) =>
            (GameObject)Object.Instantiate(prefab, parent);

        GameObject IPrefabFactory.Instantiate(Object prefab, Vector3 position, Quaternion rotation, Transform parent) =>
            (GameObject)Object.Instantiate(prefab, position, rotation, parent);

        T IPrefabFactory.Instantiate<T>(T prefab) => Object.Instantiate(prefab);

        T IPrefabFactory.Instantiate<T>(T prefab, Transform parent) => Object.Instantiate(prefab, parent);

        T IPrefabFactory.Instantiate<T>(T prefab, Vector3 position, Quaternion rotation, Transform parent) => Object.Instantiate(prefab, position, rotation, parent);
    }
}