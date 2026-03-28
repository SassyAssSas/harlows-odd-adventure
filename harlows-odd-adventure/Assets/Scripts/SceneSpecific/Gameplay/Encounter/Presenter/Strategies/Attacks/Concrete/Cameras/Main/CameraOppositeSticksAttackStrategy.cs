using System.Collections.Generic;
using System.Linq;
using System.Threading;
using UnityEngine;
using Violoncello.Routines;

namespace Violoncello.Harlow.Gameplay.Encounters {
    [CreateAssetMenu(fileName = "camera-opposite-sticks", menuName = "Project/Encounters/Attack/Cameras/Opposite Sticks")]
    public class CameraOppositeSticksAttackStrategy : RewindableAttackStrategy {
        [Header("Prefabs")]
        [SerializeField]
        private Bullet _bulletPrefab;

        [Header("Spawn Lines")]
        [SerializeField, Min(0f)]
        private float _spawnLineLength;

        [SerializeField, Min(0f)]
        private float _spawnLineDistance;

        [SerializeField, Min(0f)]
        private float _spawnLinesAmount;

        [Header("Spawn Delays")]
        [SerializeField, Min(0f)]
        private float _firstSpawnDelaySeconds;

        [SerializeField, Min(0f)]
        private float _spawnDelaySeconds;

        [Header("Lines Properties")]
        [SerializeField, Min(2)]
        private int _bulletsPerLine = 2;

        [Header("Walls Movement")]
        [SerializeField]
        private float _wallChargeDistance;

        [SerializeField]
        private float _wallChargeTimeSeconds;

        [SerializeField]
        private float _wallMaxMovementSpeed;

        [SerializeField]
        private float _wallAccelerationTimeSeconds;

        [Header("Spawn Animation")]
        [SerializeField, Min(0f)]
        private float _bulletSpawnAnimationRotation;

        [SerializeField, Min(0f)]
        private float _bulletSpawnAnimationDistance;

        [SerializeField, Min(0f)]
        private float _bulletSpawnAnimationMaxScale;

        [SerializeField, Min(0f)]
        private float _bulletSpawnAnimationDelaySeconds;

        [SerializeField, Min(0f)]
        private float _bulletSpawnAnimationTimeSeconds;

        [Header("Fairness")]
        [SerializeField]
        private float _bulletMainTensionPoints;

        private List<Wall> walls;
        private Stack<WallState[]> states;
        
        protected override void OnValidate() {
            base.OnValidate();

            if (_bulletsPerLine % 2 != 0) {
                _bulletsPerLine++;
            }
        }

        protected override IEnumerator<Routine> OnPerformRewindableAttackRoutine(CancellationToken cancellationToken) {
            walls = new();
            states = new();

            yield return Routine.WaitForSubroutine(SpawnBulletsRoutine(cancellationToken));
        }

        protected override void OnAttackFinished() {
            walls.ClearAndDispose();
            states.Clear();
        }

        private IEnumerator<Routine> SpawnBulletsRoutine(CancellationToken cancellationToken) {
            yield return Routine.WaitForSeconds(_firstSpawnDelaySeconds * AttackTimeScale, cancellationToken);

            var orientationFairness = new WeightsFairnessSystem(2, 0.5f);

            for (int i = 0; i < _spawnLinesAmount && !cancellationToken.IsCancellationRequested; i++) {
                if (orientationFairness.GetRandomIdAndRecalculateWeights() == 0) {
                    Routine.Run(SpawnVerticalPairRoutine(RandomEx.Sign, cancellationToken));
                }
                else {
                    Routine.Run(SpawnHorizontalPairRoutine(RandomEx.Sign, cancellationToken));
                }

                yield return Routine.WaitForSeconds(_spawnDelaySeconds * AttackTimeScale, cancellationToken);
            }
        }
        
        private IEnumerator<Routine> SpawnVerticalPairRoutine(float sign, CancellationToken cancellationToken) {
            var length = _bulletsPerLine / 2;
            var step = new Vector2(0f, _spawnLineLength / (_bulletsPerLine - 1));

            var walls = new Wall[2] {
                SpawnWall(length, DodgeBox.RoundPosition + new Vector2(sign * _spawnLineDistance, -_spawnLineLength / 2f), step, new Vector2(-sign, 0f), false),
                SpawnWall(length, DodgeBox.RoundPosition + new Vector2(-sign * _spawnLineDistance, -_spawnLineLength / 2f + step.y * length), step, new Vector2(sign, 0f), true),
            };

            yield return Routine.WaitForSubroutine(HandleWallsPairRoutine(walls, cancellationToken));
        }

