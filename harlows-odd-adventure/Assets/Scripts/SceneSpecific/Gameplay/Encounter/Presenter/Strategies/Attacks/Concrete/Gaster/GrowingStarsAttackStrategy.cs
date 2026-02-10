using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Routines;

namespace Violoncello.Harlow.Gameplay.Encounters {
    [CreateAssetMenu(fileName = "gaster-growing-stars", menuName = "Project/Encounters/Attack/Gaster/Growing Stars")]
    public class GrowingStarsAttackStrategy : TimedAttackStrategy {
        [SerializeField]
        private Bullet _bulletPrefab;

        [SerializeField]
        private GasterBlaster _gasterBlasterPrefab;

        [Header("Stars")]
        [SerializeField, Min(0)]
        private int _bulletsPerStarAmount;

        [SerializeField, Min(0)]
        private float _starMinRadius;

        [SerializeField, Min(0)]
        private float _starMaxRadius;

        [SerializeField, Min(0)]
        private float _starRotationSpeed;

        [SerializeField, Min(0)]
        private float _starMovementSpeed;

        [Header("Spawning")]
        [SerializeField, Min(0.001f)]
        private float _starSpawnDelaySeconds;

        [SerializeField, Min(0)]
        private float _spawnAreaVerticalOffset;

        [Header("Star Behavior Timings")]
        [SerializeField, Min(0.001f)]
        private float _starExpandTimeSeconds;

        [SerializeField, Min(0.001f)]
        private float _starShrinkTimeSeconds;

        [SerializeField, Min(0.001f)]
        private float _starStayExpandedTimeSeconds;

        [SerializeField, Min(0.001f)]
        private float _starStayShrinkedTimeSeconds;

        [SerializeField, Min(0.001f)]
        private float _bulletsRotationTimeSeconds;

        [Header("Gaster Blasters")]
        [SerializeField]
        private GasterBlaster.Config[] _gasterBlasterConfigs;

        [SerializeField, Min(0.001f)]
        private float _gasterBlasterSpawnDelaySeconds;

        [Header("Visuals")]
        [SerializeField, Min(1.7f)]
        private float _bulletsRotationEasingIntensity;

        private List<Star> stars;

        protected override void OnValidate() {
            base.OnValidate();

            _gasterBlasterConfigs ??= System.Array.Empty<GasterBlaster.Config>();
        }

        protected override IEnumerator<Routine> OnPerformTimedAttackRoutine(CancellationToken cancellationToken) {
            stars = new();

            yield return Routine.WaitForAll(
                SpawnStarsRoutine(cancellationToken),
                HandleStarsMovementRoutine(cancellationToken)
            );

            foreach (var star in stars) {
                foreach (var bullet in star.Bullets) {
                    Destroy(bullet.gameObject);
                }
            }

            stars.Clear();
        }

        private IEnumerator<Routine> SpawnGasterBlastersRoutine(CancellationToken cancellationToken) {
            while (!cancellationToken.IsCancellationRequested) {
                
                
                yield return Routine.WaitForSeconds(_gasterBlasterSpawnDelaySeconds);
            }
        }

        private IEnumerator<Routine> SpawnStarsRoutine(CancellationToken cancellationToken) {
            var step = 360f / _bulletsPerStarAmount;
            var rightSide = Random.Range(0, 2) == 0;

            while (!cancellationToken.IsCancellationRequested) {
                var center = new Vector3(0f, _spawnAreaVerticalOffset);
                
                var bullets = new List<Bullet>();

                for (int i = 0; i < _bulletsPerStarAmount; i++) {
                    var position = center + Quaternion.Euler(0f, 0f, step * i) * new Vector3(0f, _starMinRadius);
                    var bullet = Instantiate(_bulletPrefab, position, Quaternion.Euler(0f, 0f, step * i));
                    bullet.transform.localScale = new Vector3(2f, 2f, 1f);

                    bullets.Add(bullet);
                }

                var star = new Star(bullets, center, Random.Range(0, 2) == 0 ? -1f : 1f, Random.Range(0f, 259f));

                stars.Add(star);

                Routine.Run(HandleStarBehaviourRoutine(star, cancellationToken));

                rightSide = !rightSide;

                yield return Routine.WaitForSeconds(_starSpawnDelaySeconds);
            }
        }

        private IEnumerator<Routine> HandleStarsMovementRoutine(CancellationToken cancellationToken) {
            while (!cancellationToken.IsCancellationRequested) {
                foreach (var star in stars) {
                    star.Center += _starMovementSpeed * Time.deltaTime * Vector2.down;
                }

                yield return Routine.NextFrame();
            }
        }

