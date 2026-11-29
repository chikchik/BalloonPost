using System.Collections.Generic;
using UnityEngine;

namespace Gameson.UI
{
    public class UIRoot : MonoBehaviour, IMonoDestructible
    {
        [SerializeField] private Camera _cameraPrefab;

        private readonly Dictionary<string, Transform> _layers = new();

        public IReadOnlyDictionary<string, Transform> Layers => _layers;
        public Canvas Canvas { get; private set; }

        private void Awake()
        {
            DontDestroyOnLoad(gameObject);

            Canvas = GetComponent<Canvas>();

            if (_cameraPrefab != null)
            {
                Canvas.renderMode = RenderMode.ScreenSpaceCamera;
                Canvas.worldCamera = Object.Instantiate(_cameraPrefab);
                DontDestroyOnLoad(Canvas.worldCamera.gameObject);
            }

            ReadLayers();
        }

        public void Destroy()
        {
            if (Canvas.worldCamera != null)
            {
                Object.Destroy(Canvas.worldCamera.gameObject);
            }

            Object.Destroy(gameObject);
        }

        public void Add(IUIView view)
        {
            if (view is not UIView uiView)
                return;

            if (!_layers.TryGetValue(view.RootLayer, out var layerTransform))
                layerTransform = transform;

            uiView.transform.SetParent(layerTransform, false);
        }

        public T[] GetLayerViews<T>(string layer) where T : UIView
        {
            if (Layers.TryGetValue(layer, out var layerTransform))
            {
                return layerTransform.GetComponentsInChildren<T>();
            }

            return new T[] { };
        }

        private void ReadLayers()
        {
            var childTransforms = transform.GetComponentsInChildren<Transform>();
            foreach (var childTransform in childTransforms)
            {
                if (childTransform == transform)
                    continue;

                _layers.Add(childTransform.name, childTransform);
            }
        }
    }
}