using System;
using Gameson.UI;
using UnityEngine.Rendering.Universal;

namespace Gameson.BalloonPost.Game.Camera
{
    internal sealed class CameraStackController : IDisposable
    {
        private readonly GameView _gameView;
        private readonly UIRoot _ui;
        private UniversalAdditionalCameraData _world;
        private UniversalAdditionalCameraData _overlay;

        public CameraStackController(GameView gameView, UIRoot ui)
        {
            _gameView = gameView;
            _ui = ui;
        }

        public void Init()
        {
            _world = _gameView.Camera.GetUniversalAdditionalCameraData();
            _overlay = _ui.Canvas.worldCamera.GetUniversalAdditionalCameraData();
            _overlay.renderType = CameraRenderType.Overlay;
            _world.cameraStack.Add(_ui.Canvas.worldCamera);
        }

        public void Dispose()
        {
            if (_overlay == null)
                return;

            if (_world != null)
                _world.cameraStack.Remove(_ui.Canvas.worldCamera);
            _overlay.renderType = CameraRenderType.Base;
        }
    }
}
