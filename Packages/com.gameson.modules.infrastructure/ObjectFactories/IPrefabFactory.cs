using UnityEngine;

namespace Gameson.Modules.Infrastructure.ObjectFactories
{
    public interface IPrefabFactory
    {
        GameObject Instantiate(Object prefab);

        GameObject Instantiate(Object prefab, Transform parent);

        GameObject Instantiate(Object prefab, Vector3 position, Quaternion rotation, Transform parent = null);

        T Instantiate<T>(T prefab) where T : Object;

        T Instantiate<T>(T prefab, Transform parent) where T : Object;

        T Instantiate<T>(T prefab, Vector3 position, Quaternion rotation, Transform parent = null) where T : Object;
    }
}