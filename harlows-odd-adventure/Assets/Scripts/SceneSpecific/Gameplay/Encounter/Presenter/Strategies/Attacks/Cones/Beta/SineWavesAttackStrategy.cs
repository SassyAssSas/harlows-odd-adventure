using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Routines;

namespace Violoncello.Harlow.Gameplay.Encounters {
    public class SineWavesAttackStrategy : AttackStrategy {
        [SerializeField]
        private Bullet _trafficConeBulletPrefab;

        [SerializeField]
        private float _attackTimeSeconds;

        [SerializeField]
        private float _spawnDelaySeconds;

        [SerializeField]
        private float _bulletsPerWave;

        protected override IEnumerator<Routine> OnPerformAttack(CancellationToken cancellationToken = default) {
            var cts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);

            Routine.Run(PerformAttackInternalRoutine(cts.Token));

            yield return Routine.WaitForSeconds(_attackTimeSeconds);

            cts.Cancel();
            cts.Dispose();
        }

        private IEnumerator<Routine> PerformAttackInternalRoutine(CancellationToken cancellationToken) {
            while (!cancellationToken.IsCancellationRequested) {
                Routine.Run(SpawnWaveRoutine(cancellationToken));

                yield return Routine.WaitForSeconds(_spawnDelaySeconds);
            }
        }

        private IEnumerator<Routine> SpawnWaveRoutine(CancellationToken cancellationToken) {
            yield break;
        }

    }
}