        private IEnumerator<Routine> HandleStarBehaviourRoutine(Star star, CancellationToken cancellationToken) {
            while (!cancellationToken.IsCancellationRequested) {
                yield return Routine.DoOverTime(_starExpandTimeSeconds, cancellationToken, (t) => { // Expand
                    star.Expansion = Mathf.Lerp(_starMinRadius, _starMaxRadius, Easing.InQuart(t));
                    star.Rotation += Time.deltaTime * _starRotationSpeed * star.RotationDirection;

                    MoveBullets(star);
                    RotateBulletsOutwards(star);
                });

                yield return Routine.DoOverTime(_starStayExpandedTimeSeconds, cancellationToken, (t) => {
                    star.Rotation += Time.deltaTime * _starRotationSpeed * star.RotationDirection;

                    MoveBullets(star);
                    RotateBulletsOutwards(star);
                });

                yield return Routine.DoOverTime(_bulletsRotationTimeSeconds, cancellationToken, (t) => {
                    star.Rotation += Time.deltaTime * _starRotationSpeed * star.RotationDirection;

                    MoveBullets(star);
                    InterpolateBulletsRotationInwards(star, t);
                });

                yield return Routine.DoOverTime(_starShrinkTimeSeconds, cancellationToken, (t) => { // Shrink
                    star.Expansion = Mathf.Lerp(_starMaxRadius, _starMinRadius, Easing.InQuart(t));
                    star.Rotation += Time.deltaTime * _starRotationSpeed * star.RotationDirection;

                    MoveBullets(star);
                    RotateBulletsInwards(star);
                });

                yield return Routine.DoOverTime(_starStayShrinkedTimeSeconds, cancellationToken, (t) => {
                    star.Rotation += Time.deltaTime * _starRotationSpeed * star.RotationDirection;

                    MoveBullets(star);
                    RotateBulletsInwards(star);
                });

                yield return Routine.DoOverTime(_bulletsRotationTimeSeconds, cancellationToken, (t) => {
                    star.Rotation += Time.deltaTime * _starRotationSpeed * star.RotationDirection;

                    MoveBullets(star);
                    InterpolateBulletsRotationOutwards(star, t);
                });
            }
        }

        private void MoveBullets(Star star) {
            var rotationOffset = 360f / _bulletsPerStarAmount;

            for (int i = 0; i < star.Bullets.Count; i++) {
                var bullet = star.Bullets[i];
                var shift = Quaternion.Euler(0f, 0f, star.Rotation + rotationOffset * i) * new Vector2(0f, star.Expansion);

                bullet.transform.position = star.Center + (Vector2)shift;
            }
        }

        private void RotateBulletsOutwards(Star star) {
            var rotationOffset = 360f / _bulletsPerStarAmount;

            for (int i = 0; i < star.Bullets.Count; i++) {
                var bullet = star.Bullets[i];

                var rotation = star.Rotation + rotationOffset * i;

                bullet.transform.eulerAngles = new Vector3(0f, 0f, rotation);
            }
        }

        private void RotateBulletsInwards(Star star) {
            var rotationOffset = 360f / _bulletsPerStarAmount;

            for (int i = 0; i < star.Bullets.Count; i++) {
                var bullet = star.Bullets[i];

                var rotation = star.Rotation + rotationOffset * i;

                bullet.transform.eulerAngles = new Vector3(0f, 0f, rotation + 180f);
            }
        }

        private void InterpolateBulletsRotationInwards(Star star, float t) {
            var rotationOffset = 360f / _bulletsPerStarAmount;

            for (int i = 0; i < star.Bullets.Count; i++) {
                var bullet = star.Bullets[i];

                var rotation = star.Rotation + rotationOffset * i;

                bullet.transform.eulerAngles = Vector3.LerpUnclamped(new Vector3(0f, 0f, rotation), new Vector3(0f, 0f, rotation + 180f), Easing.InOutBack(t, _bulletsRotationEasingIntensity));
            }
        }

        private void InterpolateBulletsRotationOutwards(Star star, float t) {
            var rotationOffset = 360f / _bulletsPerStarAmount;

            for (int i = 0; i < star.Bullets.Count; i++) {
                var bullet = star.Bullets[i];

                var rotation = star.Rotation + rotationOffset * i;

                bullet.transform.eulerAngles = Vector3.LerpUnclamped(new Vector3(0f, 0f, rotation + 180f), new Vector3(0f, 0f, rotation), Easing.InOutBack(t, _bulletsRotationEasingIntensity));
            }
        }

        public override void DrawGizmos(DodgeBox dodgeBox, Soul soul) {
            foreach (var config in _gasterBlasterConfigs) {
                config.DrawGizmos(dodgeBox.transform.position);
            }
        }

        private class Star {
            public List<Bullet> Bullets { get; }
            public Vector2 Center { get; set; }
            public float RotationDirection { get; set; }

            public float Rotation { get; set; }
            public float Expansion { get; set; }

            public Star(List<Bullet> bullets, Vector2 center, float rotationDirection, float rotation) {
                Bullets = bullets;
                Center = center;
                RotationDirection = rotationDirection;
                Rotation = rotation;
            }
        }
    }
}
