using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Harlow.Gameplay.Encounters;
using Violoncello.Routines;

namespace Violoncello.Harlow.Gameplay.Tools {
    public class AttackBuilderRoot : MonoBehaviour {
        [SerializeField]
        private DodgeBox _dodgebox;

        [SerializeField]
        private Soul _soul;

        [SerializeField]
        private AttackStrategy _attackStrategy;

        private CancellationTokenSource cts;

        private void Awake() {
            cts = new();
        }

        private void Start() {
            Routine.Run(StartRoutine(cts.Token));
        }

        private void OnDestroy() {
            cts?.Cancel();
            cts.Dispose();
            cts = null;
        }

        private IEnumerator<Routine> StartRoutine(CancellationToken cancellationToken) {
            if (_attackStrategy == null) {
                Debug.LogWarning("No attack strategy provided.");
                yield break;
            }

            yield return Routine.NextFrame();

            Routine.Run(UpdateRoutine(cancellationToken));
            Routine.Run(_attackStrategy.PerformAttackRoutine(_dodgebox, _soul, cancellationToken));
        }

        private IEnumerator<Routine> UpdateRoutine(CancellationToken cancellationToken) {
            while (!cancellationToken.IsCancellationRequested) {
                _soul.Move();

                yield return Routine.NextFrame();
            }
        }
    }
}
