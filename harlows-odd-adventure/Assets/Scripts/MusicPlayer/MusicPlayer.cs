using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Routines;

namespace Violoncello.Bluename {
    [RequireComponent(typeof(AudioSource))]
    public class MusicPlayer : MonoBehaviour {
        [SerializeField]
        private AudioClip _backgroundMusic;

        [SerializeField, Min(0)]
        private float _defaultVolume;

        [SerializeField, Min(0)]
        private float _dialogueVolume;

        [SerializeField, Min(0)]
        private float _easeTimeSeconds;

        private AudioSource _audioSource;

        private CancellationTokenSource cts;

        private void Awake() {
            _audioSource = GetComponent<AudioSource>();

            _audioSource.clip = _backgroundMusic;
            _audioSource.loop = true;
            _audioSource.volume = _defaultVolume;
        }

        private void OnDestroy() {
            cts?.Cancel();
            cts?.Dispose();
        }

        public void Play() {
            _audioSource.Play();
        }

        public void Pause() {
            _audioSource.Pause();
        }

        public void EaseToDialogueVolume() {
            cts?.Cancel();
            cts?.Dispose();

            cts = new();

            Routine.Run(EaseVolumeRoutine(cts.Token, _defaultVolume, _dialogueVolume));
        }

        public void EaseToDefaultVolume() {
            cts?.Cancel();
            cts?.Dispose();

            cts = new();

            Routine.Run(EaseVolumeRoutine(cts.Token, _dialogueVolume, _defaultVolume));
        }

        private IEnumerator<Routine> EaseVolumeRoutine(CancellationToken cancellationToken, float startVolume, float targetVolume) {
            if (_easeTimeSeconds == 0) {
                _audioSource.volume = _defaultVolume;

                yield break;
            }

            var elapsedTime = 0f;

            while (!cancellationToken.IsCancellationRequested && elapsedTime <= 1f) {
                elapsedTime += Time.deltaTime / _easeTimeSeconds;

                _audioSource.volume = Mathf.Lerp(startVolume, targetVolume, elapsedTime);

                yield return Routine.NextFrame();
            }
        }
    }
}
