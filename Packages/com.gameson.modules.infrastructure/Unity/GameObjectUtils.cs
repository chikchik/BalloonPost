using UnityEngine;

namespace Gameson.Unity
{
    public static class GameObjectUtils
    {
        public static void SetLayerRecursive(GameObject gameObject, int layer)
        {
            var children = gameObject.GetComponentsInChildren<Transform>();
            foreach (var child in children)
                child.gameObject.layer = layer;
        }
    }
}