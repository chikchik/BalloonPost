using Gameson.Sounds;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Gameson.UI.Extras
{
    public class UIButtonSounds : MonoBehaviour,
        IPointerClickHandler,
        IPointerEnterHandler,
        IPointerExitHandler
    {
        [SerializeField] private List<AudioClip> _hoverAudioClips;
        [SerializeField] private List<AudioClip> _unHoverAudioClips;
        [SerializeField] private List<AudioClip> _clickAudioClips;
        [SerializeField] private AudioMixerGroup _audioMixerGroup;

        private Selectable selectable;
        private bool hover = false;

        private void Awake()
        {
            selectable = GetComponent<Selectable>();
        }

        private void OnDisable()
        {
            if (hover)
            {
                hover = false;
            }
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (!selectable.interactable)
                return;

            TryPlayRandomSound(_clickAudioClips);
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            hover = true;

            if (!selectable.interactable)
                return;

            TryPlayRandomSound(_hoverAudioClips);
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            hover = false;

            if (!selectable.interactable)
                return;

            TryPlayRandomSound(_unHoverAudioClips);
        }

        private void TryPlayRandomSound(List<AudioClip> sounds)
        {
            if (sounds is { Count: > 0 })
            {
                SoundPlayer.Instance.Play(new SoundArgs(sounds[Random.Range(0, sounds.Count)]), _audioMixerGroup);
            }
        }
    }
}