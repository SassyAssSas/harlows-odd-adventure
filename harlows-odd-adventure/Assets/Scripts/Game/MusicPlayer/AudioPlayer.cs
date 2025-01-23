using System.Collections.Generic;
using UnityEngine;
using Violoncello.Routines;

namespace Violoncello.Bluename {
    public class AudioPlayer : MonoBehaviour {
        [SerializeField]
        private SoundConfig[] _soundConfigs;

        private Dictionary<string, Sound> _sounds;

        [SerializeField, Min(0)]
        private float _defaultVolume;

        [SerializeField, Min(0)]
        private float _dialogueVolume;

        [SerializeField, Min(0)]
        private float _easeSpeed;

        private void Awake() {
            _sounds = new();

            foreach (var soundConfig in _soundConfigs) {
                var audioSource = gameObject.AddComponent<AudioSource>();

                audioSource.playOnAwake = false;
                audioSource.loop = true;
                audioSource.volume = soundConfig.Volume;
                audioSource.clip = soundConfig.AudioClip;

                _sounds.Add(soundConfig.Name, new Sound(soundConfig, audioSource));
            }
        }

        public void Play(string soundName) {
            if (!TryGetSound(soundName, out Sound sound)) {
                return;
            }

            sound.AudioSource.Play();
        }

        public void PlayOneShot(string soundName) {
            if (!TryGetSound(soundName, out Sound sound)) {
                return;
            }

            sound.AudioSource.PlayOneShot(sound.AudioSource.clip);
        }

        public void Pause(string soundName) {
            if (!TryGetSound(soundName, out Sound sound)) {
                return;
            }

            sound.AudioSource.Pause();
        }

        public void Resume(string soundName) {
            if (!TryGetSound(soundName, out Sound sound)) {
                return;
            }

            sound.AudioSource.UnPause();
        }

        public void Stop(string soundName) {
            if (!TryGetSound(soundName, out Sound sound)) {
                return;
            }

            sound.AudioSource.Stop();
        }

        public void SetSoundVolume(string soundName, float value) {
            if (!TryGetSound(soundName, out Sound sound)) {
                return;
            }

            sound.SetVolume(value);
        }

        public void EaseSoundVolumeToDeaf(string soundName) {
            if (!TryGetSound(soundName, out Sound sound)) {
                return;
            }

            Routine.Run(sound.EaseVolumeRoutine(0f, _easeSpeed));
        }

        public void EaseSoundVolumeToDialogue(string soundName) {
            if (!TryGetSound(soundName, out Sound sound)) {
                return;
            }

            Routine.Run(sound.EaseVolumeRoutine(_dialogueVolume, _easeSpeed));
        }

        public void EaseSoundVolumeToDefault(string soundName) {
            if (!TryGetSound(soundName, out Sound sound)) {
                return;
            }

            Routine.Run(sound.EaseVolumeRoutine(_defaultVolume, _easeSpeed));
        }

        public IEnumerator<Routine> EaseSoundVolumeToDeafRoutine(string soundName) {
            if (!TryGetSound(soundName, out Sound sound)) {
                yield break;
            }

            yield return Routine.WaitForSubroutine(sound.EaseVolumeRoutine(0f, _easeSpeed));
        }

        public IEnumerator<Routine> EaseSoundVolumeToDialogueRoutine(string soundName) {
            if (!TryGetSound(soundName, out Sound sound)) {
                yield break;
            }

            yield return Routine.WaitForSubroutine(sound.EaseVolumeRoutine(_dialogueVolume, _easeSpeed));
        }

        public IEnumerator<Routine> EaseSoundVolumeToDefaultRoutine(string soundName) {
            if (!TryGetSound(soundName, out Sound sound)) {
                yield break;
            }

            yield return Routine.WaitForSubroutine(sound.EaseVolumeRoutine(_defaultVolume, _easeSpeed));
        }

        private bool TryGetSound(string soundName, out Sound sound) {
            if (!_sounds.TryGetValue(soundName, out sound)) {
                Debug.LogWarning($"Sound not found: \"{soundName}\"");
                return false;
            }

            return true;
        }
    }
}
