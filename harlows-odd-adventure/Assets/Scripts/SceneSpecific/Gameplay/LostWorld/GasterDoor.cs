using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Extensions;
using Violoncello.Routines;
using Zenject;

namespace Violoncello.Harlow.Gameplay.LostWorld {
    public class GasterDoor : PixelPerfectMonobehaviour {
        [SerializeField]
        private PixelPerfectMonobehaviour _door;

        [SerializeField]
        private SpriteAnimation _explosion;

        [SerializeField]
        private GasterChaser _gaster;

        [SerializeField]
        private CanvasGroup _creditsText;

        [SerializeField]
        private CanvasGroup _creditsBackground;

        [SerializeField]
        private SoundConfig _explosionSound;

        [SerializeField]
        private SoundConfig _doorShutSound;

        [SerializeField]
        private SoundConfig _creditsMusic;

        [Header("Door")]
        [SerializeField]
        private Vector2 _doorTargetPosition;

        [SerializeField]
        private float _doorTargetRotation;

        [SerializeField]
        private float _doorMovementTimeSeconds;

        private AudioPlayer _audioPlayer;
        private Player _player;
        private NavigationMenu _navigationMenu;

        [Inject]
        private void Construct(AudioPlayer audioPlayer, Player player, NavigationMenu navigationMenu) {
            _audioPlayer = audioPlayer;
            _player = player;
            _navigationMenu = navigationMenu;
        }  

        public IEnumerator<Routine> PerformRoutine(CancellationToken cancellationToken) {
            _gaster.gameObject.SetActive(true);
            _audioPlayer.StopBackgroundMusic();

            _navigationMenu.CanBeOpened = false;
            _player.EnabledInteractions = false;

            Routine.Run(HandleDoorMovementRoutine(cancellationToken));

            Routine.Run(_audioPlayer.PlayOneShotRoutine(_explosionSound.Name));
            Routine.Run(_explosion.PlayRoutine(cancellationToken));

            yield return Routine.WaitForSeconds(1.4f);

            yield return Routine.WaitForSubroutine(_gaster.CatchPlayerRoutine(cancellationToken));

            yield return Routine.WaitForSeconds(0.075f);

            _gaster.gameObject.SetActive(false);
            _door.transform.eulerAngles = Vector3.zero;
            _door.RawPosition = RawPosition;

            _audioPlayer.PlayOneShot(_doorShutSound.Name);

            yield return Routine.WaitForSubroutine(ShakeRoutine(cancellationToken));

            yield return Routine.WaitForSeconds(1f);

            _creditsBackground.alpha = 1f;

            yield return Routine.WaitForSeconds(0.25f);

            _creditsText.alpha = 1f;

            yield return Routine.WaitForSubroutine(_audioPlayer.PlayOneShotRoutine(_creditsMusic.Name));

            Application.Quit();
            Debug.Log("Quitting the game.");
        }

        private IEnumerator<Routine> HandleDoorMovementRoutine(CancellationToken cancellationToken = default) {
            var elapsedTime = 0f;
            var targetPosition = RawPosition + _doorTargetPosition;

            while (elapsedTime != 1f && !cancellationToken.IsCancellationRequested) {
                elapsedTime = _doorMovementTimeSeconds > 0
                    ? Mathf.Clamp01(elapsedTime + Time.deltaTime / _doorMovementTimeSeconds)
                    : 1f;

                _door.RawPosition = Vector2.Lerp(transform.position, targetPosition, elapsedTime);
                _door.transform.rotation = Quaternion.Euler(0f, 0f, elapsedTime * _doorTargetRotation);

                yield return Routine.NextFrame();    
            }
        }

        private IEnumerator<Routine> ShakeRoutine(CancellationToken cancellationToken) {
            var startPosition = RawPosition;
            var delay = 0.01f;

            for (int i = 0; i < 3; i++) {
                RawPosition = startPosition.But(x: startPosition.x - 0.025f);

                yield return Routine.WaitForSeconds(delay);

                RawPosition = startPosition;

                yield return Routine.WaitForSeconds(delay);

                RawPosition = startPosition.But(x: startPosition.x + 0.025f);

                yield return Routine.WaitForSeconds(delay);
            }
        }

        private void OnDrawGizmos() {
            Gizmos.color = Color.red;
            Gizmos.DrawLine(_door.transform.position, _door.transform.position + (Vector3)_doorTargetPosition);
        }
    }
}
