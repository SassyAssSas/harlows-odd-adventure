using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using UnityEngine.Rendering;
using Violoncello.Routines;

namespace Violoncello.Harlow {
    public class Sound {
        public SoundConfig SoundConfig { get; }

        public string Name => SoundConfig.Name;
        public float FixedVolume => SoundConfig.Volume;
        public SoundType Type => SoundConfig.SoundType;

        public bool IsPlaying => _audioSource.isPlaying;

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

        private double _lastPlayTime = -MinSoundDelay - 1d;

        private const double MinSoundDelay = 1d / 30d;

        private CancellationTokenSource cts;

        private AudioSource _audioSource;

        public Sound(SoundConfig soundConfig, AudioSource audioSource) {
            SoundConfig = soundConfig;
            _audioSource = audioSource;
        }

        public void PlayScheduled(double time) => _audioSource.PlayScheduled(time);

        public void Play() => _audioSource.Play();

        public void Stop() => _audioSource.Stop();

        public void Pause() => _audioSource.Pause();

        public void Resume() => _audioSource.UnPause();

        public void PlayOneShot() {
            if (_lastPlayTime > Time.timeAsDouble - MinSoundDelay) {
                return;
            }

            _lastPlayTime = Time.timeAsDouble;

            _audioSource.PlayOneShot(_audioSource.clip);
        }

        public void PlayOrResume() {
            if (_audioSource.time != 0f) {
                _audioSource.UnPause();
            }
            else {
                _audioSource.Play();
            }
        }

        public IEnumerator<Routine> PlayOneShotRoutine() {
            if (_lastPlayTime <= Time.timeAsDouble - MinSoundDelay) {
                _lastPlayTime = Time.timeAsDouble;

                _audioSource.PlayOneShot(_audioSource.clip);
            }

            yield return Routine.NextFrame();
            yield return Routine.WaitWhile(() => _audioSource.isPlaying);
        }

        public IEnumerator<Routine> EaseVolumeByPercentPerSecondRoutine(float targetVolume, float easeSpeed) {
            cts?.Cancel();
            cts?.Dispose();
            cts = new();

            yield return Routine.WaitForSubroutine(EaseVolumeByPercectPerSecondRoutine(cts.Token, targetVolume, easeSpeed));
        }

        public IEnumerator<Routine> EaseVolumeOverTimeRoutine(float targetVolume, float timeSeconds) {
            cts?.Cancel();
            cts?.Dispose();
            cts = new();

            yield return Routine.WaitForSubroutine(EaseVolumeOverTimeRoutine(cts.Token, targetVolume, timeSeconds));
        }

        private IEnumerator<Routine> EaseVolumeOverTimeRoutine(CancellationToken cancellationToken, float targetVolume, float timeSeconds) {
            var startVolume = Volume;
            targetVolume = Mathf.Clamp01(targetVolume);

            var elapsedTime = 0f;

            while (elapsedTime != 1f && !cancellationToken.IsCancellationRequested) {
                elapsedTime = timeSeconds > 0
                    ? Mathf.Clamp01(elapsedTime + Time.deltaTime / timeSeconds) 
                    : 1f;

                Volume = Mathf.Lerp(startVolume, targetVolume, elapsedTime);

                yield return Routine.NextFrame();
            }
        }

        private IEnumerator<Routine> EaseVolumeByPercectPerSecondRoutine(CancellationToken cancellationToken, float targetVolume, float easeSpeed) {
            targetVolume = Mathf.Clamp01(targetVolume);

            if (easeSpeed <= 0) {
                Volume = targetVolume;

                yield break;
            }

            while (Volume != targetVolume && !cancellationToken.IsCancellationRequested) {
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
