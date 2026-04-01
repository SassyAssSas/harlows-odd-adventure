using System.Collections.Generic;
using TMPro;
using UnityEngine;
using Violoncello.Extensions;
using Violoncello.Routines;
using Zenject;

namespace Violoncello.Harlow.BadEnding {
    public class BadEndingRoot : MonoBehaviour {
        [SerializeField]
        private PixelPerfectMonobehaviour _camera;

        [SerializeField]
        private GameObject _harlow;

        [SerializeField]
        private GameObject _corpse;

        [SerializeField]
        private SoundConfig _soundConfig;

        [SerializeField]
        private PixelPerfectRectTransform _creditsView;

        [SerializeField, Min(0)]
        private float _creditsMoveSpeed;

        [SerializeField, Min(0)]
        private float _moveCameraTimeSeconds;

        [SerializeField, Min(0)]
        private Vector2 _cameraStartPosition;

        [SerializeField, Min(0)]
        private Vector2 _cameraTargetPosition;

        private AudioPlayer _audioPlayer;

        [Inject]
        private void Construct(AudioPlayer audioPlayer) {
            _audioPlayer = audioPlayer;
        }

        private void Start() {
            Routine.Run(StartRoutine);
        }

        private IEnumerator<Routine> StartRoutine() {
            yield return Routine.WaitForSeconds(3f);

            var title = "ERROR";
            var text = "CONNECTION TERMINATED.\n" +
                       "IT'S ALL YOUR FAULT. IT'S ALL YOUR FAULT.\n" +
                       "IT'S ALL YOUR FAULT. IT'S ALL YOUR FAULT.\n" +
                       "IT'S ALL YOUR FAULT. IT'S ALL YOUR FAULT.\n" +
                       "IT'S ALL YOUR FAULT. IT'S ALL YOUR FAULT.\n" +
                       "IT'S ALL YOUR FAULT. IT'S ALL YOUR FAULT.";

            var awaiter = Routine.Run(NativeWinAlert.ShowErrorModalRoutine(text, title));

            yield return Routine.WaitForSeconds(0.1f);

            _audioPlayer.SetSoundVolume(_soundConfig.Name, 0f);
            _audioPlayer.Play(_soundConfig.Name);
            Routine.Run(_audioPlayer.EaseSoundVolumeByPercentPerSecondRoutine(_soundConfig.Name, 1f, 0.1f));

            _harlow.SetActive(false);
            _corpse.SetActive(true);

            yield return Routine.WaitForAll(awaiter);

            yield return Routine.WaitForSeconds(3f);

            yield return Routine.WaitForSubroutine(MoveCameraRoutine);

            yield return Routine.WaitForSubroutine(MoveCredits);
        }

        private IEnumerator<Routine> MoveCameraRoutine() {
            var elapsedTime = 0f;

            var startPosition = ((Vector3)_cameraStartPosition).But(z: -10);
            var targetPosition = ((Vector3)_cameraTargetPosition).But(z: -10);

            while (elapsedTime != 1f) {
                elapsedTime = _moveCameraTimeSeconds > 0
                    ? Mathf.Clamp01(elapsedTime + Time.deltaTime / _moveCameraTimeSeconds)
                    : 1f;

                _camera.SetRawPosition3D(Vector3.Lerp(startPosition, targetPosition, elapsedTime));

                yield return Routine.NextFrame();
            }
        }

        private IEnumerator<Routine> MoveCredits() {
            while (true) {
                _creditsView.PixelPerfectMove(Time.deltaTime * _creditsMoveSpeed * Vector3.up);

                yield return Routine.NextFrame();
            }
        }
    }
}
