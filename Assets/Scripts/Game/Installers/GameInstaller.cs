using Gameson.BalloonPost.App;
using Gameson.BalloonPost.Game.Camera;
using Gameson.BalloonPost.Game.Levels;
using UnityEngine;
using Zenject;

namespace Gameson.BalloonPost.Game.Installers
{
    internal sealed class GameInstaller : MonoInstaller
    {
        [SerializeField] private GameView _gameViewPrefab;

        public override void InstallBindings()
        {
            Container.Bind<GameView>().FromComponentInNewPrefab(_gameViewPrefab).AsSingle();
            Container.Bind<IGameLoader>().To<GameLoader>().AsSingle();
            Container.Bind<GameInitializer>().AsSingle();
            Container.BindInterfacesAndSelfTo<CameraStackController>().AsSingle();
            Container.BindInterfacesAndSelfTo<LevelFlow>().AsSingle();
        }
    }
}
