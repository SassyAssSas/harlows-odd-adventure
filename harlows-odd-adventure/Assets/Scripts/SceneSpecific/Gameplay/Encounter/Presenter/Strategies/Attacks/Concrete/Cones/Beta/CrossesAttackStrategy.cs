using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Extensions;
using Violoncello.Harlow.Gameplay.Encounters;
using Violoncello.Routines;

namespace Violoncello.Harlow.Gameplay {
    [CreateAssetMenu(fileName = "gamma-crosses", menuName = "Project/Encounters/Attack/Traffic Cones/Gamma/Crosses", order = 1)]
    public class CrossesAttackStrategy : AttackStrategy {
        [SerializeField]
        private Bullet _bulletPrefab;

        [SerializeField]
        private LineRenderer _warningLinePrefab;

        [SerializeField, Min(0f)]
        private float _crossesAmount;

        [Header("Spawn Delays")]
        [SerializeField, Min(0)]
        private float _firstSpawnDelaySeconds;

        [SerializeField, Min(0)]
        private float _spawnDelaySeconds;

        [Header("Crosses Properties")]
        [SerializeField, Min(1)]
        private int _bulletsPerCross;

        [SerializeField, Min(0)]
        private float _startRadius;

        [SerializeField, Min(0)]
        private float _chargeRadius;

        [Header("Bullets Properties")]
        [SerializeField, Min(0)]
        private float _bulletInitialMovementSpeed;

        [SerializeField, Min(0)]
        private float _bulletMaxMovementSpeed;

        [SerializeField, Min(0)]
        private float _bulletMovementSpeedAcceleration;

        [Header("Timings")]
        [SerializeField, Min(0)]
        private float _bulletChargeTimeSeconds;

        [Header("Warnings")]
        [SerializeField]
        private float _warningLinesFadeInTimeSeconds;

        [SerializeField]
        private Color _warningLinesColor;

        [SerializeField, Min(0f)]
        private float _warningLinesWidth;

        [SerializeField, Min(0f)]
        private float _warningLinesLength;

        protected override IEnumerator<Routine> OnPerformAttackRoutine(CancellationToken cancellationToken = default) {
            yield return Routine.WaitForAll(
                Routine.Run(SpawnCrossesRoutine(cancellationToken))
            );
        }

        private IEnumerator<Routine> SpawnCrossesRoutine(CancellationToken cancellationToken) {
            yield return Routine.WaitForSeconds(_firstSpawnDelaySeconds, cancellationToken);

            var angleStep = 360f / _bulletsPerCross;
            var weights = new WeightsFairnessSystem(3, 1f);

            for (int i = 0; i < _crossesAmount && !cancellationToken.IsCancellationRequested; i++) {
                var angleOffset = weights.GetRandomIdAndRecalculateWeights() * 30f;

                var bullets = new List<Bullet>(_bulletsPerCross);
                var warningLines = new List<LineRenderer>(_bulletsPerCross);

                for (int j = 0; j < _bulletsPerCross; j++) {
                    var angle = angleOffset + angleStep * j;

                    var position = Soul.RawPosition3D + Quaternion.Euler(0f, 0f, angle) * new Vector3(0f, _startRadius);
                    var rotation = Quaternion.Euler(0f, 0f, angle + 180f);

                    var bullet = Instantiate(_bulletPrefab, position, rotation);
                    bullet.SetLocalScale(2f);
                    bullet.Alpha = 0f;

                    var line = Instantiate(_warningLinePrefab);
                    line.startWidth = _warningLinesWidth;
                    line.endWidth = _warningLinesWidth;

                    line.startColor = _warningLinesColor.But(a: 0f);
                    line.endColor = _warningLinesColor.But(a: 0f);

                    bullets.Add(bullet);
                    warningLines.Add(line);
                }

                var cross = new Cross(bullets, warningLines, Soul.RawPosition, angleOffset);

                Routine.Run(HandleCrossRoutine(cross, cancellationToken));

                yield return Routine.WaitForSeconds(_spawnDelaySeconds, cancellationToken);
            }
        }

        private IEnumerator<Routine> HandleCrossRoutine(Cross cross, CancellationToken cancellationToken) {
            var angleStep = 360f / cross.Bullets.Count;

            yield return Routine.DoOverTime(_bulletChargeTimeSeconds, cancellationToken, (t) => {
                var radius = Mathf.Lerp(_startRadius, _chargeRadius, Easing.InOutSine(t));

                for (int i = 0; i < cross.Bullets.Count; i++) {
                    var bullet = cross.Bullets[i];
                    var line = cross.WarningLines[i];

                    bullet.RawPosition3D = cross.Position + Quaternion.Euler(0f, 0f, cross.Angle + angleStep * i) * new Vector3(0f, radius);
                    bullet.Alpha = Easing.InSine(t);

                    line.SetPosition(0, bullet.RawPosition3D);
                    line.SetPosition(1, bullet.RawPosition3D + bullet.transform.up * _warningLinesLength);
                    SetLineRendererAlpha(line, Easing.InSine(t));
                }
            });

            Routine.Run(CrossWarningLinesFadeOutRoutine(cross, _warningLinesFadeInTimeSeconds, cancellationToken));

            var cameraBounds = Camera.main.GetBounds(Vector2.one);
            var movementSpeed = _bulletInitialMovementSpeed;

            while (!cancellationToken.IsCancellationRequested) {
                movementSpeed += Time.deltaTime * _bulletMovementSpeedAcceleration;
                if (movementSpeed > _bulletMaxMovementSpeed) {
                    movementSpeed = _bulletMaxMovementSpeed;
                }

                for (int i = cross.Bullets.Count - 1; i >= 0; i--) {
                    var bullet = cross.Bullets[i];
                    var line = cross.WarningLines[i];

                    bullet.RawPosition3D += Time.deltaTime * movementSpeed * bullet.transform.up;

                    line.SetPosition(0, bullet.RawPosition3D);
                    line.SetPosition(1, bullet.RawPosition3D + bullet.transform.up * _warningLinesLength);

                    if (!cameraBounds.Contains(bullet.RawPosition3D)) {
                        cross.Bullets.RemoveAt(i);
                        Destroy(bullet.gameObject);
                    }
                }

                yield return Routine.NextFrame();
            }

            cross.Dispose();
        }

        private IEnumerator<Routine> CrossWarningLinesFadeOutRoutine(Cross cross, float timeSeconds, CancellationToken cancellationToken) {
            yield return Routine.DoOverTime(timeSeconds, cancellationToken, (t) => {
                foreach (var line in cross.WarningLines) {
                    SetLineRendererAlpha(line, Easing.OutSine(1f - t));
                }
            });
        }

        private void SetLineRendererAlpha(LineRenderer lineRenderer, float alpha) {
            lineRenderer.startColor = lineRenderer.startColor.But(a: alpha);
            lineRenderer.endColor = lineRenderer.endColor.But(a: 0f);
        }

        private class Cross : System.IDisposable {
            public List<Bullet> Bullets { get; }
            public List<LineRenderer> WarningLines { get; }
            public Vector3 Position { get; }
            public float Angle { get; }

            public Cross(List<Bullet> bullets, List<LineRenderer> warningLines, Vector2 position, float angle) {
                Bullets = bullets;
                WarningLines = warningLines;
                Position = position;
                Angle = angle;
            }

            public void Dispose() {
                Bullets.ClearAndDestroyMonoBehaviourGameObjects();
                WarningLines.ClearAndDestroyComponentGameObjects();
            }
        }
    }
}
