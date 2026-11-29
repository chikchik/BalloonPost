using Gameson.BalloonPost.Game.Levels;
using Gameson.BalloonPost.Shared.Levels;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Gameson.BalloonPost.Editor
{
    public sealed class LevelBuilderWindow : EditorWindow
    {
        private enum Tool { Select, Paint, Erase, Spawn, Delivery, Letter }
        private static readonly string[] ToolNames = { "Выбор", "Земля", "Ластик", "Старт", "Доставка", "Письмо" };
        private LevelCatalog _catalog;
        private LevelLayout _level;
        private SoftGround _ground;
        private Tool _tool;
        [SerializeField] private float _radius = 0.85f;
        private Vector2 _scroll;
        private Vector2 _previous;
        private int _strokeControl;

        [MenuItem("Tools/Balloon Post/Level Builder")]
        public static void Open() => GetWindow<LevelBuilderWindow>("Конструктор уровней");

        private void OnEnable()
        {
            minSize = new Vector2(275f, 285f);
            _catalog = AssetDatabase.LoadAssetAtPath<LevelCatalog>(LevelBuilderAssets.CatalogPath);
            SceneView.duringSceneGui += DuringSceneGUI;
            Undo.undoRedoPerformed += OnUndo;
        }

        private void OnDisable()
        {
            EndStroke();
            SceneView.duringSceneGui -= DuringSceneGUI;
            Undo.undoRedoPerformed -= OnUndo;
        }

        private void OnUndo()
        {
            if (_ground != null && _ground.isActiveAndEnabled)
                _ground.RefreshMesh();
            Repaint();
            SceneView.RepaintAll();
        }

        private void OnHierarchyChange() => Repaint();

        private void OnGUI()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                EditorGUILayout.HelpBox("Конструктор доступен в режиме редактирования.", MessageType.Info);
                return;
            }
            if (_catalog == null)
            {
                EditorGUILayout.HelpBox("Не найден каталог уровней.", MessageType.Error);
                return;
            }
            var stage = PrefabStageUtility.GetCurrentPrefabStage();
            var level = stage?.prefabContentsRoot?.GetComponent<LevelLayout>();
            if (_level != level)
            {
                EndStroke();
                _level = level;
                _ground = level != null ? level.GetComponentInChildren<SoftGround>() : null;
                _tool = Tool.Select;
            }

            _scroll = EditorGUILayout.BeginScrollView(_scroll);
            EditorGUILayout.LabelField("Маршруты", EditorStyles.boldLabel);
            using (new EditorGUILayout.HorizontalScope())
            {
                if (GUILayout.Button(_level == null ? "Открыть уровень…" : _level.name + "  ▾"))
                    ShowLevels();
                if (GUILayout.Button("Новый из шаблона", GUILayout.Width(142f)))
                    PrefabStageUtility.OpenPrefab(LevelBuilderAssets.CreateLevel(_catalog));
            }
            if (_level != null)
                DrawTools();
            else
                EditorGUILayout.HelpBox("Откройте маршрут для редактирования в окне Scene.", MessageType.Info);
            EditorGUILayout.EndScrollView();
        }

        private void ShowLevels()
        {
            var menu = new GenericMenu();
            for (int i = 0; i < _catalog.Levels.Count; i++)
            {
                var prefab = _catalog.Levels[i]?.LevelPrefab;
                if (prefab == null)
                    continue;
                string path = AssetDatabase.GetAssetPath(prefab);
                menu.AddItem(new GUIContent($"{i + 1}. {prefab.name}"), PrefabStageUtility.GetCurrentPrefabStage()?.assetPath == path,
                    () => PrefabStageUtility.OpenPrefab(path));
            }
            menu.ShowAsContext();
        }

        private void DrawTools()
        {
            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Инструмент в окне Scene", EditorStyles.boldLabel);
            var tool = (Tool)GUILayout.SelectionGrid((int)_tool, ToolNames, 3);
            if (tool != _tool)
            {
                EndStroke();
                _tool = tool;
                SceneView.RepaintAll();
            }
            if (_tool == Tool.Paint || _tool == Tool.Erase)
            {
                _radius = Mathf.Clamp(EditorGUILayout.FloatField("Радиус кисти", _radius), 0.05f, 30f);
                using (new EditorGUILayout.HorizontalScope())
                {
                    if (GUILayout.Button(_ground == null ? "Выбрать участок…" : _ground.name + "  ▾"))
                    {
                        var menu = new GenericMenu();
                        foreach (var patch in _level.GetComponentsInChildren<SoftGround>())
                            menu.AddItem(new GUIContent(patch.name), patch == _ground, () => _ground = patch);
                        if (menu.GetItemCount() == 0)
                            menu.AddDisabledItem(new GUIContent("Участков пока нет"));
                        menu.ShowAsContext();
                    }
                    if (GUILayout.Button("+ Участок", GUILayout.Width(90f)))
                        _ground = LevelBuilderAssets.AddGround(_level);
                }
                EditorGUILayout.HelpBox("Проведите левой кнопкой мыши. Первый мазок земли создаёт участок. Ctrl+Z отменяет весь мазок.", MessageType.Info);
            }
            else if (_tool != Tool.Select)
            {
                EditorGUILayout.HelpBox(_tool == Tool.Letter && _level.LetterCount >= LevelLayout.MaxLetters
                    ? "Все письма размещены. Переместите или удалите письмо в режиме выбора."
                    : "Щёлкните в окне Scene, чтобы разместить объект.", MessageType.Info);
            }
            if (_level.TryValidate(out int letters, out string error))
                EditorGUILayout.LabelField("Писем на маршруте", $"{letters} / {LevelLayout.MaxLetters}");
            else
                EditorGUILayout.HelpBox(error, MessageType.Error);
        }

        private void DuringSceneGUI(SceneView view)
        {
            if (_tool == Tool.Select || _level == null || EditorApplication.isPlayingOrWillChangePlaymode ||
                PrefabStageUtility.GetCurrentPrefabStage()?.prefabContentsRoot != _level.gameObject)
                return;
            var e = Event.current;
            int id = GUIUtility.GetControlID(FocusType.Passive);
            var type = e.GetTypeForControl(id);
            if (type == EventType.Ignore)
            {
                EndStroke();
                return;
            }
            if ((e.alt || Tools.viewToolActive) && _strokeControl != id)
                return;
            if (type == EventType.Layout)
                HandleUtility.AddDefaultControl(id);
            var ray = HandleUtility.GUIPointToWorldRay(e.mousePosition);
            if (!new Plane(Vector3.forward, _level.transform.position).Raycast(ray, out float distance))
                return;
            Vector3 point = ray.GetPoint(distance);
            bool brush = _tool == Tool.Paint || _tool == Tool.Erase;
            if (type == EventType.Repaint && brush)
            {
                using (new Handles.DrawingScope(_tool == Tool.Paint ? new Color(1f, 0.76f, 0.35f) : Color.cyan))
                    Handles.DrawWireDisc(point, Vector3.forward, _radius);
            }
            if (type == EventType.MouseMove || type == EventType.MouseDrag)
                view.Repaint();
            if (e.button != 0)
                return;
            if (type == EventType.MouseDown && HandleUtility.nearestControl == id)
            {
                if (brush)
                {
                    if (_ground == null && _tool == Tool.Paint)
                        _ground = LevelBuilderAssets.AddGround(_level);
                    if (_ground != null)
                    {
                        Undo.RegisterCompleteObjectUndo(_ground.Shape, "Мазок земли");
                        _strokeControl = GUIUtility.hotControl = id;
                        Paint(point, point);
                    }
                }
                else
                    PlaceMarker(point);
                e.Use();
            }
            else if (_strokeControl == id && (type == EventType.MouseDrag || type == EventType.MouseUp))
            {
                if (_previous != (Vector2)point)
                    Paint(_previous, point);
                if (type == EventType.MouseUp)
                    EndStroke();
                e.Use();
            }
        }

        private void Paint(Vector2 from, Vector2 to)
        {
            _ground.Stroke(from, to, _radius, _tool == Tool.Erase);
            PrefabUtility.RecordPrefabInstancePropertyModifications(_ground.Shape);
            EditorSceneManager.MarkSceneDirty(_level.gameObject.scene);
            _previous = to;
        }

        private void PlaceMarker(Vector3 point)
        {
            if (_tool == Tool.Letter)
            {
                if (_level.LetterCount < LevelLayout.MaxLetters)
                    LevelBuilderAssets.AddLetter(_level, point);
            }
            else
            {
                var marker = _tool == Tool.Spawn ? _level.SpawnPoint : _level.DeliveryZone?.transform;
                if (marker == null)
                    return;
                Undo.RecordObject(marker, "Переместить точку маршрута");
                point.z = marker.position.z;
                marker.position = point;
                PrefabUtility.RecordPrefabInstancePropertyModifications(marker);
            }
            Repaint();
        }

        private void EndStroke()
        {
            if (_strokeControl != 0 && GUIUtility.hotControl == _strokeControl)
                GUIUtility.hotControl = 0;
            _strokeControl = 0;
        }
    }
}
