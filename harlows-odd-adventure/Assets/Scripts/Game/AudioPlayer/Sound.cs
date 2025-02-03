using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Routines;

namespace Violoncello.Bluename {
    public class Sound {
        public SoundConfig SoundConfig { get; }

        public string Name => SoundConfig.Name;
        public float FixedVolume => SoundConfig.Volume;
        public SoundType Type => SoundConfig.SoundType;

        private float _groupVolume;
        public float GroupVolume {
            get => _groupVolume;
            set {
                value = Mathf.Clamp01(value);

                _groupVolume = value;
                _audioSource.volume = FixedVolume * Volume * value;
            }
        }

        private float _volume;
        public float Volume {
            get => _volume;
            set {
                value = Mathf.Clamp01(value);

                _volume = value;
                _audioSource.volume = FixedVolume * GroupVolume * value;
            }
        }

        private CancellationTokenSource cts;

        private AudioSource _audioSource;

        public Sound(SoundConfig soundConfig, AudioSource audioSource) {
            SoundConfig = soundConfig;
            _audioSource = audioSource;
        }

        public void Play() => _audioSource.Play();

        public void Stop() => _audioSource.Stop();

        public void Pause() => _audioSource.Pause();

        public void Resume() => _audioSource.UnPause();

        public void PlayOneShot() => _audioSource.PlayOneShot(_audioSource.clip);

        public IEnumerator<Routine> PlayOneShotRoutine() {
            _audioSource.PlayOneShot(_audioSource.clip);

            yield return Routine.NextFrame();
            yield return Routine.WaitWhile(() => _audioSource.isPlaying);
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
                Volume = targetVolume;

                yield break;
            }

            while (!cancellationToken.IsCancellationRequested && Volume != targetVolume) {
                var delta = Time.deltaTime * easeSpeed;

                if (Volume < targetVolume) {
                    Volume = Mathf.Min(Volume + delta, targetVolume);
                }
                else {
                    Volume = Mathf.Max(Volume - delta, targetVolume);
                }

                yield return Routine.NextFrame();
            }
        }
    }
}
