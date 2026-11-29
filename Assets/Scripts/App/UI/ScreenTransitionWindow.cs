using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using Gameson.UI;
using UnityEngine;
using UnityEngine.UI;

namespace Gameson.BalloonPost.App.UI
{
    internal sealed class ScreenTransitionWindow : UIView
    {
        [SerializeField] private Image _curtain;
        [SerializeField, Min(0)] private float _duration = 0.15f;

        public void SetOpacity(float opacity) => _curtain.CrossFadeAlpha(opacity, 0f, true);

        public async UniTask Fade(float opacity, CancellationToken token)
        {
            _curtain.CrossFadeAlpha(opacity, _duration, true);
            await UniTask.Delay(TimeSpan.FromSeconds(_duration), ignoreTimeScale: true, cancellationToken: token);
        }
    }
}
