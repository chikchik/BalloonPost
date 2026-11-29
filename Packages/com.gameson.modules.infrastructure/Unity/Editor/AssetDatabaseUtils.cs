using System.Linq;
using UnityEditor;

namespace Gameson.Unity.Editor
{
    public static class AssetDatabaseUtils
    {
        public static T FindAsset<T>() where T : UnityEngine.Object
        {
            return AssetDatabase.FindAssets($"t:{typeof(T).Name}", new[] { "Assets", "Packages" })
                .Select(guid => AssetDatabase.LoadAssetAtPath<T>(AssetDatabase.GUIDToAssetPath(guid)))
                .FirstOrDefault();
        }

        public static T FindAsset<T>(string name) where T : UnityEngine.Object
        {
            return AssetDatabase.FindAssets($"t:{typeof(T).Name}" + (string.IsNullOrEmpty(name) ? string.Empty : $" {name}", new[] { "Assets", "Packages" }))
                .Select(guid => AssetDatabase.LoadAssetAtPath<T>(AssetDatabase.GUIDToAssetPath(guid)))
                .FirstOrDefault();
        }

        public static T[] FindAssets<T>(string name = null) where T : UnityEngine.Object
        {
            return AssetDatabase.FindAssets($"t:{typeof(T).Name}" + (string.IsNullOrEmpty(name) ? string.Empty : $" {name}", new[] { "Assets", "Packages" }))
                .Select(guid => AssetDatabase.LoadAssetAtPath<T>(AssetDatabase.GUIDToAssetPath(guid)))
                .ToArray();
        }
    }
}