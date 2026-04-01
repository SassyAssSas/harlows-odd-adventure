using System;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Routines;
using Zenject;

namespace Violoncello.Harlow {
    public class AudioPlayer : MonoBehaviour, IDisposable {
        [SerializeField]
        private SoundConfig[] _soundConfigs;

        [SerializeField, Min(0)]
        private float _dialogueVolume;

        [SerializeField, Min(0)]
        private float _easeSpeed;

        private Dictionary<string, Sound> _sounds;

        private Dictionary<SoundType, List<Sound>> _groupedSounds;

        private Sound backgroundMusic;
        public string CurrentBackgroundMusicName => backgroundMusic.Name;
        public bool IsBackgroundMusicPlaying => backgroundMusic.IsPlaying;

        private CancellationTokenSource backgroundMusicRoutinesCts;

        private SettingsModel _settingsModel;

        [Inject]
        private void Construct(SettingsModel settingsModel) {
            _settingsModel = settingsModel;

            _settingsModel.MusicVolume.ValueChanged += OnSettingsMusicVolumeChanged;
            _settingsModel.SfxVolume.ValueChanged += OnSettingsSFXVolumeChanged;
            _settingsModel.VoiceVolume.ValueChanged += OnSettingsVoiceVolumeChanged;
        }

        private void OnSettingsMusicVolumeChanged(int value) {
            SetSoundTypeVolume(SoundType.Music, value / 100f);
        }

        private void OnSettingsSFXVolumeChanged(int value) {
            SetSoundTypeVolume(SoundType.SFX, value / 100f);
        }

        private void OnSettingsVoiceVolumeChanged(int value) {
            SetSoundTypeVolume(SoundType.Voice, value / 100f);
        }

        public void Dispose() {
            _settingsModel.MusicVolume.ValueChanged -= OnSettingsMusicVolumeChanged;
            _settingsModel.SfxVolume.ValueChanged -= OnSettingsSFXVolumeChanged;
            _settingsModel.VoiceVolume.ValueChanged -= OnSettingsVoiceVolumeChanged;

            backgroundMusicRoutinesCts?.Cancel();
            backgroundMusicRoutinesCts?.Dispose();
        }

        private void Awake() {
            _sounds = new();
            _groupedSounds = new();

            foreach (var soundConfig in _soundConfigs) {
                var audioSource = gameObject.AddComponent<AudioSource>();

                audioSource.playOnAwake = false;
                audioSource.loop = true;
                audioSource.clip = soundConfig.AudioClip;

                var sound = new Sound(soundConfig, audioSource);

                sound.Volume = 1f;
                sound.GroupVolume = 1f;

                _sounds.Add(soundConfig.Name, sound);

                if (_groupedSounds.TryGetValue(soundConfig.SoundType, out List<Sound> group)) {
                    group.Add(sound);
                }
                else {
                    _groupedSounds.Add(soundConfig.SoundType, new() { sound });
                }
            }
        }

        public void StopAllSounds() {
            foreach (var sound in _sounds) {
                sound.Value.Stop();
            }
        }

        public void SetSoundTypeVolume(SoundType soundType, float value) {
            if (_groupedSounds.TryGetValue(soundType, out List<Sound> sounds)) {
                foreach (var sound in sounds) {
                    sound.GroupVolume = value;
                }
            }
        }

        public void PlayScheduled(string soundName, double time) {
            if (!TryGetSound(soundName, out Sound sound)) {
                return;
            }

            sound.PlayScheduled(time);
        }

        public void Play(string soundName) {
            if (!TryGetSound(soundName, out Sound sound)) {
                return;
            }

            sound.Play();
        }

        public void PlayOneShot(string soundName) {
            if (!TryGetSound(soundName, out Sound sound)) {
                return;
            }

            sound.PlayOneShot();
        }

        public IEnumerator<Routine> PlayOneShotRoutine(string soundName) {
            if (!TryGetSound(soundName, out Sound sound)) {
                yield break;
            }

            yield return Routine.WaitForSubroutine(sound.PlayOneShotRoutine());
        }

        public void Pause(string soundName) {
            if (!TryGetSound(soundName, out Sound sound)) {
                return;
            }

            sound.Pause();
        }

        public void Resume(string soundName) {
            if (!TryGetSound(soundName, out Sound sound)) {
                return;
            }

            sound.Resume();
        }

        public void Stop(string soundName) {
            if (!TryGetSound(soundName, out Sound sound)) {
                return;
            }

            sound.Stop();
        }

        public void SetSoundVolume(string soundName, float value) {
            if (!TryGetSound(soundName, out Sound sound)) {
                return;
            }

            sound.Volume = value;
        }

        public IEnumerator<Routine> EaseSoundVolumeByPercentPerSecondRoutine(string soundName, float volume, float percentagePerSecond) {
            if (!TryGetSound(soundName, out Sound sound)) {
                yield break;
            }

            yield return Routine.WaitForSubroutine(sound.EaseVolumeByPercentPerSecondRoutine(volume, percentagePerSecond));
        }

        public IEnumerator<Routine> EaseSoundVolumeOverTimeRoutine(string soundName, float volume, float timeSeconds) {
            if (!TryGetSound(soundName, out Sound sound)) {
                yield break;
            }

            yield return Routine.WaitForSubroutine(sound.EaseVolumeOverTimeRoutine(volume, timeSeconds));
        }

