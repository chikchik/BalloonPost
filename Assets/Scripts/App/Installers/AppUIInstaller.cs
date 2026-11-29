using Gameson.BalloonPost.App.UI;
using Gameson.UI;
using Zenject;

namespace Gameson.BalloonPost.App.Installers
{
    internal sealed class AppUIInstaller : MonoInstaller
    {
        public override void InstallBindings()
        {
            Container.BindInterfacesAndSelfTo<UIRoot>().FromComponentInNewPrefabResource("UI/UIRoot").AsSingle();
            Container.BindInterfacesTo<MonoDestructibleManager>().AsSingle();
            Container.BindInterfacesTo<UIViewManager>().AsSingle();
            Container.BindInitializableExecutionOrder<UIViewManager>(-100);
            Container.BindUIViewFromNewPrefabResource<LevelSelectionWindow>("UI/App/LevelSelectionWindow");
            Container.BindInterfacesAndSelfTo<LevelSelectionPresenter>().AsSingle();
            Container.BindUIViewFromNewPrefabResource<ScreenTransitionWindow>("UI/App/ScreenTransitionWindow");
            Container.BindInterfacesAndSelfTo<ScreenTransitionPresenter>().AsSingle();
        }
    }
}
