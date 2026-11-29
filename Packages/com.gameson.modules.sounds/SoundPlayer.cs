using DG.Tweening;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.Pool;

namespace Gameson.Sounds
{
    public class SoundPlayer : DisposableBase
    {
        private readonly Transform _container;
        private readonly ObjectPool<AudioSource> _pool;
        private readonly List<SoundInstance> _activeSounds = new();

        private static SoundPlayer _instance;

        public static SoundPlayer Instance
        {
            get
            {
                if (_instance == null)
                    _instance = new SoundPlayer();

                return _instance;
            }
        }

        public SoundPlayer()
        {
            _container = new GameObject("Sounds").transform;
            Object.DontDestroyOnLoad(_container.gameObject);
            AddDisposable(_container.gameObject);

            _pool = new ObjectPool<AudioSource>(CreateAudioSource,
                actionOnGet: item => item.gameObject.SetActive(true),
                actionOnRelease: item => item.gameObject.SetActive(false),
                actionOnDestroy: item => Object.Destroy(item.gameObject));

            UpdateRoutine();
        }

        protected override void OnDispose()
        {
            for (int i = _activeSounds.Count - 1; i >= 0; i--)
            {
                var soundInstance = _activeSounds[i];
                _pool.Release(soundInstance.audioSource);
            }

            if (_container != null)
            {
                Object.Destroy(_container.gameObject);
            }

            _instance = null;

            base.OnDispose();
        }

        public ISoundInstance Play(SoundArgs args, AudioMixerGroup audioMixerGroup)
        {
            var audioSource = _pool.Get();
            var soundInstance = new SoundInstance(audioSource);
            audioSource.loop = args.loop;
            audioSource.clip = args.audioClip;
            audioSource.name = args.audioClip != null ? args.audioClip.name : "Null";
            audioSource.outputAudioMixerGroup = audioMixerGroup;
            audioSource.transform.position = args.position.HasValue ? args.position.Value : Vector3.zero;
            audioSource.spatialBlend = args.position.HasValue ? 1f : 0f;

            if (args.delay > 0f)
                audioSource.PlayDelayed(args.delay);
            else
                audioSource.Play();

            if (args.fadeIn > 0f)
            {
                audioSource.volume = 0f;
                audioSource.DOFade(args.volume, args.fadeIn);
            }
            else
            {
                audioSource.volume = args.volume;
            }

            _activeSounds.Add(soundInstance);
            return soundInstance;
        }

        private AudioSource CreateAudioSource()
        {
            var audioSource = new GameObject("AudioSource").AddComponent<AudioSource>();
            audioSource.transform.SetParent(_container);
            audioSource.playOnAwake = false;
            audioSource.loop = false;
            audioSource.dopplerLevel = 0f;
            audioSource.spread = 0f;
            audioSource.gameObject.SetActive(false);
            audioSource.Stop();
            return audioSource;
        }

        private async void UpdateRoutine()
        {
            while (!IsDisposed)
            {
                for (int i = _activeSounds.Count - 1; i >= 0; i--)
                {
                    var soundInstance = _activeSounds[i];
                    if (!soundInstance.IsPlaying)
                    {
                        soundInstance.Release();
                        _pool.Release(soundInstance.audioSource);
                        _activeSounds.RemoveAt(i);
                    }
                }

                await UniTask.Yield();
            }
        }
    }
}