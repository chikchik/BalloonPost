using System.Collections.Generic;
using Zenject;

namespace Gameson.UI
{
    public class UIViewManager : IInitializable
    {
        private readonly UIRoot _root;
        private readonly List<IUIView> _views;

        public UIViewManager(
            [Inject] UIRoot root,
            [Inject(Optional = true, Source = InjectSources.Local)]
            List<IUIView> views)
        {
            _root = root;
            _views = views;
        }

        public void Initialize()
        {
            foreach (var view in _views)
            {
                if (view is UIView uiView)
                {
                    uiView.gameObject.SetActive(false);
                    _root.Add(uiView);
                }
            }
        }
    }
}