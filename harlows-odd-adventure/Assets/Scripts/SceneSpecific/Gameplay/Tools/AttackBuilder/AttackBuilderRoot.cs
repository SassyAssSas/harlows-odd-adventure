using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Harlow.Gameplay.Encounters;
using Violoncello.Routines;
using Zenject;

namespace Violoncello.Harlow.Gameplay.Tools {
    public class AttackBuilderRoot : MonoBehaviour {
        [SerializeField]
        private DodgeBox _dodgebox;

        [SerializeField]
        private Soul _soul;

        [SerializeField]
        private AttackStrategy _attackStrategy;

        private AudioPlayer _audioPlayer;

        private CancellationTokenSource cts;

        [Inject]
        private void Construct(AudioPlayer audioPlayer) {
            _audioPlayer = audioPlayer;
        }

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

            _attackStrategy.Initialize(_audioPlayer, _dodgebox, _soul);

            Routine.Run(UpdateRoutine(cancellationToken));
            Routine.Run(_attackStrategy.PerformAttackRoutine(cancellationToken));
        }

        private IEnumerator<Routine> UpdateRoutine(CancellationToken cancellationToken) {
            while (!cancellationToken.IsCancellationRequested) {
                _soul.Move();

                yield return Routine.NextFrame();
            }
        }
    }
}
