using System.Collections.Generic;
using UnityEngine;
using Violoncello.Routines;

namespace Violoncello.Bluename {
    public class AudioPlayer : MonoBehaviour {
        [SerializeField]
        private SoundConfig[] _soundConfigs;

        private Dictionary<string, Sound> _sounds;

        private Dictionary<SoundType, List<Sound>> _groupedSounds;

        [SerializeField, Min(0)]
        private float _defaultVolume;

        [SerializeField, Min(0)]
        private float _dialogueVolume;

        [SerializeField, Min(0)]
        private float _easeSpeed;

        private Sound backgroundMusic;

        private void Awake() {
            _sounds = new();
            _groupedSounds = new();

            foreach (var soundConfig in _soundConfigs) {
                var audioSource = gameObject.AddComponent<AudioSource>();

                audioSource.playOnAwake = false;
                audioSource.loop = true;
                audioSource.volume = soundConfig.Volume;
                audioSource.clip = soundConfig.AudioClip;

                var sound = new Sound(soundConfig, audioSource);

                _sounds.Add(soundConfig.Name, sound);

                if (_groupedSounds.TryGetValue(soundConfig.SoundType, out List<Sound> group)) {
                    group.Add(sound);
                }
                else {
                    _groupedSounds.Add(soundConfig.SoundType, new() { sound });
                }
            }
        }

        public void SetSoundTypeVolume(SoundType soundType, float value) {
            if (_groupedSounds.TryGetValue(soundType, out List<Sound> sounds)) {
                foreach (var sound in sounds) {
                    sound.GroupVolume = value;
                }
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

            sound.Volume = value;
        }

        public void SetBackgroundMusic(string soundName) {
            if (!TryGetSound(soundName, out Sound sound)) {
                return;
            }

            backgroundMusic = sound;
        }

        public void PlayBackgroundMusic() {
            backgroundMusic?.AudioSource.Play();
        }

        public void PauseBackgroundMusic() {
            backgroundMusic?.AudioSource.Pause();
        }

        public void ResumeBackgroundMusic() {
            backgroundMusic?.AudioSource.UnPause();
        }

        public void StopBackgroundMusic() {
            backgroundMusic?.AudioSource.Stop();
        }

        public void SetBackgroundMusicVolume(float value) {
            if (backgroundMusic != null) {
                backgroundMusic.Volume = value;
            } 
        }

        public IEnumerator<Routine> EaseBackgroundMusicVolumeToDeafRoutine() {
            yield return Routine.WaitForSubroutine(backgroundMusic.EaseVolumeRoutine(0f, _easeSpeed));
        }

        public IEnumerator<Routine> EaseBackgroundMusicVolumeToDialogueRoutine() {
            yield return Routine.WaitForSubroutine(backgroundMusic.EaseVolumeRoutine(_dialogueVolume, _easeSpeed));
        }

        public IEnumerator<Routine> EaseBackgroundMusicVolumeToDefaultRoutine() {
            yield return Routine.WaitForSubroutine(backgroundMusic.EaseVolumeRoutine(_defaultVolume, _easeSpeed));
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
