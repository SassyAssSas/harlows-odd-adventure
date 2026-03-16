using System.Collections.Generic;
using System.Linq;
using System.Threading;
using UnityEngine;
using Violoncello.Harlow.Gameplay.Encounters;
using Violoncello.Routines;

namespace Violoncello.Harlow.Gameplay {
    [CreateAssetMenu(fileName = "beta-shrinking-encasing-circles", menuName = "Project/Encounters/Attack/Traffic Cones/BETA/Shinking Encasing Circles", order = 1)]
    public class BiasedShrinkingCirclesAttackStrategy : AttackStrategy {
        [SerializeField]
        private Bullet _prefab;

        [Header("Spawn Area")]
        [SerializeField]
        private Vector2 _spawnAreaSize;

        [Header("Spawn Delays")]
        [SerializeField]
        private float _firstCircleSpawnDelaySeconds;

        [SerializeField]
        private float _circleSpawnDelaySeconds;

        [Header("Circle Properties")]
        [SerializeField]
        private int _bulletsPerCircle;

        [SerializeField]
        private float _startRadius;

        [SerializeField]
        private float _targetRadius;

        [SerializeField]
        private float _circleRotationAngles;

        [SerializeField]
        private float _circleShrinkTimeSeconds;

        [SerializeField]
        private float _circleMaxDefaultShrinkTimeDistance;

        [SerializeField]
        private float _circleAdditionalShrinkTimeSecondsPerUnitDistance;

        [SerializeField]
        private float _circleGrowTimeSeconds;

        [Header("Fairness")]
        [SerializeField, Min(1)]
        private int _tensionPointsPerBullet = 1;

        [SerializeField]
        private TimedFairnessGrid _fairnessGrid;
        
        [Header("Visuals")]
        [SerializeField]
        private float _bulletsFadeInTimeSeconds;

        [SerializeField]
        private float _bulletsFadeOutTimeSeconds;

        [Header("Debug")]
        [SerializeField]
        private bool _drawSpawnAreaGizmos = true;

        [SerializeField]
        private bool _drawFairnessGridGizmos = true;

        [SerializeField]
        private bool _drawBlockedCellsGizmos = true;

        protected override void OnValidate() {
            base.OnValidate();

            _fairnessGrid.OnValidate();
        }

        protected override IEnumerator<Routine> OnPerformAttackRoutine(CancellationToken cancellationToken) {
            _fairnessGrid.Initialize();

            yield return Routine.WaitForSubroutine(SpawnCirclesRoutine(cancellationToken));
        }

        private IEnumerator<Routine> SpawnCirclesRoutine(CancellationToken cancellationToken) {
            yield return Routine.WaitForSeconds(_firstCircleSpawnDelaySeconds);

            var shrinkTimeSeconds = _circleShrinkTimeSeconds;
            var center = DodgeBox.RawPosition3D;
            var sign = RandomEx.Sign; 
            var angleStep = 360f / _bulletsPerCircle;

            var step = new Vector2(_spawnAreaSize.x / _fairnessGrid.Size.x, _spawnAreaSize.y / _fairnessGrid.Size.y);
            var zeroCellPosition = DodgeBox.RawPosition - _spawnAreaSize / 2f + step / 2f;

            while (!cancellationToken.IsCancellationRequested) {
                var bullets = new List<Bullet>();
                var bigBullet = true;

                for (int i = 0; i < _bulletsPerCircle; i++) {
                    var angle = angleStep * i;
                    var position = center + Quaternion.Euler(0f, 0f, angle) * new Vector2(0f, _startRadius);

                    var bullet = Instantiate(_prefab, position, Quaternion.Euler(0f, 0f, angle + sign * 90f));
                    bullet.TensionPoints = _tensionPointsPerBullet;

                    if (bigBullet) {
                        bullet.SetLocalScale(2);
                    }

                    bullets.Add(bullet);

                    bigBullet = !bigBullet;
                }

                var circle = new Circle(bullets, center, sign, shrinkTimeSeconds);

                Routine.Run(HandleCircleRoutine(circle, cancellationToken));

                yield return Routine.WaitForSeconds(_circleSpawnDelaySeconds);

                if (!_fairnessGrid.TrySelectRandomIndexAndBlockCells(out Vector2Int cellPosition)) {
                    Debug.LogWarning("No avaliable cells.");
                    yield return Routine.WaitForFixedUpdate();
                }

                var newCenter = RandomEx.GetPositionWithinBounds(zeroCellPosition + step * cellPosition, step);
                var distance = Vector2.Distance(center, newCenter);

                shrinkTimeSeconds = distance > _circleMaxDefaultShrinkTimeDistance
                    ? _circleShrinkTimeSeconds + (distance - _circleMaxDefaultShrinkTimeDistance) * _circleAdditionalShrinkTimeSecondsPerUnitDistance
                    : _circleShrinkTimeSeconds;

                center = newCenter;
                sign = -sign;
            }
        }

        private IEnumerator<Routine> HandleCircleRoutine(Circle circle, CancellationToken cancellationToken) {
            Routine.Run(CircleFadeInRoutine(circle, cancellationToken));

            yield return Routine.WaitForSubroutine(ShrinkCircleRoutine(circle, cancellationToken));

            yield return Routine.WaitForAll(
                CircleFadeOutRoutine(circle, cancellationToken),
                GrowCircleRoutine(circle, cancellationToken)
            );

            circle.Destroy();
        }

