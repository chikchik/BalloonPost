using System.Threading;
using Cysharp.Threading.Tasks;

namespace Gameson.BalloonPost.App.UI
{
    internal sealed class ScreenTransitionPresenter : BaseUIViewPresenter<ScreenTransitionWindow>
    {
        public ScreenTransitionPresenter(ScreenTransitionWindow view) : base(view) { }

        public void CoverImmediately()
        {
            View.gameObject.SetActive(true);
            View.SetOpacity(1f);
        }

        public UniTask Cover(CancellationToken token)
        {
            View.gameObject.SetActive(true);
            View.SetOpacity(0f);
            return View.Fade(1f, token);
        }

        public async UniTask Reveal(CancellationToken token)
        {
            await View.Fade(0f, token);
            Hide();
        }

        public void Hide() => View.gameObject.SetActive(false);
    }
}
