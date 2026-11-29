using Gameson.BalloonPost.Shared.Levels;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Gameson.BalloonPost.Editor
{
    [CustomEditor(typeof(LevelLayout))]
    public sealed class LevelLayoutEditor : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();
            var level = (LevelLayout)target;
            if (level.TryValidate(out int letters, out string error))
                EditorGUILayout.LabelField("Писем на маршруте", $"{letters} / {LevelLayout.MaxLetters}");
            else
                EditorGUILayout.HelpBox(error, MessageType.Error);
            if (GUILayout.Button("Открыть конструктор уровней"))
            {
                if (EditorUtility.IsPersistent(level))
                    PrefabStageUtility.OpenPrefab(AssetDatabase.GetAssetPath(level));
                LevelBuilderWindow.Open();
            }
        }
    }
}
