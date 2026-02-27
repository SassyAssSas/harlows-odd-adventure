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

            Routine.Run(_dodgebox.PerformProjectileAttackRoutine(_attackStrategy, cancellationToken: cancellationToken));
        }

        private void OnDrawGizmos() {
            _attackStrategy.DrawGizmos(_dodgebox, _soul);
            foreach (var module in _attackStrategy.Modules) {
                module.DrawGizmos(_dodgebox, _soul);
            }
        }

        public void UpdateDodgeBoxAndSoul() {
            if (_dodgebox == null) {
                Debug.LogWarning("DodgeBox was not assigned in the inspector.");
            }

            if (_soul == null) {
                Debug.LogWarning("Soul was not assigned in the inspector.");
            }

            if (_attackStrategy == null) {
                Debug.LogWarning("AttackStrategy was not assigned in the inspector.");
            }

            _dodgebox.transform.position = _attackStrategy.BoxPosition;
            _dodgebox.Resize(_attackStrategy.BoxSize);
            _soul.transform.position = _attackStrategy.BoxPosition;
        }
    }
}
