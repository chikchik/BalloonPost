using Gameson.BalloonPost.App;
using Gameson.BalloonPost.App.UI;
using Gameson.BalloonPost.Game.Levels;

namespace Gameson.BalloonPost.Game.UI
{
    internal sealed class FlightHudPresenter : BaseUIViewPresenter<FlightHudView>
    {
        private readonly LevelFlow _flow;
        private readonly IAppStates _app;

        public FlightHudPresenter(FlightHudView view, LevelFlow flow, IAppStates app) : base(view)
        {
            _flow = flow;
            _app = app;
        }

        protected override void Initialize()
        {
            base.Initialize();
            View.LaunchButton.onClick.AddListener(_flow.Launch);
            View.RetryButton.onClick.AddListener(_app.RestartLevel);
            View.MenuButton.onClick.AddListener(_app.ReturnToMenu);
            _flow.StateChanged += Refresh;
            _flow.LettersChanged += UpdateLetters;
            Refresh();
        }

        protected override void OnDispose()
        {
            _flow.StateChanged -= Refresh;
            _flow.LettersChanged -= UpdateLetters;
            View.LaunchButton.onClick.RemoveListener(_flow.Launch);
            View.RetryButton.onClick.RemoveListener(_app.RestartLevel);
            View.MenuButton.onClick.RemoveListener(_app.ReturnToMenu);
            base.OnDispose();
        }

        private void Refresh()
        {
            bool visible = _flow.State == FlightState.Ready || _flow.State == FlightState.Flying;
            View.SetVisible(visible);
            if (!visible)
                return;

            View.SetLevel(_flow.Number);
            View.SetLaunchVisible(_flow.State == FlightState.Ready);
            UpdateLetters();
        }

        private void UpdateLetters() => View.SetLetters(_flow.Collected, _flow.Total);
    }
}
