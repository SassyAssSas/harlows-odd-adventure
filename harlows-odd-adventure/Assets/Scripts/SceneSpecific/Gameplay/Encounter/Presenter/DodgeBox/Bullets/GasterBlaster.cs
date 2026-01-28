using System;
using System.Collections.Generic;
using System.Threading;
using TMPro;
using UnityEngine;
using Violoncello.Extensions;
using Violoncello.Harlow.Gameplay.Encounters;
using Violoncello.Routines;

namespace Violoncello.Harlow.Gameplay {
    public class GasterBlaster : PixelPerfectMonobehaviour {
        [SerializeField]
        private GasterBlasterBeam _beam;

        [SerializeField]
        private SoundConfig _entranceSound;

        [SerializeField]
        private SoundConfig _shootSound;

        [SerializeField]
        private SoundConfig _secondaryShootSound;

        private SpriteRenderer _srBuffer;
        public SpriteRenderer SpriteRenderer => this.GetComponentBuffer(ref _srBuffer);

        private Animator _animator;
        public Animator Animator => this.GetComponentBuffer(ref _animator);

        private AudioPlayer _audioPlayer;

        protected override void Awake() {
            base.Awake();

            SpriteRenderer.color = SpriteRenderer.color.But(a: 0f);
        }

        public void Initialize(AudioPlayer audioPlayer) {
            _audioPlayer = audioPlayer;
        }

        public IEnumerator<Routine> PerformRoutine(Config config, CancellationToken cancellationToken) {
            return PerformRoutine(config.SpawnPosition, config.ShootPosition, config.SpawnRotation, config.ShootRotation, config.ShootDelaySeconds, cancellationToken);
        } 

        public IEnumerator<Routine> PerformRoutine(Vector2 startPosition, Vector2 targetPosition, float startRotation, float targetRotation, float delaySeconds, CancellationToken cancellationToken) {
            SpriteRenderer.color = SpriteRenderer.color.But(a: 1f);

            _audioPlayer.PlayOneShot(_entranceSound.Name);
            yield return Routine.WaitForAll(
                Routine.Run(MoveRoutine(startPosition, targetPosition, startRotation, targetRotation, cancellationToken))
            );

            yield return Routine.WaitForSeconds(delaySeconds, cancellationToken);

            if (cancellationToken.IsCancellationRequested) {
                Destroy(gameObject);
                yield break;
            }

            yield return Routine.WaitForSubroutine(ShootRoutine(0.75f, cancellationToken));

            Destroy(gameObject);
        }

        private IEnumerator<Routine> MoveRoutine(Vector2 startPosition, Vector2 targetPosition, float startRotation, float targetRotation, CancellationToken cancellationToken) {
            var elapsedTime = 0f;

            while (elapsedTime != 1f && !cancellationToken.IsCancellationRequested) {
                elapsedTime = Mathf.Clamp01(elapsedTime + Time.deltaTime / 0.4f);

                var t = Easing.OutCirc(elapsedTime);

                RawPosition = Vector2.Lerp(startPosition, targetPosition, t);

                var rotation = transform.eulerAngles;
                rotation.z = Mathf.Lerp(startRotation, targetRotation, t);

                transform.eulerAngles = rotation;

                yield return Routine.NextFrame();
            }
        }

        private IEnumerator<Routine> ShootRoutine(float timeSeconds, CancellationToken cancellationToken) {
            Animator.Play("shoot-start");

            _audioPlayer.PlayOneShot(_shootSound.Name);
            _audioPlayer.PlayOneShot(_secondaryShootSound.Name);

            var startPosition = RawPosition;
            var targetPosition = RawPosition3D + transform.up * 20;

            _beam.gameObject.SetActive(true);
            var beamAwaiter = Routine.Run(_beam.PerformRoutine(cancellationToken));

            var elapsedTime = 0f;

            while (elapsedTime != 1f && !cancellationToken.IsCancellationRequested) {
                elapsedTime = timeSeconds > 0
                    ? Mathf.Clamp01(elapsedTime + Time.deltaTime / timeSeconds)
                    : 1f;

                var t = Easing.InQuad(elapsedTime);

                RawPosition = Vector2.Lerp(startPosition, targetPosition, t);

                yield return Routine.NextFrame();
            }

            yield return Routine.WaitForAll(beamAwaiter);

            _beam.gameObject.SetActive(false);
            Animator.Play("empty");
        }

        [Serializable]
        public class Config {
            [Header("Spawn")]
            [field: SerializeField]
            public Vector2 SpawnPosition { get; set; }

            [field: SerializeField]
            public float SpawnRotation { get; set; }

            [Header("Shoot")]
            [field: SerializeField]
            public Vector2 ShootPosition { get; set; }

            [field: SerializeField]
            public float ShootRotation { get; set; }

            [field: SerializeField, Min(0f)]
            public float ShootDelaySeconds { get; set; }

            public void DrawGizmos(Vector2 offset = default) {
                var markerSize = new Vector3(0.25f, 0.25f);
                var spawnPosition = offset + SpawnPosition;
                var shootPosition = offset + ShootPosition;
                var shootDirection = (Vector2)(Quaternion.Euler(0f, 0f, ShootRotation) * Vector2.down);

                Gizmos.color = Color.yellow;

                Gizmos.DrawCube(spawnPosition, markerSize);
                Gizmos.DrawLine(spawnPosition, shootPosition);

                Gizmos.color = Color.red;

                Gizmos.DrawCube(shootPosition, markerSize);
                Gizmos.DrawLine(shootPosition, shootPosition + shootDirection);
            }
        }
    }
}
