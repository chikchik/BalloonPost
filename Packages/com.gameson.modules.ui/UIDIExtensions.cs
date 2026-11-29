using Zenject;

namespace Gameson.UI
{
    public static class UIDIExtensions
    {
        public static ConcreteIdArgConditionCopyNonLazyBinder BindUIViewFromNewPrefabResource<T>(
            this DiContainer container, string resourcePath) where T : UIView
        {
            return container.BindInterfacesAndSelfTo<T>().FromComponentInNewPrefabResource(resourcePath).AsSingle();
        }
    }
}