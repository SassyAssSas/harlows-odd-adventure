using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Extensions;
using Violoncello.Routines;

namespace Violoncello.Harlow.Gameplay.Encounters {
    [CreateAssetMenu(fileName = "camera-box-lines-with-bombs", menuName = "Project/Encounters/Attack/Cameras/Box Lines with Bombs")]
    public class CameraBoxLinesWithBombsAttackStrategy : AttackStrategy {
        [SerializeField]
        private Bullet _bulletPrefab;

        [SerializeField]
        private CrossBomb _crossBombPrefab;

        [SerializeField]
        private WarningRay _warningRayPrefab;

        [Header("Spawn Areas")]
        [SerializeField, Min(0f)]
        private float _spawnVerticalDistance;

        [SerializeField, Min(0f)]
        private float _spawnRayPointHoritontalDistance;

        [SerializeField, Min(0f)]
        private float _bombsSpawnLineVerticalDistance;

        [SerializeField, Min(0f)]
        private float _bombsSpawnLineLength;

        [Header("Spawn Delays")]
        [SerializeField, Min(0.001f)]
        private float _firstLineSpawnDelaySeconds;

        [SerializeField, Min(0.001f)]
        private float _linesSpawnDelaySeconds;

        [SerializeField, Min(0.001f)]
        private float _firstBombSpawnDelaySeconds;

        [SerializeField, Min(0.001f)]
        private float _bombsSpawnDelaySeconds;

        [Header("Bomb Properties")]
        [SerializeField, Min(1)]
        private int _bombFlickerCycles;

        [Header("Lines Properties")]
        [SerializeField, Min(0)]
        private int _bulletsPerLine;

        [SerializeField, Min(0f)]
        private float _distanceBetweenBoxes;

        [SerializeField, Min(0f)]
        private float _lineHorizontalMovementSpeed;

        [SerializeField, Min(0f)]
        private float _lineVerticalMovementSpeed;

        [SerializeField, Min(0f)]
        private float _bulletRotationRadius;

        [SerializeField, Min(0f)]
        private float _bulletRotationSpeed;

        [Header("Fairness")]
        [SerializeField]
        private int _bombsColumnsAmount;

        [Header("Visuals")]
        [SerializeField, Min(0.001f)]
        private float _bombFadeInTimeSeconds;

        [SerializeField]
        private float _bulletBeginFadeOutDistance;

        [SerializeField, Min(0.001f)]
        private float _bulletFadeOutDistance;

        private List<Line> lines;
        private WeightsFairnessSystem _bombsFairnessSystem;

        protected override IEnumerator<Routine> OnPerformAttackRoutine(CancellationToken cancellationToken) {
            lines = new();
            _bombsFairnessSystem = new(_bombsColumnsAmount, 1f);

            yield return Routine.WaitForAll(
                SpawnBoxesRoutine(cancellationToken),
                HandleLinesMovementRoutine(cancellationToken),
                SpawnBombsRoutine(cancellationToken)
            );
            
            foreach (var line in lines) {
                line.Destroy();
            }

            lines.Clear();
        }

        private IEnumerator<Routine> SpawnBombsRoutine(CancellationToken cancellationToken) {
            yield return Routine.WaitForSeconds(_firstBombSpawnDelaySeconds, cancellationToken);

            var bombsLineStart = DodgeBox.RawPosition + new Vector2(-_bombsSpawnLineLength / 2f, _bombsSpawnLineVerticalDistance);
            var step = _bombsSpawnLineLength / (_bombsColumnsAmount - 1);

            while (!cancellationToken.IsCancellationRequested) {
                var id = _bombsFairnessSystem.GetRandomIdAndRecalculateWeights();

                var bomb = Instantiate(_crossBombPrefab, bombsLineStart + new Vector2(step * id, 0f), new());
                bomb.Initialize(AudioPlayer);

                Routine.Run(HandleBombRoutine(bomb, cancellationToken));

                yield return Routine.WaitForSeconds(_bombsSpawnDelaySeconds, cancellationToken);
            }
        }

        private IEnumerator<Routine> HandleBombRoutine(CrossBomb bomb, CancellationToken cancellationToken) {
            yield return Routine.WaitForSubroutine(bomb.FadeInRoutine(_bombFadeInTimeSeconds, cancellationToken));

            var warning = Instantiate(_warningRayPrefab);
            warning.ShowAndDestroy(bomb.RawPosition, 0.5f, 0f, bomb.CycleTimeSeconds * _bombFlickerCycles, cancellationToken);

            yield return Routine.WaitForSubroutine(bomb.FlickerAndExplodeRoutine(_bombFlickerCycles, cancellationToken));
        }

