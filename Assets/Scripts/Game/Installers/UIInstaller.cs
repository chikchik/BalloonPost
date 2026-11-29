using Gameson.BalloonPost.Game.UI;
using Gameson.UI;
using Zenject;

namespace Gameson.BalloonPost.Game.Installers
{
    public sealed class UIInstaller : MonoInstaller
    {
        public override void InstallBindings()
        {
            Container.BindInterfacesTo<UIViewManager>().AsSingle();
            Container.BindInitializableExecutionOrder<UIViewManager>(-100);
            Container.BindInterfacesTo<MonoDestructibleManager>().AsSingle();

            Container.BindUIViewFromNewPrefabResource<FlightHudView>("UI/Game/FlightHudView");
            Container.BindInterfacesTo<FlightHudPresenter>().AsSingle();
            Container.BindUIViewFromNewPrefabResource<DeliveryWindow>("UI/Game/DeliveryWindow");
            Container.BindInterfacesTo<DeliveryPresenter>().AsSingle();
        }
    }
}
