using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Gameson.UI.Extras
{
    public class UIButtonScale : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
    {
        [SerializeField] private float _pressScale = 0.95f;
        [SerializeField] private float _pressDuration = 0.25f;

        private Selectable _selectable;
        private bool _isPress;

        private void Awake()
        {
            _selectable = GetComponent<Selectable>();
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            _isPress = true;
            transform.DOKill();

            if (_selectable is { interactable: true })
            {
                transform.DOScale(_pressScale, _pressDuration).SetSpeedBased().SetEase(Ease.OutExpo);
            }
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            _isPress = false;
            transform.DOKill();
            transform.DOScale(1f, _pressDuration).SetSpeedBased().SetEase(Ease.OutExpo);
        }

        private void OnDisable()
        {
            if (_isPress)
            {
                _isPress = false;
                transform.DOKill();
                transform.DOScale(1f, 0).SetEase(Ease.OutExpo);
            }
        }

        private void OnDestroy()
        {
            transform.DOKill();
        }
    }
}