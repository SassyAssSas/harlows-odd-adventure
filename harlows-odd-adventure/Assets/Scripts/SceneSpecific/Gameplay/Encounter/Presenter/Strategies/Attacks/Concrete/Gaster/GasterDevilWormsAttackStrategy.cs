using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Routines;

namespace Violoncello.Harlow.Gameplay.Encounters {
    [CreateAssetMenu(fileName = "gaster-devil-worms", menuName = "Project/Encounters/Attack/Gaster/Devil Worms")]
    public class GasterDevilWormsAttackStrategy : AttackStrategy {
        [SerializeField]
        private Bullet _bulletPrefab;

        [SerializeField]
        private GasterBlaster _gasterBlasterPrefab;

        [Header("Fairness")]
        [SerializeField, Min(0f)]
        private float _gasterBlastersWeightsCost;

        [SerializeField, Min(0f)]
        private float _tensionPointsPerWormBullet;

        [Header("Spawning")]
        [SerializeField, Min(0f)]
        private float _maxCenterDistance;

        [SerializeField]
        private int _wormsAmount;

        [Header("Spawn Delays")]
        [SerializeField, Min(0f)]
        private float _wormBulletsSpawnDelay;

        [SerializeField, Min(0f)]
        private float _firstGasterBlasterSpawnDelay;

        [SerializeField, Min(0f)]
        private float _gasterBlasterSpawnDelay;

        [Header("Worms Properties")]
        [SerializeField, Min(0)]
        private int _bulletsPerWorm;

        [SerializeField, Min(0f)]
        private float _wormRotationSpeed;

        [SerializeField, Min(0f)]
        private float _wormFirstChangeSideAdditionalDelaySeconds;

        [SerializeField, Min(0f)]
        private float _wormChangeSideDelaySeconds;

        [SerializeField, Min(0f)]
        private float _wormChangeSideTimeSeconds;

        [Header("Worm Bullets Size")]
        [SerializeField, Min(0f)]
        private float _wormBulletMinSize;

        [SerializeField, Min(0f)]
        private float _wormBulletMaxSize;
        
        [Header("Worm Bullets Rotation")]
        [SerializeField, Min(0f)]
        private float _wormBulletRotationOffset;

        [SerializeField, Min(0f)]
        private float _wormBulletRotationSpeed;

        [Header("Visuals")]
        [SerializeField, Min(0f)]
        private float _bulletFadeInTimeSeconds;

        [Header("Gaster Blasters")]
        [SerializeField, Min(0f)]
        private float _gasterBlastersShootDelaySeconds;

        [SerializeField]
        private GasterBlaster.Config[] _topHorizontalGasterBlastersConfigs;

        [SerializeField]
        private GasterBlaster.Config[] _bottomHorizontalGasterBlastersConfigs;

        [SerializeField]
        private GasterBlaster.Config[] _leftVerticalGasterBlastersConfigs;

        [SerializeField]
        private GasterBlaster.Config[] _rightVerticalGasterBlastersConfigs;

        protected override IEnumerator<Routine> OnPerformAttackRoutine(CancellationToken cancellationToken) {
            yield return Routine.WaitForAll(
                SpawnBulletsRoutine(cancellationToken),
                SpawnGasterBlasterRoutine(cancellationToken)
            );
        }

        private IEnumerator<Routine> SpawnGasterBlasterRoutine(CancellationToken cancellationToken) {
            yield return Routine.WaitForSeconds(_firstGasterBlasterSpawnDelay, cancellationToken);

            var horizontalGasterBlasterConfigs = new GasterBlaster.Config[][] {
                _topHorizontalGasterBlastersConfigs,
                _bottomHorizontalGasterBlastersConfigs
            };

            var verticalGasterBlasterConfigs = new GasterBlaster.Config[][] {
                _leftVerticalGasterBlastersConfigs,
                _rightVerticalGasterBlastersConfigs
            };

            var horizontalWeights = new WeightsFairnessSystem(horizontalGasterBlasterConfigs.Length, _gasterBlastersWeightsCost);
            var verticalWeights = new WeightsFairnessSystem(verticalGasterBlasterConfigs.Length, _gasterBlastersWeightsCost);

            while (!cancellationToken.IsCancellationRequested) {
                var group = horizontalGasterBlasterConfigs[horizontalWeights.GetRandomIdAndRecalculateWeights()];
                var config = group[Random.Range(0, group.Length)].CopyWithOffset(DodgeBox.RoundPosition);

                var blaster = Instantiate(_gasterBlasterPrefab, config.SpawnPosition, new());
                blaster.SetLocalScale(2);
                blaster.Initialize(AudioPlayer);

                Routine.Run(blaster.PerformRoutine(config, _gasterBlastersShootDelaySeconds, cancellationToken));

                yield return Routine.WaitForSeconds(_gasterBlasterSpawnDelay, cancellationToken);
                if (cancellationToken.IsCancellationRequested) {
                    break;
                }

                group = verticalGasterBlasterConfigs[verticalWeights.GetRandomIdAndRecalculateWeights()];
                config = group[Random.Range(0, group.Length)].CopyWithOffset(DodgeBox.RoundPosition);

                blaster = Instantiate(_gasterBlasterPrefab, config.SpawnPosition, new());
                blaster.SetLocalScale(2);
                blaster.Initialize(AudioPlayer);

                Routine.Run(blaster.PerformRoutine(config, _gasterBlastersShootDelaySeconds, cancellationToken));

                yield return Routine.WaitForSeconds(_gasterBlasterSpawnDelay, cancellationToken);
            }
        }

