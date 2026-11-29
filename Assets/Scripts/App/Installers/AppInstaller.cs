using Zenject;

namespace Gameson.BalloonPost.App.Installers
{
    public sealed class AppInstaller : MonoInstaller
    {
        public override void InstallBindings()
        {
            Container.BindInterfacesTo<AppStartup>().AsSingle();
        }
    }
}
