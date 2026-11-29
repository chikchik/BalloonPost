using Zenject;

namespace Gameson.BalloonPost.App.Installers
{
    internal sealed class AppInstaller : MonoInstaller
    {
        public override void InstallBindings()
        {
            Container.Bind<AppLoader>().AsSingle();
            Container.BindInterfacesTo<AppStates>().AsSingle();
            Container.BindInitializableExecutionOrder<AppStates>(10);
        }
    }
}