        private IEnumerator<Routine> SpawnHorizontalPairRoutine(float sign, CancellationToken cancellationToken) {
            var length = _bulletsPerLine / 2;
            var step = new Vector2(_spawnLineLength / (_bulletsPerLine - 1), 0f);

            var walls = new Wall[2] {
                SpawnWall(length, DodgeBox.RoundPosition + new Vector2(-_spawnLineLength / 2f, sign * _spawnLineDistance), step, new Vector2(0f, -sign), false),
                SpawnWall(length, DodgeBox.RoundPosition + new Vector2(-_spawnLineLength / 2f + step.x * length, -sign * _spawnLineDistance), step, new Vector2(0f, sign), true),
            };

            yield return Routine.WaitForSubroutine(HandleWallsPairRoutine(walls, cancellationToken));
        }

        private IEnumerator<Routine> HandleWallsPairRoutine(Wall[] walls, CancellationToken cancellationToken) {
            yield return Routine.WaitForAll(walls.Select((wall, id) => Routine.Run(AnimateWallSpawnRoutine(wall, cancellationToken))));

            yield return Routine.WaitForAll(walls.Select(wall => Routine.Run(HandleWallRoutine(wall, cancellationToken))));
        }

        private Wall SpawnWall(int length, Vector2 position, Vector2 step, Vector2 movementDirection, bool spawnBackwards) {
            var bullets = new List<Bullet>(length);

            for (int i = 0; i < length; i++) {
                var bullet = Instantiate(_bulletPrefab, position + step * i, new());
                bullet.Alpha = 0f;
                bullet.TensionPoints = _bulletMainTensionPoints;

                bullets.Add(bullet);
            }

            var wall = new Wall(bullets, movementDirection, step, position, spawnBackwards);

            walls.Add(wall);

            return wall;
        }

        private IEnumerator<Routine> HandleWallRoutine(Wall wall, CancellationToken cancellationToken) {
            var startPosition = wall.Position;
            var targetPosition = wall.Position - _wallChargeDistance * wall.MovementDirection;

            yield return Routine.DoOverTime(_wallChargeDistance * AttackTimeScale, cancellationToken, (t) => {
                wall.Position = Vector2.Lerp(startPosition, targetPosition, Easing.InOutSine(t));
                wall.UpdateBullets();
            });

            var movementSpeed = 0f;

            yield return Routine.DoOverTime(_wallAccelerationTimeSeconds * AttackTimeScale, cancellationToken, (t) => {
                movementSpeed = Mathf.Lerp(0f, _wallMaxMovementSpeed, t);

                wall.Position += Time.deltaTime * _wallMaxMovementSpeed * AttackTimeScale * wall.MovementDirection;
                wall.UpdateBullets();
            });

            while (!cancellationToken.IsCancellationRequested) {
                wall.Position += Time.deltaTime * _wallMaxMovementSpeed * AttackTimeScale * wall.MovementDirection;
                wall.UpdateBullets();

                yield return Routine.NextFrame();
            }
        }

        private IEnumerator<Routine> AnimateWallSpawnRoutine(Wall wall, CancellationToken cancellationToken) {
            if (wall.SpawnBackwards) {
                for (int i = wall.Bullets.Count - 1; i >= 0; i--) {
                    var bullet = wall.Bullets[i];

                    Routine.Run(AnimateBulletSpawnRoutine(bullet, wall.MovementDirection, cancellationToken));

                    yield return Routine.WaitForSeconds(_bulletSpawnAnimationDelaySeconds * AttackTimeScale, cancellationToken);
                }
            }
            else {
                for (int i = 0; i < wall.Bullets.Count && !cancellationToken.IsCancellationRequested; i++) {
                    var bullet = wall.Bullets[i];

                    Routine.Run(AnimateBulletSpawnRoutine(bullet, wall.MovementDirection, cancellationToken));

                    yield return Routine.WaitForSeconds(_bulletSpawnAnimationDelaySeconds * AttackTimeScale, cancellationToken);
                }
            }
        }

