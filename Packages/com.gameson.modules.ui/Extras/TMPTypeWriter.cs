using System.Collections;
using TMPro;
using UnityEngine;

namespace Gameson.UI.Extras
{
    [RequireComponent(typeof(TMP_Text))]
    public class TMPTypeWriter : MonoBehaviour
    {
        [SerializeField]
        private TMP_Text _text;

        [SerializeField]
        private float _charactersPerSecond = 30f;

        private Coroutine _coroutine;

        public bool IsPlaying => _coroutine != null;

        public void Play()
        {
            if (_coroutine != null)
                StopCoroutine(_coroutine);

            _text.maxVisibleCharacters = 0;
            _coroutine = StartCoroutine(PlayCoroutine());
        }

        private IEnumerator PlayCoroutine()
        {
            _text.ForceMeshUpdate();

            yield return null;

            var characterCount = _text.textInfo.characterCount;
            for (var i = 0; i <= characterCount; i++)
            {
                _text.maxVisibleCharacters = i;
                yield return new WaitForSeconds(1f / _charactersPerSecond);
            }

            _coroutine = null;
        }

        public void Skip()
        {
            if (_coroutine != null)
            {
                StopCoroutine(_coroutine);
                _coroutine = null;
            }

            _text.maxVisibleCharacters = int.MaxValue;
        }
    }
}
