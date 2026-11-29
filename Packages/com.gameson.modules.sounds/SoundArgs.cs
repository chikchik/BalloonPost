using UnityEngine;

namespace Gameson.Sounds
{
    public struct SoundArgs
    {
        public readonly AudioClip audioClip;
        public float delay;
        public bool loop;
        public float volume;
        public float fadeIn;
        public Vector3? position;

        public SoundArgs(AudioClip audioClip)
        {
            this.audioClip = audioClip;
            delay = 0f;
            loop = false;
            volume = 1f;
            fadeIn = 0f;
            position = null;
        }
    }
}