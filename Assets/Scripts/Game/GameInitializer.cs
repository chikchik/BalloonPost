using System;
using Gameson.BalloonPost.App;
using Gameson.BalloonPost.Game.Camera;
using Gameson.BalloonPost.Game.Levels;
using Gameson.BalloonPost.Shared.Levels;
using UnityEngine;
using Zenject;

namespace Gameson.BalloonPost.Game
{
    internal sealed class GameInitializer
    {
        private readonly DiContainer _container;
        private readonly LevelsService _levels;
        private readonly GameView _view;
        private readonly PostalBalloon _balloonPrefab;
        private readonly CameraStackController _cameras;
        private readonly LevelFlow _flow;
        private readonly GameConfig _config;

        public GameInitializer(DiContainer container, LevelsService levels, GameView view,
            PostalBalloon balloonPrefab, CameraStackController cameras, LevelFlow flow, GameConfig config)
        {
            _container = container;
            _levels = levels;
            _view = view;
            _balloonPrefab = balloonPrefab;
            _cameras = cameras;
            _flow = flow;
            _config = config;
        }

        public void Init(int number)
        {
            var prefab = _levels.GetLevel(number).LevelPrefab;
            if (prefab == null)
                throw new InvalidOperationException("Укажите префаб в конфиге уровня.");
            if (!prefab.TryValidate(out int total, out string error))
                throw new InvalidOperationException(error);

            _cameras.Init();
            var layout = _container.InstantiatePrefabForComponent<LevelLayout>(prefab, _view.transform);
            var balloon = _container.InstantiatePrefabForComponent<PostalBalloon>(_balloonPrefab,
                layout.SpawnPoint.position, Quaternion.identity, layout.transform);
            _flow.Prepare(number, total, layout, balloon);
            var ground = layout.GetComponentsInChildren<SoftGround>();
            if (ground.Length > 0)
                layout.gameObject.AddComponent<GroundDigInput>().Init(ground, _view.Camera, _flow, _config.DigRadius);
        }
    }
}
