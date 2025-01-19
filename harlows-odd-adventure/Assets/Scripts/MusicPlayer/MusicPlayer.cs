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
        private float _easeSpeed;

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

        public void SetVolume(float value) {
            _audioSource.volume = value;
        }

        public void EaseToDeaf() {
            CancelAndReinitializeCancellationTokenSource();

            Routine.Run(EaseVolumeRoutine(cts.Token, 0f));
        }

        public void EaseToDialogueVolume() {
            CancelAndReinitializeCancellationTokenSource();

            Routine.Run(EaseVolumeRoutine(cts.Token, _dialogueVolume));
        }

        public void EaseToDefaultVolume() {
            CancelAndReinitializeCancellationTokenSource();

            Routine.Run(EaseVolumeRoutine(cts.Token, _defaultVolume));
        }

        public IEnumerator<Routine> EaseToDialogueVolumeRoutine() {
            CancelAndReinitializeCancellationTokenSource();

            yield return Routine.WaitForSubroutine(EaseVolumeRoutine(cts.Token, _dialogueVolume));
        }

        public IEnumerator<Routine> EaseToDefaultVolumeRoutine() {
            CancelAndReinitializeCancellationTokenSource();

            yield return Routine.WaitForSubroutine(EaseVolumeRoutine(cts.Token, _defaultVolume));
        }

        private IEnumerator<Routine> EaseVolumeRoutine(CancellationToken cancellationToken, float targetVolume) {
            if (_easeSpeed == 0) {
                _audioSource.volume = targetVolume;

                yield break;
            }

            while (!cancellationToken.IsCancellationRequested && _audioSource.volume != targetVolume) {
                var delta = Time.deltaTime * _easeSpeed;

                if (_audioSource.volume < targetVolume) {
                    _audioSource.volume = Mathf.Min(_audioSource.volume + delta, targetVolume);
                }
                else {
                    _audioSource.volume = Mathf.Max(_audioSource.volume - delta, targetVolume);
                }

                yield return Routine.NextFrame();
            }
        }

        private void CancelAndReinitializeCancellationTokenSource() {
            cts?.Cancel();
            cts?.Dispose();

            cts = new();
        }
    }
}
