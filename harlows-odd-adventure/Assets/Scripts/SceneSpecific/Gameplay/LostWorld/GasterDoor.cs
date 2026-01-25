using System.Collections.Generic;
using System.Threading;
using UnityEngine;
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
        private SoundConfig _explosionSound;

        [SerializeField]
        private SoundConfig _doorShutSound;

        [Header("Door")]
        [SerializeField]
        private Vector2 _doorTargetPosition;

        [SerializeField]
        private float _doorTargetRotation;

        [SerializeField]
        private float _doorMovementTimeSeconds;

        private AudioPlayer _audioPlayer;

        [Inject]
        private void Construct(AudioPlayer audioPlayer) {
            _audioPlayer = audioPlayer;
        }  

        public IEnumerator<Routine> PerformRoutine(CancellationToken cancellationToken) {
            _gaster.gameObject.SetActive(true);
            _audioPlayer.StopBackgroundMusic();

            Routine.Run(HandleDoorMovementRoutine(cancellationToken));

            Routine.Run(_audioPlayer.PlayOneShotRoutine(_explosionSound.Name));
            Routine.Run(_explosion.PlayRoutine(cancellationToken));

            yield return Routine.WaitForSeconds(1.25f);

            yield return Routine.WaitForSubroutine(_gaster.CatchPlayerRoutine(cancellationToken));

            yield return Routine.WaitForSeconds(0.075f);

            _gaster.gameObject.SetActive(false);
            _door.transform.eulerAngles = Vector3.zero;
            _door.RawPosition = RawPosition;

            _audioPlayer.PlayOneShot(_doorShutSound.Name);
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

        private void OnDrawGizmos() {
            Gizmos.color = Color.red;
            Gizmos.DrawLine(_door.transform.position, _door.transform.position + (Vector3)_doorTargetPosition);
        }
    }
}
