using DG.Tweening;
using UnityEngine;

namespace Gameson.Sounds
{
    public interface ISoundInstance
    {
        bool IsValid { get; }
        bool IsPlaying { get; }
        Vector3 Position { get; set; }
        AudioClip Clip { get; }

        void Stop(float fade = 0f);
    }

    public class SoundInstance : ISoundInstance
    {
        public readonly AudioSource audioSource;

        public bool IsPlaying => audioSource.isPlaying;
        public bool IsValid { get; private set; }

        public Vector3 Position
        {
            get => audioSource.transform.position;
            set => audioSource.transform.position = value;
        }

        public AudioClip Clip => audioSource.clip;

        public SoundInstance(AudioSource audioSource)
        {
            this.audioSource = audioSource;

            IsValid = true;
        }

        public void Release()
        {
            IsValid = false;
        }

        public void Stop(float fade = 0f)
        {
            if (fade > 0f)
            {
                audioSource.DOKill();
                audioSource.DOFade(0f, fade).OnComplete(() => audioSource.Stop());
            }
            else
            {
                audioSource.Stop();
            }
        }
    }
}