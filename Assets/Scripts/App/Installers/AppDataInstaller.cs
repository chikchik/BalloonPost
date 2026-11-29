using Gameson.BalloonPost.Shared.Levels;
using UnityEngine;
using Zenject;

namespace Gameson.BalloonPost.App.Installers
{
    internal sealed class AppDataInstaller : MonoInstaller
    {
        [SerializeField] private LevelCatalog _catalog;

        public override void InstallBindings()
        {
            Container.BindInstance(_catalog);
            Container.Bind<LevelsService>().AsSingle();
        }
    }
}
