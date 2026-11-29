using System.Collections;
using DG.Tweening;
using Gameson.UI;
using Sirenix.OdinInspector;
using UnityEngine;

namespace Gameson.BalloonPost.App.UI
{
    /// <summary>
    ///     Анимации попап-окна: при открытии окно проявляется, а рамка увеличивается с отскоком; при закрытии всё проигрывается в обратную сторону.
    /// </summary>
    public sealed class PopupWindowAnimations : UIWindowAnimations
    {
        [Required]
        [SerializeField]
        private CanvasGroup _canvasGroup;

        [Tooltip("Рамка окна, которая увеличивается при открытии.")]
        [Required]
        [SerializeField]
        private RectTransform _frame;

        [MinValue(0f)]
        [SerializeField]
        private float _openDuration = 0.15f;

        [MinValue(0f)]
        [SerializeField]
        private float _closeDuration = 0.1f;

        [Tooltip("Масштаб рамки в начале открытия.")]
        [MinValue(0f)]
        [SerializeField]
        private float _startScale = 0.92f;

        private Tween _tween;

        private const float MaxTimeScale = 1000f;

        protected override void Awake()
        {
            base.Awake();

            _canvasGroup.alpha = 0f;
            _frame.localScale = Vector3.one * _startScale;

            _tween = DOTween.Sequence()
                .Insert(0f, _canvasGroup.DOFade(1f, _openDuration).SetEase(Ease.Linear))
                .Insert(0f, _frame.DOScale(1f, _openDuration).SetEase(Ease.OutBack))
                .SetUpdate(true)
                .Pause()
                .SetAutoKill(false);
        }

        protected override void OnDestroy()
        {
            _tween?.Kill();

            base.OnDestroy();
        }

        protected override IEnumerator OnOpen()
        {
            _canvasGroup.interactable = true;
            _canvasGroup.blocksRaycasts = true;
            _tween.timeScale = 1f;
            _tween.PlayForward();

            yield return _tween.WaitForCompletion();
        }

        protected override IEnumerator OnClose()
        {
            // Обратный ход той же последовательности растягивается до _closeDuration.
            _tween.timeScale = _openDuration > 0f && _closeDuration > 0f ? _openDuration / _closeDuration : MaxTimeScale;
            _canvasGroup.interactable = false;
            _canvasGroup.blocksRaycasts = false;
            _tween.PlayBackwards();

            yield return _tween.WaitForRewind();
        }
    }
}
