using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Routines;

namespace Violoncello.Bluename {
    public class Sound {
        public string Name => _soundConfig.Name;
        public float Volume => _soundConfig.Volume;

        public SoundConfig SoundConfig => _soundConfig;
        private readonly SoundConfig _soundConfig;

        public AudioSource AudioSource => _audioSource;
        private readonly AudioSource _audioSource;

        private CancellationTokenSource cts;

        public Sound(SoundConfig soundConfig, AudioSource audioSource) {
            _soundConfig = soundConfig;
            _audioSource = audioSource;
        }

        public void SetVolume(float value) {
            _audioSource.volume = Volume * Mathf.Clamp01(value); 
        }

        public IEnumerator<Routine> EaseVolumeRoutine(float targetVolume, float easeSpeed) {
            cts?.Cancel();
            cts?.Dispose();
            cts = new();

            yield return Routine.WaitForSubroutine(EaseVolumeRoutine(cts.Token, targetVolume, easeSpeed));
        }

        private IEnumerator<Routine> EaseVolumeRoutine(CancellationToken cancellationToken, float targetVolume, float easeSpeed) {
            targetVolume = Mathf.Clamp01(targetVolume);

            if (easeSpeed == 0) {
                _audioSource.volume = Volume * targetVolume;

                yield break;
            }

            var scaledTargetVolume = Volume * targetVolume;

            while (!cancellationToken.IsCancellationRequested && _audioSource.volume != scaledTargetVolume) {
                var delta = Time.deltaTime * easeSpeed;

                if (_audioSource.volume < scaledTargetVolume) {
                    _audioSource.volume = Mathf.Min(_audioSource.volume + delta, scaledTargetVolume);
                }
                else {
                    _audioSource.volume = Mathf.Max(_audioSource.volume - delta, scaledTargetVolume);
                }

                yield return Routine.NextFrame();
            }
        }
    }
}