        private IEnumerator<Routine> SpawnBoxesRoutine(CancellationToken cancellationToken) {
            yield return Routine.WaitForSeconds(_firstLineSpawnDelaySeconds, cancellationToken);

            var direction = RandomEx.Sign;

            while (!cancellationToken.IsCancellationRequested) {
                var startPosition = DodgeBox.RoundPosition + new Vector2(_spawnRayPointHoritontalDistance * -direction, _spawnVerticalDistance);

                var bullets = new List<Bullet>();

                for (int i = 0; i < _bulletsPerLine; i++) {
                    var position = startPosition + new Vector2(_distanceBetweenBoxes * i * direction, 0f);
                    var bullet = Instantiate(_bulletPrefab, position, new());
                    
                    bullets.Add(bullet);
                }

                var line = new Line(bullets, -direction, startPosition, 0f);

                lines.Add(line);

                direction = -direction;

                yield return Routine.WaitForSeconds(_linesSpawnDelaySeconds, cancellationToken);
            }
        }

        private IEnumerator<Routine> HandleLinesMovementRoutine(CancellationToken cancellationToken) {
            var minY = Camera.main.GetMinY() - 1f;

            while (!cancellationToken.IsCancellationRequested) {
                for (int i = lines.Count - 1; i >= 0; i--) {
                    var line = lines[i];

                    line.Position += Time.deltaTime * new Vector2(line.Direction * _lineHorizontalMovementSpeed, -_lineVerticalMovementSpeed);
                    line.Angle += Time.deltaTime * _bulletRotationSpeed * line.Direction;

                    for (int j = 0; j < line.Bullets.Count; j++) {
                        var bullet = line.Bullets[j];

                        Vector2 center = line.Position + new Vector2(_distanceBetweenBoxes * j * -line.Direction, 0f);
                        Vector2 offset = Quaternion.Euler(0f, 0f, line.Angle) * new Vector3(0f, _bulletRotationRadius);

                        bullet.RawPosition = center + offset; 
                        
                        bullet.Alpha = Mathf.Min(
                            Mathf.Clamp01(DodgeBox.RawPosition.x + _bulletBeginFadeOutDistance - Mathf.Abs(bullet.RawPosition.x)) / _bulletFadeOutDistance,
                            Mathf.Clamp01(DodgeBox.RawPosition.y + _spawnVerticalDistance - bullet.RawPosition.y)
                        );
                        
                        if (bullet.RawPosition.y < minY) {
                            lines.RemoveAt(i);
                            line.Destroy();
                            break;
                        }
                    }
                }

                yield return Routine.NextFrame();
            }
        }

        public override void DrawGizmos(DodgeBox dodgeBox, Soul soul) {
            var markerSize = new Vector2(0.25f, 0.25f);

            var leftMarkerPosition = dodgeBox.transform.position + new Vector3(-_spawnRayPointHoritontalDistance, _spawnVerticalDistance);
            var rightMarkerPosition = dodgeBox.transform.position + new Vector3(_spawnRayPointHoritontalDistance, _spawnVerticalDistance);

            Gizmos.color = Color.green;
            Gizmos.DrawLine(leftMarkerPosition, leftMarkerPosition + Vector3.right);
            Gizmos.DrawCube(leftMarkerPosition, markerSize);

            Gizmos.DrawLine(rightMarkerPosition, rightMarkerPosition + Vector3.left);
            Gizmos.DrawCube(rightMarkerPosition, markerSize);

            var bombsLineStart = dodgeBox.transform.position + new Vector3(-_bombsSpawnLineLength / 2f, _bombsSpawnLineVerticalDistance);
            var bombsLineEnd = dodgeBox.transform.position + new Vector3(_bombsSpawnLineLength / 2f, _bombsSpawnLineVerticalDistance);
            var step = 1f / (_bombsColumnsAmount - 1);

            Gizmos.DrawLine(bombsLineStart, bombsLineEnd);

            for (int i = 0; i < _bombsColumnsAmount; i++) {
                Gizmos.DrawCube(Vector2.Lerp(bombsLineStart, bombsLineEnd, step * i), markerSize);
            }
        }

        private class Line {
            public List<Bullet> Bullets { get; set; }
            public float Direction { get; set; }

            public Vector2 Position { get; set; }
            public float Angle { get; set; }

            public Line(List<Bullet> bullets, float direction, Vector2 position, float angle) {
                Bullets = bullets;
                Direction = direction;
                Position = position;
                Angle = angle;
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