        private IEnumerator<Routine> ShrinkCircleRoutine(Circle circle, CancellationToken cancellationToken) {
            var elapsedTime = 0f;
            var angleStep = 360f / _bulletsPerCircle;

            while (elapsedTime != 1f && !cancellationToken.IsCancellationRequested) {
                elapsedTime = circle.ShrinkTimeSeconds > 0
                    ? Mathf.Clamp01(elapsedTime + Time.deltaTime / circle.ShrinkTimeSeconds)
                    : 1f;

                var radius = Mathf.Lerp(_startRadius, _targetRadius, Easing.OutSine(elapsedTime));
                var angleOffset = Mathf.Lerp(0f, _circleRotationAngles * circle.RotationDirection, elapsedTime) + circle.Angle;

                for (int i = 0; i < circle.Bullets.Count; i++) {
                    var bullet = circle.Bullets[i];

                    var angle = angleStep * i + angleOffset;
                    var position = Quaternion.Euler(0f, 0f, angle) * (Vector2.up * radius) + circle.Center;
                    var delta = position - bullet.RawPosition3D; 
                    
                    bullet.RawPosition = position;
                    bullet.transform.up = delta;
                }

                yield return Routine.NextFrame();
            }

            circle.Angle += _circleRotationAngles * circle.RotationDirection;
        }

        private IEnumerator<Routine> GrowCircleRoutine(Circle circle, CancellationToken cancellationToken) {
            var elapsedTime = 0f;
            var angleStep = 360f / _bulletsPerCircle;

            while (elapsedTime != 1f && !cancellationToken.IsCancellationRequested) {
                elapsedTime = _circleGrowTimeSeconds > 0
                    ? Mathf.Clamp01(elapsedTime + Time.deltaTime / _circleGrowTimeSeconds)
                    : 1f;

                var radius = Mathf.Lerp(_targetRadius, _startRadius, Easing.InSine(elapsedTime));
                var angleOffset = Mathf.Lerp(0f, _circleRotationAngles * circle.RotationDirection, elapsedTime) + circle.Angle;

                for (int i = 0; i < circle.Bullets.Count; i++) {
                    var bullet = circle.Bullets[i];

                    var angle = angleStep * i + angleOffset;
                    var position = Quaternion.Euler(0f, 0f, angle) * (Vector2.up * radius) + circle.Center;
                    var delta = position - bullet.RawPosition3D;

                    bullet.RawPosition = position;
                    bullet.transform.up = delta;
                }

                yield return Routine.NextFrame();
            }

            circle.Angle += _circleRotationAngles * circle.RotationDirection;
        }

        private IEnumerator<Routine> CircleFadeInRoutine(Circle circle, CancellationToken cancellationToken) {
            yield return Routine.WaitForAll(circle.Bullets.Select(b => Routine.Run(b.FadeInRoutine(_bulletsFadeInTimeSeconds, cancellationToken))));
        }

        private IEnumerator<Routine> CircleFadeOutRoutine(Circle circle, CancellationToken cancellationToken) {
            yield return Routine.WaitForAll(circle.Bullets.Select(b => Routine.Run(b.FadeOutRoutine(_bulletsFadeOutTimeSeconds, cancellationToken))));
        }

        public override void DrawGizmos(DodgeBox dodgeBox, Soul soul) {
            if (_drawBlockedCellsGizmos && _fairnessGrid.BlockTimes != null) {
                Gizmos.color = new Color(1f, 0f, 0f, 0.2f);
                var step = new Vector2(_spawnAreaSize.x / _fairnessGrid.Size.x, _spawnAreaSize.y / _fairnessGrid.Size.y);
                var startPosition = (Vector2)dodgeBox.transform.position - _spawnAreaSize / 2f + step / 2f;

                for (int x = 0; x < _fairnessGrid.Size.x; x++) {
                    for (int y = 0; y < _fairnessGrid.Size.y; y++) {
                        if (_fairnessGrid.BlockTimes[x][y] > Time.timeAsDouble) {
                            Gizmos.DrawCube(startPosition + new Vector2(step.x * x, step.y * y), step);
                        }
                    }
                }
            }

            if (_drawFairnessGridGizmos) {
                Gizmos.color = new Color(1f, 1f, 0f, 0.4f);
                var startPosition = (Vector2)dodgeBox.transform.position - _spawnAreaSize / 2f;
                var step = new Vector2(_spawnAreaSize.x / _fairnessGrid.Size.x, _spawnAreaSize.y / _fairnessGrid.Size.y);

                for (int i = 0; i < _fairnessGrid.Size.x; i++) {
                    var from = startPosition + new Vector2(step.x * i, 0f);
                    var to = from + new Vector2(0f, _spawnAreaSize.y);

                    Gizmos.DrawLine(from, to);
                }

                for (int i = 0; i < _fairnessGrid.Size.y; i++) {
                    var from = startPosition + new Vector2(0f, step.y * i);
                    var to = from + new Vector2(_spawnAreaSize.x, 0f);

                    Gizmos.DrawLine(from, to);
                }
            }

            if (_drawSpawnAreaGizmos) {
                Gizmos.color = Color.green;
                Gizmos.DrawWireCube(dodgeBox.transform.position, _spawnAreaSize);
            }
        }

        private class Circle {
            public List<Bullet> Bullets { get; }
            public Vector3 Center { get; }
            public float RotationDirection { get; }
            public float ShrinkTimeSeconds { get; }
            
            public float Angle { get; set; }
            
            public Circle(List<Bullet> bullets, Vector3 center, float rotationDirection, float shrinkTimeSeconds) {
                Bullets = bullets;
                Center = center;
                RotationDirection = rotationDirection;
                ShrinkTimeSeconds = shrinkTimeSeconds;
            }

            public void Destroy() {
                foreach (var bullet in Bullets) {
                    Object.Destroy(bullet.gameObject);
                }

                Bullets.Clear();
            }
        }
    }
}
