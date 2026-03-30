using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Routines;
using Violoncello.Harlow.Global.UI;
using Zenject;

namespace Violoncello.Harlow.Gameplay {
    public class GameOver : MonoBehaviour {
        [SerializeField]
        private Camera _camera;

        [SerializeField]
        private Cover _cover;

        [SerializeField]
        private TextTyper _textTyper;

        [SerializeField]
        private SoundConfig _gameoverMusic;

        [SerializeField]
        private SoundConfig _jevilTextSfx;

        [SerializeField]
        private float _textDelaySeconds = 0.5f;

        private InputService input;

        private AudioPlayer _audioPlayer;

        [Inject]
        private void Construct(AudioPlayer audioPlayer) {
            _audioPlayer = audioPlayer;
        }

        private void Awake() {
            input = new();
        }

        private void OnEnable() {
            input.Enable();
        }

        private void OnDisable() {
            input.Disable();
        }

        private void OnDestroy() {
            input.Disable();
            input.Dispose();
        }

        public IEnumerator<Routine> ShowRoutine(CancellationToken cancellationToken) {
            var previousMainCamera = Camera.main;
            previousMainCamera.enabled = false;
            _camera.enabled = true;

            _textTyper.Clear();

            _audioPlayer.Play(_gameoverMusic.Name);
            _audioPlayer.SetSoundVolume(_gameoverMusic.Name, 1f);

            yield return Routine.WaitForSubroutine(_cover.HideRoutine(1f));

            yield return Routine.WaitForSeconds(_textDelaySeconds);

            yield return Routine.WaitForSubroutine(_textTyper.TypeTextRoutine(new("* You fucked up.", 25, textSfx: _jevilTextSfx), false, cancellationToken));

            yield return Routine.NextFrame();

            yield return Routine.WaitUntil(input.Player.Z.WasPressedThisFrame);

            yield return Routine.WaitForAll(
                Routine.Run(_cover.ShowRoutine(2f)),
                Routine.Run(_audioPlayer.EaseSoundVolumeOverTimeRoutine(_gameoverMusic.Name, 0f, 2f))
            );

            _audioPlayer.Stop(_gameoverMusic.Name);


            _camera.enabled = false;
            previousMainCamera.enabled = true;
        }
    }
}
