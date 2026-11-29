using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Zenject;
using Object = UnityEngine.Object;

namespace Gameson.Unity
{
    public class ObjectPool<T> : DisposableBase where T : MonoBehaviour
    {
        private readonly UnityEngine.Pool.ObjectPool<T> _itemsPool;
        private readonly HashSet<T> _activeItems = new();

        public ICollection<T> ActiveItems => _activeItems;

        public ObjectPool(T prefab, Transform parent, DiContainer diContainer = null)
        {
            _itemsPool = new UnityEngine.Pool.ObjectPool<T>(
                () =>
                {
                    var instance = Object.Instantiate(prefab, parent, false);
                    diContainer?.InjectGameObject(instance.gameObject);
                    return instance;
                },
                actionOnGet: item =>
                {
                    _activeItems.Add(item);
                    item.gameObject.SetActive(true);
                },
                actionOnRelease: item =>
                {
                    _activeItems.Remove(item);
                    item.gameObject.SetActive(false);
                    item.transform.SetParent(parent);
                },
                actionOnDestroy: item =>
                {
                    Object.Destroy(item.gameObject);
                });
        }

        protected override void OnDispose()
        {
            ReleaseActiveItems();

            _itemsPool.Dispose();

            base.OnDispose();
        }

        public T Get()
        {
            return _itemsPool.Get();
        }

        public void Release(T item)
        {
            _itemsPool.Release(item);
        }

        public void ReleaseActiveItems()
        {
            foreach (var itemWidget in _activeItems.ToArray())
                _itemsPool.Release(itemWidget);
        }
    }
}