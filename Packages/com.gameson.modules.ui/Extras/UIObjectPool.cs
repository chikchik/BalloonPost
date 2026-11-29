using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Pool;
using Zenject;
using Object = UnityEngine.Object;

namespace Gameson.UI.Extras
{
    public class UIObjectPool<T> : DisposableBase where T : MonoBehaviour
    {
        private readonly ObjectPool<T> _itemsPool;
        private readonly HashSet<T> _activeItems = new();

        public ICollection<T> ActiveItems => _activeItems;

        public UIObjectPool(T prefab, Transform parent, DiContainer diContainer = null)
        {
            _itemsPool = new ObjectPool<T>(
                () =>
                {
                    var instance = Object.Instantiate(prefab, parent, false);
                    diContainer?.InjectGameObject(instance.gameObject);
                    return instance;
                },
                actionOnGet: item =>
                {
                    _activeItems.Add(item);
                    item.transform.SetAsLastSibling();
                    item.gameObject.SetActive(true);
                },
                actionOnRelease: item =>
                {
                    _activeItems.Remove(item);
                    item.gameObject.SetActive(false);
                },
                actionOnDestroy: item =>
                {
                    Object.Destroy(item.gameObject);
                });

            if (prefab.transform.parent != null)
                prefab.gameObject.SetActive(false);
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

        public void ReleaseActiveItems()
        {
            foreach (var item in _activeItems.ToArray())
                _itemsPool.Release(item);
        }

        public void ReleaseItem(T item)
        {
            _itemsPool.Release(item);
        }
    }
}