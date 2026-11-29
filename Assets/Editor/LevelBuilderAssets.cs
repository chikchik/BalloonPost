using System;
using System.IO;
using Gameson.BalloonPost.Game.Levels;
using Gameson.BalloonPost.Shared.Levels;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Gameson.BalloonPost.Editor
{
    internal static class LevelBuilderAssets
    {
        private const string PrefabFolder = "Assets/Content/Prefabs/Levels/";
        private const string ConfigFolder = "Assets/Content/Game/Levels/";
        internal const string CatalogPath = ConfigFolder + "LevelCatalog.asset";
        private const string TemplatePath = PrefabFolder + "LevelTemplate.prefab";
        private const string LetterPath = "Assets/Content/Prefabs/Letter.prefab";
        private const string GroundMaterialPath = "Assets/Content/Game/SoftGround.mat";

        internal static string CreateLevel(LevelCatalog catalog)
        {
            var template = RequireAsset<GameObject>(TemplatePath);
            int number = catalog.Levels.Count + 1;
            string prefabPath;
            string configPath;
            do
            {
                string name = $"Level{number++:00}";
                prefabPath = PrefabFolder + name + ".prefab";
                configPath = ConfigFolder + name + ".asset";
            }
            while (File.Exists(prefabPath) || File.Exists(configPath));

            var scene = EditorSceneManager.NewPreviewScene();
            try
            {
                var instance = (GameObject)PrefabUtility.InstantiatePrefab(template, scene);
                instance.name = Path.GetFileNameWithoutExtension(prefabPath);
                var prefab = PrefabUtility.SaveAsPrefabAsset(instance, prefabPath, out bool saved);
                if (!saved)
                    throw new InvalidOperationException("Не удалось сохранить вариант префаба.");
                var config = ScriptableObject.CreateInstance<LevelConfig>();
                var configData = new SerializedObject(config);
                configData.FindProperty("_levelPrefab").objectReferenceValue = prefab.GetComponent<LevelLayout>();
                configData.ApplyModifiedPropertiesWithoutUndo();
                AssetDatabase.CreateAsset(config, configPath);

                var catalogData = new SerializedObject(catalog);
                var levels = catalogData.FindProperty("_levels");
                int index = levels.arraySize++;
                levels.GetArrayElementAtIndex(index).objectReferenceValue = config;
                catalogData.ApplyModifiedProperties();
                AssetDatabase.SaveAssetIfDirty(catalog);
                return prefabPath;
            }
            catch
            {
                AssetDatabase.DeleteAsset(configPath);
                AssetDatabase.DeleteAsset(prefabPath);
                throw;
            }
            finally
            {
                EditorSceneManager.ClosePreviewScene(scene);
            }
        }

        internal static SoftGround AddGround(LevelLayout level)
        {
            var material = RequireAsset<Material>(GroundMaterialPath);
            var go = new GameObject(GameObjectUtility.GetUniqueNameForSibling(level.transform, "Soft Ground"));
            SceneManager.MoveGameObjectToScene(go, level.gameObject.scene);
            go.transform.SetParent(level.transform, false);
            var shape = go.AddComponent<PolygonCollider2D>();
            shape.pathCount = 0;
            var ground = go.AddComponent<SoftGround>();
            var renderer = go.GetComponent<MeshRenderer>();
            renderer.sharedMaterial = material;
            renderer.sortingOrder = -1;
            Undo.RegisterCreatedObjectUndo(go, "Добавить участок земли");
            return ground;
        }

        internal static void AddLetter(LevelLayout level, Vector2 point)
        {
            var prefab = RequireAsset<GameObject>(LetterPath);
            var parent = level.transform.Find("Letters") ?? level.transform;
            var letter = (GameObject)PrefabUtility.InstantiatePrefab(prefab, parent);
            letter.transform.position = new Vector3(point.x, point.y, parent.position.z);
            PrefabUtility.RecordPrefabInstancePropertyModifications(letter.transform);
            Undo.RegisterCreatedObjectUndo(letter, "Добавить письмо");
        }

        private static T RequireAsset<T>(string path) where T : UnityEngine.Object
        {
            var asset = AssetDatabase.LoadAssetAtPath<T>(path);
            if (asset == null)
                throw new InvalidOperationException($"Не найден ресурс {path}.");
            return asset;
        }
    }
}
