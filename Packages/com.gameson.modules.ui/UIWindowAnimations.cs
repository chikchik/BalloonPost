using System;
using System.Collections;
using UnityEngine;

namespace Gameson.UI
{
    public abstract class UIWindowAnimations : MonoBehaviour
    {
        public event Action OnOpened;
        public event Action OnClosed;

        private Coroutine _coroutine;

        public void Open()
        {
            if (_coroutine != null)
                StopCoroutine(_coroutine);

            _coroutine = StartCoroutine(OpenRoutine());
        }

        public void Close()
        {
            if (_coroutine != null)
                StopCoroutine(_coroutine);

            _coroutine = StartCoroutine(CloseRoutine());
        }

        protected virtual void Awake()
        {
        }

        protected virtual void OnEnable()
        {
        }

        protected virtual void OnDisable()
        {
        }

        protected virtual void OnDestroy()
        {
        }

        protected abstract IEnumerator OnOpen();

        protected abstract IEnumerator OnClose();

        private IEnumerator OpenRoutine()
        {
            yield return OnOpen();
            OnOpened?.Invoke();
        }

        private IEnumerator CloseRoutine()
        {
            yield return OnClose();
            OnClosed?.Invoke();
        }
    }
}