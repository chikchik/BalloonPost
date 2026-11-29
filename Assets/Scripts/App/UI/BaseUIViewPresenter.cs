using Gameson.UI;
using Zenject;

namespace Gameson.BalloonPost.App.UI
{
    /// <summary>
    ///     База презентера UI-вьюхи: держит вьюху и отслеживает её видимость.
    /// </summary>
    /// <remarks>
    ///     Наследники подписываются в <see cref="Initialize" /> (вызывает Zenject через <see cref="IInitializable" />)
    ///     и отписываются в <c>OnDispose</c>.
    /// </remarks>
    public abstract class BaseUIViewPresenter<TView> : DisposableBase, IInitializable where TView : UIView
    {
        public bool Visible => View.Visible;

        protected TView View { get; }

        protected BaseUIViewPresenter(TView view)
        {
            View = view;
        }

        protected override void OnDispose()
        {
            View.VisibleChanged -= OnVisibleChanged;

            base.OnDispose();
        }

        void IInitializable.Initialize()
        {
            Initialize();
        }

        /// <summary>
        ///     Подписки презентера; наследник вызывает <c>base.Initialize()</c> первым.
        /// </summary>
        protected virtual void Initialize()
        {
            View.VisibleChanged += OnVisibleChanged;
        }

        protected virtual void OnVisibleChanged()
        {
        }
    }
}