        public void SetBackgroundMusic(string soundName) {
            if (!TryGetSound(soundName, out Sound sound)) {
                return;
            }

            backgroundMusic = sound;
        }

        public void PlayBackgroundMusic() {
            backgroundMusic?.Play();
        }

        public void PlayOrResumeBackgroundMusic() {
            if (backgroundMusic == null) {
                return;
            }

            backgroundMusic.PlayOrResume();
        }

        public void SoftPlayBackgroundMusic() {
            if (backgroundMusic != null) {
                backgroundMusic.Volume = 0;
                backgroundMusic.Play();
                Routine.Run(EaseBackgroundMusicVolumeToDefaultRoutine);
            }
        }

        public void PauseBackgroundMusic() {
            backgroundMusic?.Pause();
        }

        public void ResumeBackgroundMusic() {
            backgroundMusic?.Resume();
        }

        public void SoftResumeBackgroundMusic() {
            if (backgroundMusic != null) {
                backgroundMusic.Volume = 0;
                backgroundMusic.Resume();
                Routine.Run(EaseBackgroundMusicVolumeToDefaultRoutine);
            }
        }

        public void StopBackgroundMusic() {
            backgroundMusicRoutinesCts?.Cancel();
            backgroundMusicRoutinesCts?.Dispose();
            backgroundMusicRoutinesCts = null;

            backgroundMusic?.Stop();
        }

        public IEnumerator<Routine> SoftStopBackgroundMusicRoutine() {
            if (backgroundMusic != null) {
                yield return Routine.WaitForSubroutine(EaseBackgroundMusicVolumeToDeafRoutine);

                StopBackgroundMusic();
            }
        }

        public void SetBackgroundMusicVolume(float value) {
            if (backgroundMusic != null) {
                backgroundMusic.Volume = value;
            } 
        }

        public IEnumerator<Routine> FadeOutAndStopBackgroundMusic(float timeSeconds) {
            var startVolume = backgroundMusic.Volume;

            yield return Routine.WaitForSubroutine(backgroundMusic.EaseVolumeOverTimeRoutine(0f, timeSeconds));

            StopBackgroundMusic();

            backgroundMusic.Volume = startVolume;
        }

        public IEnumerator<Routine> EaseBackgroundMusicVolumeToDeafRoutine() {
            yield return Routine.WaitForSubroutine(backgroundMusic.EaseVolumeByPercentPerSecondRoutine(0f, _easeSpeed));
        }

        public IEnumerator<Routine> EaseBackgroundMusicVolumeToDeafRoutine(float speed) {
            yield return Routine.WaitForSubroutine(backgroundMusic.EaseVolumeByPercentPerSecondRoutine(0f, speed));
        }

        public IEnumerator<Routine> EaseBackgroundMusicVolumeToDeafOverTimeRoutine(float timeSeconds, Func<float, float> easing = null) {
            yield return Routine.WaitForSubroutine(backgroundMusic.EaseVolumeOverTimeRoutine(0f, timeSeconds, easing));
        }

        public IEnumerator<Routine> EaseBackgroundMusicVolumeToDialogueRoutine() {
            yield return Routine.WaitForSubroutine(backgroundMusic.EaseVolumeByPercentPerSecondRoutine(_dialogueVolume, _easeSpeed));
        }

        public IEnumerator<Routine> EaseBackgroundMusicVolumeToDefaultRoutine() {
            yield return Routine.WaitForSubroutine(backgroundMusic.EaseVolumeByPercentPerSecondRoutine(1f, _easeSpeed));
        }

        public IEnumerator<Routine> EaseBackgroundMusicVolumeToDefaultOverTimeRoutine(float timeSeconds, Func<float, float> easing = null) {
            yield return Routine.WaitForSubroutine(backgroundMusic.EaseVolumeOverTimeRoutine(1f, timeSeconds, easing));
        }

        public IEnumerator<Routine> PlayBuildupAndLoopBackgroundMusicRoutine(string buildupSoundName, string loopSoundName, CancellationToken cancellationToken) {
            backgroundMusicRoutinesCts?.Cancel();
            backgroundMusicRoutinesCts?.Dispose();
            backgroundMusicRoutinesCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);

            yield return Routine.WaitForSubroutine(PlayBuildupAndLoopBackgroundMusicInternalRoutine(buildupSoundName, loopSoundName, backgroundMusicRoutinesCts.Token));
        }

        public IEnumerator<Routine> PlayBuildupAndLoopBackgroundMusicInternalRoutine(string buildupSoundName, string loopSoundName, CancellationToken cancellationToken) {
            if (!TryGetSound(buildupSoundName, out Sound buildupSound) ||
                !TryGetSound(loopSoundName, out Sound loopSound) ||
                cancellationToken.IsCancellationRequested
            ) {
                yield break;
            }

            backgroundMusic = buildupSound;
            backgroundMusic.PlayOneShot();

            loopSound.PlayScheduled(AudioSettings.dspTime + buildupSound.SoundConfig.AudioClip.length);

            yield return Routine.WaitUntil(() => loopSound.IsPlaying, cancellationToken);

            backgroundMusic = loopSound;

            yield return Routine.Never(cancellationToken);

            buildupSound.Stop();
            loopSound.Stop();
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
