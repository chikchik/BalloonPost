using Gameson.UI;

namespace Gameson.BalloonPost.App.UI
{
    /// <summary>
    ///     База презентера окна: открытие и закрытие окна через презентер.
    /// </summary>
    public abstract class BaseUIWindowPresenter<TWindow> : BaseUIViewPresenter<TWindow> where TWindow : UIWindow
    {
        protected BaseUIWindowPresenter(TWindow window) : base(window)
        {
        }

        public virtual void Open()
        {
            View.Open();
        }

        public virtual void Close()
        {
            View.Close();
        }
    }
}
