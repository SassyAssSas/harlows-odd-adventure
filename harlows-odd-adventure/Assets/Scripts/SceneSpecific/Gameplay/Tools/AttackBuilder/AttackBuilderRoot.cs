using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Harlow.Gameplay.Encounters;
using Violoncello.Harlow.Global.UI;
using Violoncello.Routines;
using Zenject;

namespace Violoncello.Harlow.Gameplay.Tools {
    public class AttackBuilderRoot : MonoBehaviour {
        [SerializeField]
        private DodgeBox _dodgebox;

        [SerializeField]
        private Soul _soul;

        [SerializeField]
        private AttackBuilderGraze _graze;

        [SerializeField]
        private PercentageValueDisplay _tensionPointsDisplay;

        [Header("Attack")]
        [SerializeField]
        private AttackStrategy _attackStrategy;

        private AudioPlayer _audioPlayer;

        private CancellationTokenSource cts;

        private InputService input;

        [Inject]
        private void Construct(AudioPlayer audioPlayer) {
            _audioPlayer = audioPlayer;
        }

        private void Awake() {
            cts = new();
            input = new();
        }

        private void Start() {
            Routine.Run(StartRoutine(cts.Token));
        }

        private void OnEnable() {
            input.Enable();
        }

        private void OnDestroy() {
            cts?.Cancel();
            cts.Dispose();
            cts = null;

            input.Disable();
            input.Dispose();
        }

        private IEnumerator<Routine> StartRoutine(CancellationToken cancellationToken) {
            if (_attackStrategy == null) {
                Debug.LogWarning("No attack strategy provided.");
                yield break;
            }

            while (!cancellationToken.IsCancellationRequested) {
                var cts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);

                _graze.ResetTensionPoints();
                _tensionPointsDisplay.Value = 0;
                _attackStrategy.Initialize(_audioPlayer, _dodgebox, _soul);

                Routine.Run(_dodgebox.PerformProjectileAttackRoutine(_attackStrategy, cancellationToken: cts.Token));

                yield return Routine.WaitUntil(input.Development.Restart.WasCompletedThisFrame);

                cts.Cancel();
                cts.Dispose();

                yield return Routine.WaitForSeconds(0.15f);
            }
        }
        
        private void OnDrawGizmos() {
            _attackStrategy.DrawGizmos(_dodgebox, _soul);
            foreach (var module in _attackStrategy.Modules) {
                if (module != null) {
                    module.DrawGizmos(_dodgebox, _soul);
                }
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
