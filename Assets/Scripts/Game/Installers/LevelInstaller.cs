using UnityEngine;
using Zenject;

namespace Gameson.BalloonPost.Game.Installers
{
    internal sealed class LevelInstaller : MonoInstaller
    {
        [SerializeField] private GameConfig _gameConfig;

        public override void InstallBindings() => Container.BindInstance(_gameConfig);
    }
}