        private IEnumerator<Routine> SpawnBulletsRoutine(CancellationToken cancellationToken) {
            var angleOffset = RandomEx.Angle;
            var angleStep = 360f / _wormsAmount;
            var angle = RandomEx.Angle;
            var rotationDirection = RandomEx.Sign;

            for (int i = 0; i < _bulletsPerWorm; i++) {
                var size = Mathf.Lerp(_wormBulletMaxSize, _wormBulletMinSize, (i + 1f) / _wormsAmount);

                var bullets = new List<Bullet>(_bulletsPerWorm);

                for (int j = 0; j < _wormsAmount; j++) {
                    var position = DodgeBox.RoundPosition3D + Quaternion.Euler(0f, 0f, angleOffset + angleStep * j) * new Vector3(0f, _maxCenterDistance);

                    var bullet = Instantiate(_bulletPrefab, position, new());
                    bullet.SetLocalScale(size);
                    bullet.SortingOrder -= i;
                    bullet.TensionPoints = _tensionPointsPerWormBullet;

                    Routine.Run(bullet.FadeInRoutine(_bulletFadeInTimeSeconds, cancellationToken));

                    bullets.Add(bullet);
                }

                var circle = new Circle(bullets, rotationDirection, angleOffset, 0f, _maxCenterDistance, angle);

                Routine.Run(HandleCircleRoutine(circle, cancellationToken));

                yield return Routine.WaitForSeconds(_wormBulletsSpawnDelay, cancellationToken);
            }
        }

        private IEnumerator<Routine> HandleCircleRoutine(Circle circle, CancellationToken cancellationToken) {
            yield return Routine.DoOverTime(_wormFirstChangeSideAdditionalDelaySeconds, cancellationToken, (t) => {
                RotateCircle(circle);
            });

            while (!cancellationToken.IsCancellationRequested) {
                var angleStep = 360f / _wormsAmount;

                yield return Routine.DoOverTime(_wormChangeSideDelaySeconds, cancellationToken, (t) => {
                    RotateCircle(circle);
                });

                yield return Routine.DoOverTime(_wormChangeSideTimeSeconds, cancellationToken, (t) => {
                    circle.Radius = Mathf.Lerp(_maxCenterDistance, -_maxCenterDistance, Easing.InOutSine(t));
                    
                    RotateCircle(circle);
                });

                yield return Routine.DoOverTime(_wormChangeSideDelaySeconds, cancellationToken, (t) => {
                    RotateCircle(circle);
                });

                yield return Routine.DoOverTime(_wormChangeSideTimeSeconds, cancellationToken, (t) => {
                    circle.Radius = Mathf.Lerp(-_maxCenterDistance, _maxCenterDistance, Easing.InOutSine(t));

                    RotateCircle(circle);
                });
            }

            circle.Dispose();
        }

        private void RotateCircle(Circle circle) {
            var angleStep = 360f / _wormsAmount;

            circle.Rotation += Time.deltaTime * _wormRotationSpeed * circle.RotationDirection;
            circle.BulletRotation += Time.deltaTime * _wormBulletRotationSpeed * circle.RotationDirection;

            for (int j = 0; j < circle.Bullets.Count; j++) {
                var position = DodgeBox.RoundPosition3D + Quaternion.Euler(0f, 0f, circle.AngleOffset + angleStep * j + circle.Rotation) * new Vector3(0f, circle.Radius);
                var rotation = circle.BulletRotation + _wormBulletRotationOffset * j;

                circle.Bullets[j].SetRawPositionAndRotation(position, rotation);
            }
        }

        public override void DrawGizmos(DodgeBox dodgeBox, Soul soul) {
            Gizmos.color = Color.green;
            GizmosEx.DrawWireCircle(dodgeBox.transform.position, _maxCenterDistance, 36);

            foreach (var config in _topHorizontalGasterBlastersConfigs) {
                config.DrawGizmos(dodgeBox.transform.position);
            }

            foreach (var config in _bottomHorizontalGasterBlastersConfigs) {
                config.DrawGizmos(dodgeBox.transform.position);
            }

            foreach (var config in _leftVerticalGasterBlastersConfigs) {
                config.DrawGizmos(dodgeBox.transform.position);
            }

            foreach (var config in _rightVerticalGasterBlastersConfigs) {
                config.DrawGizmos(dodgeBox.transform.position);
            }
        }

        private class Circle : System.IDisposable {
            public List<Bullet> Bullets { get; }
            public float AngleOffset { get; }
            public float RotationDirection { get; }

            public float Rotation { get; set; }
            public float Radius { get; set; }

            public float BulletRotation { get; set; }

            public Circle(List<Bullet> bullets, float rotationDirection, float angleOffset, float rotation, float radius, float bulletRotation) {
                Bullets = bullets;
                AngleOffset = angleOffset;
                RotationDirection = rotationDirection;
                Rotation = rotation;
                Radius = radius;
                BulletRotation = bulletRotation;
            }

            public void Dispose() {
                Bullets.ClearAndDestroyMonoBehaviourGameObjects();
            }
        }
    }
}
