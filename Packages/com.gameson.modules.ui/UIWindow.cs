using System;
using UnityEngine;

namespace Gameson.UI
{
    public class UIWindow : UIView
    {
        public event Action OnOpened;
        public event Action OnClosed;
        public event Action OnVisibleStateChanged;

        [SerializeField] private UIWindowAnimations _animations;

        private WindowVisibleState _visibleState;

        public WindowVisibleState VisibleState
        {
            get => _visibleState;
            set
            {
                if (_visibleState != value)
                {
                    _visibleState = value;
                    OnVisibleStateChanged?.Invoke();
                }
            }
        }

        protected override void Awake()
        {
            base.Awake();

            if (_animations == null)
                _animations = GetComponent<UIWindowAnimations>();

            if (_animations != null)
            {
                _animations.OnOpened += () =>
                {
                    VisibleState = WindowVisibleState.Opened;
                    OnOpened?.Invoke();
                };
                _animations.OnClosed += () =>
                {
                    VisibleState = WindowVisibleState.Closed;
                    gameObject.SetActive(false);
                    OnClosed?.Invoke();
                };
            }
        }

        public void Open()
        {
            gameObject.SetActive(true);
            transform.SetAsLastSibling();

            if (VisibleState == WindowVisibleState.Opened)
                return;

            if (_animations != null)
            {
                if (VisibleState != WindowVisibleState.Opening)
                {
                    VisibleState = WindowVisibleState.Opening;
                    _animations.Open();
                }
            }
            else
            {
                VisibleState = WindowVisibleState.Opened;
                OnOpened?.Invoke();
            }
        }

        public void Close()
        {
            if (VisibleState == WindowVisibleState.Closed)
                return;

            if (_animations != null)
            {
                if (VisibleState != WindowVisibleState.Closing)
                {
                    VisibleState = WindowVisibleState.Closing;
                    _animations.Close();
                }
            }
            else
            {
                VisibleState = WindowVisibleState.Closed;
                gameObject.SetActive(false);
                OnClosed?.Invoke();
            }
        }
    }

    public enum WindowVisibleState
    {
        Closed = 0,
        Opened = 1,
        Closing = 2,
        Opening = 3
    }
}