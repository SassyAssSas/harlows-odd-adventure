using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Unity.VisualScripting;
using UnityEngine;
using Violoncello.Routines;
using Violoncello.Services.Generic;

namespace Violoncello.Bluename {
    public class AudioPlayer : MonoBehaviour {
        [SerializeField]
        private SoundsGroupConfig[] _soundGroupConfigs;

        private Dictionary<string, Dictionary<string, Sound>> _sounds;

        [SerializeField, Min(0)]
        private float _defaultVolume;

        [SerializeField, Min(0)]
        private float _dialogueVolume;

        [SerializeField, Min(0)]
        private float _easeSpeed;

        private void Awake() {
            _sounds = new();

            foreach (var groupConfig in _soundGroupConfigs) {
                var group = new Dictionary<string, Sound>();
                
                foreach (var soundConfig in groupConfig.Sounds) {
                    var audioSource = gameObject.AddComponent<AudioSource>();

                    audioSource.playOnAwake = false;
                    audioSource.loop = true;
                    audioSource.volume = soundConfig.Volume;
                    audioSource.clip = soundConfig.AudioClip;
                    
                    group.Add(soundConfig.Name, new Sound(soundConfig, groupConfig, audioSource));
                }

                _sounds.Add(groupConfig.Name, group);
            }
        }

        public void Play(string groupName, string soundName) {
            if (!TryGetSound(groupName, soundName, out Sound sound)) {
                return;
            }

            sound.AudioSource.Play();
        }

        public void PlayOneShot(string groupName, string soundName) {
            if (!TryGetSound(groupName, soundName, out Sound sound)) {
                return;
            }

            sound.AudioSource.PlayOneShot(sound.AudioSource.clip);
        }

        public void Pause(string groupName, string soundName) {
            if (!TryGetSound(groupName, soundName, out Sound sound)) {
                return;
            }

            sound.AudioSource.Pause();
        }

        public void Resume(string groupName, string soundName) {
            if (!TryGetSound(groupName, soundName, out Sound sound)) {
                return;
            }

            sound.AudioSource.UnPause();
        }

        public void Stop(string groupName, string soundName) {
            if (!TryGetSound(groupName, soundName, out Sound sound)) {
                return;
            }

            sound.AudioSource.Stop();
        }

        public void SetSoundVolume(string groupName, string soundName, float value) {
            if (!TryGetSound(groupName, soundName, out Sound sound)) {
                return;
            }

            sound.SetVolume(value);
        }

        public void EaseSoundVolumeToDeaf(string groupName, string soundName) {
            if (!TryGetSound(groupName, soundName, out Sound sound)) {
                return;
            }

            Routine.Run(sound.EaseVolumeRoutine(0f, _easeSpeed));
        }

        public void EaseSoundVolumeToDialogue(string groupName, string soundName) {
            if (!TryGetSound(groupName, soundName, out Sound sound)) {
                return;
            }

            Routine.Run(sound.EaseVolumeRoutine(_dialogueVolume, _easeSpeed));
        }

        public void EaseSoundVolumeToDefault(string groupName, string soundName) {
            if (!TryGetSound(groupName, soundName, out Sound sound)) {
                return;
            }

            Routine.Run(sound.EaseVolumeRoutine(_defaultVolume, _easeSpeed));
        }

        public IEnumerator<Routine> EaseSoundVolumeToDeafRoutine(string groupName, string soundName) {
            if (!TryGetSound(groupName, soundName, out Sound sound)) {
                yield break;
            }

            yield return Routine.WaitForSubroutine(sound.EaseVolumeRoutine(0f, _easeSpeed));
        }

        public IEnumerator<Routine> EaseSoundVolumeToDialogueRoutine(string groupName, string soundName) {
            if (!TryGetSound(groupName, soundName, out Sound sound)) {
                yield break;
            }

            yield return Routine.WaitForSubroutine(sound.EaseVolumeRoutine(_dialogueVolume, _easeSpeed));
        }

        public IEnumerator<Routine> EaseSoundVolumeToDefaultRoutine(string groupName, string soundName) {
            if (!TryGetSound(groupName, soundName, out Sound sound)) {
                yield break;
            }

            yield return Routine.WaitForSubroutine(sound.EaseVolumeRoutine(_defaultVolume, _easeSpeed));
        }

        private bool TryGetSound(string groupName, string soundName, out Sound sound) {
            sound = null;

            if (!_sounds.TryGetValue(groupName, out Dictionary<string, Sound> group)) {
                Debug.LogWarning($"SoundGroup not found: \"{groupName}\"");
                return false;
            }

            if (!group.TryGetValue(soundName, out sound)) {
                Debug.LogWarning($"Sound not found: \"{soundName}\" in the group: \"{groupName}\"");
                return false;
            }

            return true;
        }
    }
}