        private IEnumerator<Routine> AnimateBulletSpawnRoutine(Bullet bullet, Vector2 direction, CancellationToken cancellationToken) {
            var startPosition = bullet.RawPosition - direction * _bulletSpawnAnimationDistance;
            var targetPosition = bullet.RawPosition;

            var startRotation = Mathf.Sign(direction.x + direction.y) * _bulletSpawnAnimationRotation;

            var startScale = _bulletSpawnAnimationMaxScale;
            var targetScale = bullet.transform.localScale.x;

            yield return Routine.DoOverTime(_bulletSpawnAnimationTimeSeconds * AttackTimeScale, cancellationToken, (t) => {
                bullet.Alpha = Easing.OutSine(t);

                var position = Vector2.Lerp(startPosition, targetPosition, t);
                var rotation = Quaternion.Euler(0f, 0f, Mathf.Lerp(startRotation, 0f, t));

                bullet.SetRawPositionAndRotation(position, rotation);
                bullet.SetLocalScale(Mathf.Lerp(startScale, targetScale, t));
            });
        }

        private IEnumerator<Routine> AnimateWallDespawnRoutine(Wall wall, CancellationToken cancellationToken) {
            var awaiters = new List<RoutineAwaiter>();

            if (wall.SpawnBackwards) {
                for (int i = wall.Bullets.Count - 1; i >= 0; i--) {
                    var bullet = wall.Bullets[i];

                    awaiters.Add(Routine.Run(AnimateBulletDespawnRoutine(bullet, wall.MovementDirection, cancellationToken)));

                    yield return Routine.WaitForSeconds(_bulletSpawnAnimationDelaySeconds * AttackTimeScale, cancellationToken);
                }
            }
            else {
                for (int i = 0; i < wall.Bullets.Count && !cancellationToken.IsCancellationRequested; i++) {
                    var bullet = wall.Bullets[i];

                    awaiters.Add(Routine.Run(AnimateBulletDespawnRoutine(bullet, wall.MovementDirection, cancellationToken)));

                    yield return Routine.WaitForSeconds(_bulletSpawnAnimationDelaySeconds * AttackTimeScale, cancellationToken);
                }
            }
                yield return Routine.WaitForAll(awaiters);
        }

        private IEnumerator<Routine> AnimateBulletDespawnRoutine(Bullet bullet, Vector2 direction, CancellationToken cancellationToken) {
            var startPosition = bullet.RawPosition;
            var targetPosition = bullet.RawPosition - direction * _bulletSpawnAnimationDistance;

            var targetRotation = Mathf.Sign(direction.x + direction.y) * _bulletSpawnAnimationRotation;

            var startScale = bullet.transform.localScale.x;
            var targetScale = _bulletSpawnAnimationMaxScale;

            yield return Routine.DoOverTime(_bulletSpawnAnimationTimeSeconds * AttackTimeScale, cancellationToken, (t) => {
                bullet.Alpha = Easing.OutSine(1f - t);

                var position = Vector2.Lerp(startPosition, targetPosition, t);
                var rotation = Quaternion.Euler(0f, 0f, Mathf.Lerp(0f, targetRotation, t));

                bullet.SetRawPositionAndRotation(position, rotation);
                bullet.SetLocalScale(Mathf.Lerp(startScale, targetScale, t));
            });
        }

        protected override void SaveState() {
            var state = new WallState[walls.Count];

            for (int i = 0; i < walls.Count; i++) {
                state[i] = new WallState(walls[i]);
            }

            states.Push(state);
        }

        protected override IEnumerator<Routine> RewindRoutine(CancellationToken cancellationToken) {
            var elapsedTime = 0f;

            WallState[] wallStates = null;

            while (states.Count != 0 && !cancellationToken.IsCancellationRequested) {
                elapsedTime += Time.deltaTime;

                var ratio = elapsedTime / Time.fixedDeltaTime;
                var calls = Mathf.FloorToInt(ratio);
                var rest = ratio - calls;

                elapsedTime -= Time.fixedDeltaTime * calls;

                for (int i = 0; i < calls; i++) {
                    states.TryPop(out wallStates);
                }

                if (wallStates != null) {
                    if (states.TryPeek(out WallState[] nextWallStates)) {
                        var interpolatedLightningsLayers = new WallState[nextWallStates.Length];

                        for (int i = 0; i < interpolatedLightningsLayers.Length; i++) {
                            interpolatedLightningsLayers[i] = WallState.Lerp(wallStates[i], nextWallStates[i], rest);
                        }

                        ApplyAndDisposeExcess(walls, interpolatedLightningsLayers, cancellationToken);
                    }
                    else {
                        ApplyAndDisposeExcess(walls, wallStates, cancellationToken);
                    }
                }

                yield return Routine.NextFrame();
            } 
        }

