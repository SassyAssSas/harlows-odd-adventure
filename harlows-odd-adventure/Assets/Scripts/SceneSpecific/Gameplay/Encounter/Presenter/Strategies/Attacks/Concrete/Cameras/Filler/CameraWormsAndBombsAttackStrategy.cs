using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Routines;

namespace Violoncello.Harlow.Gameplay.Encounters {
    [CreateAssetMenu(fileName = "camera-worms-and-bombs", menuName = "Project/Encounters/Attack/Cameras/Worms and Bombs")]
    public class CameraWormsAndBombsAttackStrategy : AttackStrategy {
        [SerializeField]
        private Bullet _boxPrefab;

        [SerializeField]
        private CrossBomb _crossBombPrefab;

        [SerializeField]
        private WarningRay _warningRayPrefab;

        [Header("Spawn Areas")]
        [SerializeField, Min(0f)]
        private float _bombsSpawnLineVerticalDistance;

        [SerializeField, Min(0f)]
        private float _bombsSpawnLineLength;

        [Header("Spawn Delays")]
        [SerializeField, Min(0.001f)]
        private float _wormSpawnDelaySeconds;

        [SerializeField, Min(0.001f)]
        private float _firstBombSpawnDelaySeconds;

        [SerializeField, Min(0.001f)]
        private float _bombsSpawnDelaySeconds;

        [Header("Worms Properties")]
        [SerializeField, Min(1)]
        private int _wormsAmount;

        [Header("Bomb Properties")]
        [SerializeField, Min(1)]
        private int _bombFlickerCycles;

        [SerializeField]
        private int _bombsColumnsAmount;

        [SerializeField, Min(0.001f)]
        private float _bombFadeInTimeSeconds;

        protected override IEnumerator<Routine> OnPerformAttackRoutine(CancellationToken cancellationToken) {
            yield return Routine.WaitForAll(
               SpawnBombsRoutine(cancellationToken)
            );
        }

        private IEnumerator<Routine> SpawnWormsRoutine(CancellationToken cancellationToken) {
            yield break;
        }

        private IEnumerator<Routine> SpawnBombsRoutine(CancellationToken cancellationToken) {
            yield return Routine.WaitForSeconds(_firstBombSpawnDelaySeconds, cancellationToken);

            var fairnessSystem = new WeightsFairnessSystem(_bombsColumnsAmount, 1f);

            var bombsLineStart = DodgeBox.RawPosition + new Vector2(-_bombsSpawnLineLength / 2f, _bombsSpawnLineVerticalDistance);
            var step = _bombsSpawnLineLength / (_bombsColumnsAmount - 1);

            while (!cancellationToken.IsCancellationRequested) {
                var id = fairnessSystem.GetRandomIdAndRecalculateWeights();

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

        public override void DrawGizmos(DodgeBox dodgeBox, Soul soul) {
            var markerSize = new Vector2(0.25f, 0.25f);

            var bombsLineStart = dodgeBox.transform.position + new Vector3(-_bombsSpawnLineLength / 2f, _bombsSpawnLineVerticalDistance);
            var bombsLineEnd = dodgeBox.transform.position + new Vector3(_bombsSpawnLineLength / 2f, _bombsSpawnLineVerticalDistance);
            var step = 1f / (_bombsColumnsAmount - 1);

            Gizmos.color = Color.green;
            Gizmos.DrawLine(bombsLineStart, bombsLineEnd);

            for (int i = 0; i < _bombsColumnsAmount; i++) {
                Gizmos.DrawCube(Vector2.Lerp(bombsLineStart, bombsLineEnd, step * i), markerSize);
            }
        }
    }
}
