using Sirenix.OdinInspector;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using Object = UnityEngine.Object;

namespace Gameson.UI
{
    public interface IUIView
    {
        event Action VisibleChanged;

        string RootLayer { get; }
        bool Visible { get; }
    }

    public class UIView : UIBehaviour, IUIView, IMonoDestructible
    {
        public event Action VisibleChanged;

        [SerializeField]
        [ValueDropdown("GetLayers", ExpandAllMenuItems = true, AppendNextDrawer = true)]
        private string _rootLayer;

        public string RootLayer => _rootLayer;
        public bool Visible => gameObject.activeSelf;

        public void Destroy()
        {
            Object.Destroy(gameObject);

            VisibleChanged = null;
        }

        protected override void OnEnable()
        {
            base.OnEnable();

            VisibleChanged?.Invoke();
        }

        protected override void OnDisable()
        {
            VisibleChanged?.Invoke();

            base.OnDisable();
        }

#if UNITY_EDITOR

        private static UIRoot _uiRootPrefab;

        private IEnumerable GetLayers()
        {
            if (_uiRootPrefab == null)
            {
                string[] guids = UnityEditor.AssetDatabase.FindAssets("UIRoot");
                if (guids.Length > 0)
                {
                    _uiRootPrefab = UnityEditor.AssetDatabase.LoadAssetAtPath<UIRoot>(UnityEditor.AssetDatabase.GUIDToAssetPath(guids[0]));
                }
            }

            if (_uiRootPrefab != null)
            {
                foreach (Transform childTransform in _uiRootPrefab.transform)
                {
                    foreach (var valueDropdownItem in EnumerateTransformDropdownItems(childTransform, string.Empty))
                    {
                        yield return valueDropdownItem;
                    }
                }
            }
        }

        private IEnumerable<ValueDropdownItem> EnumerateTransformDropdownItems(Transform transform, string path)
        {
            string transformPath = string.IsNullOrEmpty(path) ? transform.name : path + "/" + transform.name;
            yield return new ValueDropdownItem(transformPath, transform.name);

            for (int i = 0; i < transform.childCount; i++)
            {
                foreach (var childDropdownItem in EnumerateTransformDropdownItems(transform.GetChild(i), transformPath))
                {
                    yield return childDropdownItem;
                }
            }
        }

#endif
    }
}