        private void ApplyAndDisposeExcess(List<Wall> walls, WallState[] states, CancellationToken cancellationToken) {
            if (walls.Count > states.Length) {
                for (int i = walls.Count - 1; i >= states.Length; i--) {
                    Routine.Run(AnimateWallDespawnRoutine(walls[i], cancellationToken))
                           .Then(walls[i].Dispose);

                    walls.RemoveAt(i);
                }
            }

            for (int i = 0; i < states.Length; i++) {
                states[i].Apply(walls[i]);
            }
        }

        public override void DrawGizmos(DodgeBox dodgeBox, Soul soul) {
            Gizmos.color = Color.green;
            var extents = _spawnLineLength / 2f;
            var step = _spawnLineLength / (_bulletsPerLine - 1);

            // Right
            var start = dodgeBox.transform.position + new Vector3(_spawnLineDistance, -extents);
            var end = dodgeBox.transform.position + new Vector3(_spawnLineDistance, extents);

            Gizmos.DrawLine(start, end);
            for (int i = 0; i < _bulletsPerLine; i++) {
                GizmosEx.DrawMarker(start + new Vector3(0f, step * i));
            }

            // Left
            start = dodgeBox.transform.position + new Vector3(-_spawnLineDistance, -extents);
            end = dodgeBox.transform.position + new Vector3(-_spawnLineDistance, extents);
            Gizmos.DrawLine(start, end);
            for (int i = 0; i < _bulletsPerLine; i++) {
                GizmosEx.DrawMarker(start + new Vector3(0f, step * i));
            }

            // Top
            start = dodgeBox.transform.position + new Vector3(-extents, _spawnLineDistance);
            end = dodgeBox.transform.position + new Vector3(extents, _spawnLineDistance);

            Gizmos.DrawLine(start, end);
            for (int i = 0; i < _bulletsPerLine; i++) {
                GizmosEx.DrawMarker(start + new Vector3(step * i, 0f));
            }

            // Bottom
            start = dodgeBox.transform.position + new Vector3(-extents, -_spawnLineDistance);
            end = dodgeBox.transform.position + new Vector3(extents, -_spawnLineDistance);

            Gizmos.DrawLine(start, end);
            for (int i = 0; i < _bulletsPerLine; i++) {
                GizmosEx.DrawMarker(start + new Vector3(step * i, 0f));
            }
        }

        private class Wall : System.IDisposable {
            public List<Bullet> Bullets { get; }
            public Vector2 MovementDirection { get; }
            public Vector2 Step { get; }
            public bool SpawnBackwards { get; }

            public Vector2 Position { get; set; }

            public Wall(List<Bullet> bullets, Vector2 movementDirection, Vector2 step, Vector2 position, bool spawnBackwards) {
                Bullets = bullets;
                MovementDirection = movementDirection;
                Step = step;
                Position = position;
                SpawnBackwards = spawnBackwards;
            }

            public void UpdateBullets() {
                for (int i = 0; i < Bullets.Count; i++) {
                    Bullets[i].RawPosition = Position + Step * i;
                }
            }

            public void Dispose() {
                foreach (var bullet in Bullets) {
                    Destroy(bullet.gameObject);
                }
            }
        }

        private class WallState : IAttackObjectState<Wall> {
            public Vector2 Position { get; set; }

            public WallState(Vector2 position) {
                Position = position;
            }

            public WallState(Wall wall) {
                Position = wall.Position;
            }

            public void Apply(Wall wall) {
                wall.Position = Position;
                wall.UpdateBullets();
            }

            public static WallState Lerp(WallState from, WallState to, float t) {
                var position = Vector2.Lerp(from.Position, to.Position, t);

                return new WallState(position);
            }
        }
    }
}
