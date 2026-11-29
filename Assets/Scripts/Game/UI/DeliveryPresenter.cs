using Gameson.BalloonPost.App;
using Gameson.BalloonPost.App.UI;
using Gameson.BalloonPost.Game.Levels;

namespace Gameson.BalloonPost.Game.UI
{
    internal sealed class DeliveryPresenter : BaseUIWindowPresenter<DeliveryWindow>
    {
        private readonly LevelFlow _flow;
        private readonly IAppStates _app;

        public DeliveryPresenter(DeliveryWindow view, LevelFlow flow, IAppStates app) : base(view)
        {
            _flow = flow;
            _app = app;
        }

        protected override void Initialize()
        {
            base.Initialize();
            View.MenuButton.onClick.AddListener(_app.ReturnToMenu);
            View.RetryButton.onClick.AddListener(_app.RestartLevel);
            _flow.StateChanged += Refresh;
            Refresh();
        }

        protected override void OnDispose()
        {
            _flow.StateChanged -= Refresh;
            View.MenuButton.onClick.RemoveListener(_app.ReturnToMenu);
            View.RetryButton.onClick.RemoveListener(_app.RestartLevel);
            base.OnDispose();
        }

        private void Refresh()
        {
            if (_flow.State == FlightState.Delivered)
            {
                View.SetResult(_flow.Number, _flow.Collected, _flow.Total);
                Open();
            }
            else
            {
                Close();
            }
        }
    }
}
