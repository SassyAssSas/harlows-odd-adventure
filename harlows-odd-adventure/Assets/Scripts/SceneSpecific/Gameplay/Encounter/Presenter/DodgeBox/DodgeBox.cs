using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using UnityEngine;
using Violoncello.Extensions;
using Violoncello.Routines;
using Zenject;

namespace Violoncello.Harlow.Gameplay.Encounters {
    [RequireComponent(typeof(SpriteRenderer))]
    public class DodgeBox : PixelPerfectMonobehaviour {
        [SerializeField, GetComponent]
        private PolygonCollider2D _polygonCollider;

        [SerializeField, GetComponent]
        private SpriteRenderer _spriteRenderer;

        [SerializeField]
        private Soul _soul;
        
        [SerializeField]
        private Graze _graze;

        [Header("Hitboxes")]
        [SerializeField]
        private float _borderWidth = 0.12f;

        [Header("Sounds")]
        [SerializeField]
        private SoundConfig _hurtSfx;

        [SerializeField]
        private SoundConfig _dashSfx;
        
        public Vector2 Size {
            get => _spriteRenderer.size;
            private set => _spriteRenderer.size = value;
        }

        private AudioPlayer _audioPlayer;

        [Inject]
        private void Construct(AudioPlayer audioPlayer) {
            _audioPlayer = audioPlayer;
        }

        public void Resize(Vector2 size) {
            Size = size;

            var outerExtents = size / 2;
            var innerExtents = outerExtents - new Vector2(_borderWidth, _borderWidth);

            _polygonCollider.pathCount = 4;

            var topPoints = new Vector2[4];

            topPoints[0] = new Vector2(-outerExtents.x, outerExtents.y);
            topPoints[1] = new Vector2(outerExtents.x, outerExtents.y);
            topPoints[2] = new Vector2(innerExtents.x, innerExtents.y);
            topPoints[3] = new Vector2(-innerExtents.x, innerExtents.y);

            _polygonCollider.SetPath(0, topPoints);

            var leftPoints = new Vector2[4];

            leftPoints[0] = new Vector2(-outerExtents.x, outerExtents.y);
            leftPoints[1] = new Vector2(-outerExtents.x, -outerExtents.y);
            leftPoints[2] = new Vector2(-innerExtents.x, -innerExtents.y); 
            leftPoints[3] = new Vector2(-innerExtents.x, innerExtents.y);

            _polygonCollider.SetPath(1, leftPoints);

            var bottomPoints = new Vector2[4];

            bottomPoints[0] = new Vector2(-outerExtents.x, -outerExtents.y); 
            bottomPoints[1] = new Vector2(outerExtents.x, -outerExtents.y);
            bottomPoints[2] = new Vector2(innerExtents.x, -innerExtents.y); 
            bottomPoints[3] = new Vector2(-innerExtents.x, -innerExtents.y);

            _polygonCollider.SetPath(2, bottomPoints);

            var rightPoints = new Vector2[4];

            rightPoints[0] = new Vector2(outerExtents.x, -outerExtents.y);
            rightPoints[1] = new Vector2(outerExtents.x, outerExtents.y);
            rightPoints[2] = new Vector2(innerExtents.x, innerExtents.y);
            rightPoints[3] = new Vector2(innerExtents.x, -innerExtents.y);

            _polygonCollider.SetPath(3, rightPoints);
        }

        public IEnumerator<Routine> RotateRoutine(float targetEulerZ, float timeSeconds, RotationDirection direction = RotationDirection.Clockwise, CancellationToken cancellationToken = default) {
            var startEulerZ = transform.eulerAngles.z;

            targetEulerZ %= 360;

            if (targetEulerZ < 0) {
                targetEulerZ += 360;
            }

            var elapsedTime = 0f;

            while (elapsedTime != 1f && !cancellationToken.IsCancellationRequested) {
                elapsedTime = timeSeconds > 0
                    ? Mathf.Clamp01(elapsedTime + Time.deltaTime / timeSeconds)
                    : 1f;

                transform.eulerAngles = transform.eulerAngles.But(z: Mathf.Lerp(startEulerZ, targetEulerZ, elapsedTime));

                yield return Routine.NextFrame();
            }
        }

        public IEnumerator<Routine> ResizeRoutine(Vector2 size, float timeSeconds, CancellationToken cancellationToken = default) {
            var startSize = Size;

            var elapsedTime = 0f;

            while (elapsedTime != 1f && !cancellationToken.IsCancellationRequested) {
                elapsedTime = timeSeconds > 0
                    ? Mathf.Clamp01(elapsedTime + Time.deltaTime / timeSeconds)
                : 1f;

                Size = Vector2.Lerp(startSize, size, elapsedTime);

                yield return Routine.NextFrame();
            }
        }

        public IEnumerator<Routine> MoveRoutine(Vector2 position, float timeSeconds, CancellationToken cancellationToken = default) {
            var startPosition = RoundPosition;

            var elapsedTime = 0f;

            while (elapsedTime != 1f && !cancellationToken.IsCancellationRequested) {
                elapsedTime = timeSeconds > 0
                    ? Mathf.Clamp01(elapsedTime + Time.deltaTime / timeSeconds)
                    : 1f;

                RawPosition = Vector2.Lerp(startPosition, position, elapsedTime);

                yield return Routine.NextFrame();
            }
        }

        public IEnumerator<Routine> PerformProjectileAttackRoutine(AttackStrategy attack, Action<Bullet, Vector2> onHit = null, CancellationToken cancellationToken = default) {
            Resize(attack.BoxSize);
            RawLocalPosition = attack.BoxPosition;
            
            gameObject.SetActive(true);
            _soul.gameObject.SetActive(true);

            _soul.RawPosition = RawPosition;
            _soul.Initialize();

            _graze.Initialize(attack.SecondaryTensionPoints);

            attack.Initialize(_audioPlayer, this, _soul);

            var awaiter = Routine.Run(attack.PerformAttackRoutine(cancellationToken));

            while (!awaiter.IsComplete && !cancellationToken.IsCancellationRequested) {
                if (_soul.TryDash()) {
                    //   _audioPlayer.PlayOneShot(_dashSfx.Name);
                }

                _soul.Move();
                _graze.TryGraze();

                if (!_soul.IsInvincible && _soul.TryGetTouchingBullet(out Bullet bullet)) {
                    Routine.Run(_soul.InvincibilityRoutine(cancellationToken));
                    _audioPlayer.PlayOneShot(_hurtSfx.Name);

                    onHit?.Invoke(bullet, _soul.RoundPosition);
                }

                yield return Routine.NextFrame();
            }

            _soul.gameObject.SetActive(false);
            gameObject.SetActive(false);
        }
    }
}
