using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Routines;

namespace Violoncello.Bluename {
    public class Sound {
        public SoundConfig SoundConfig { get; }
        public AudioSource AudioSource { get; }

        public string Name => SoundConfig.Name;
        public float FixedVolume => SoundConfig.Volume;
        public SoundType Type => SoundConfig.SoundType;

        private float _groupVolume;
        public float GroupVolume {
            get => _groupVolume;
            set {
                _groupVolume = value;
                AudioSource.volume = FixedVolume * Volume * Mathf.Clamp01(value);
            }
        }

        private float _volume;
        public float Volume {
            get => _volume;
            set {
                _volume = value;
                AudioSource.volume = FixedVolume * Volume * Mathf.Clamp01(value);
            }
        }

        private CancellationTokenSource cts;

        public Sound(SoundConfig soundConfig, AudioSource audioSource) {
            SoundConfig = soundConfig;
            AudioSource = audioSource;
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
                AudioSource.volume = Volume * targetVolume;

                yield break;
            }

            var scaledTargetVolume = Volume * targetVolume;

            while (!cancellationToken.IsCancellationRequested && AudioSource.volume != scaledTargetVolume) {
                var delta = Time.deltaTime * easeSpeed;

                if (AudioSource.volume < scaledTargetVolume) {
                    AudioSource.volume = Mathf.Min(AudioSource.volume + delta, scaledTargetVolume);
                }
                else {
                    AudioSource.volume = Mathf.Max(AudioSource.volume - delta, scaledTargetVolume);
                }

                yield return Routine.NextFrame();
            }
        }
    }
}
