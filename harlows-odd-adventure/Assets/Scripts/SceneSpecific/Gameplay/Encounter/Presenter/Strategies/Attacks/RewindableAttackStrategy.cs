using System;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Routines;

namespace Violoncello.Harlow.Gameplay.Encounters {
    public abstract class RewindableAttackStrategy : AttackStrategy {
        [Header("Rewinding")]
        [SerializeField]
        private RecordSign _recordSignPrefab;

        [SerializeField, Min(0f)]
        private float _timeUntilRewindSeconds = 4f;

        [SerializeField, Min(0f)]
        private float _slowdownTimeSeconds = 1f;
        
        protected float AttackTimeScale { get; private set; }
        protected float AttackScaledDeltaTime => Time.deltaTime * AttackTimeScale;

        protected sealed override IEnumerator<Routine> OnPerformAttackRoutine(CancellationToken cancellationToken) {
            AttackTimeScale = 1f;

            var recordSign = Instantiate(_recordSignPrefab);
            recordSign.MoveToDodgeBoxCorner(DodgeBox);
            recordSign.RecordAndResetFlicker(cancellationToken);

            var cts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);

            Routine.Run(OnPerformRewindableAttackRoutine(cts.Token));

            yield return Routine.DoOverTime(_timeUntilRewindSeconds, PlayerLoopTiming.FixedUpdate, cancellationToken, (t) => {
                SaveState();
            });
            
            yield return Routine.DoOverTime(_slowdownTimeSeconds, PlayerLoopTiming.FixedUpdate,  cancellationToken, (t) => {
                AttackTimeScale = 1f - t;
                SaveState();
            });

            cts.Cancel();
            cts.Dispose();

            AttackTimeScale = 1f;

            recordSign.RewindAndResetFlicker(cancellationToken);

            yield return Routine.WaitForSubroutine(RewindRoutine(cancellationToken));

            Destroy(recordSign.gameObject);

            OnAttackFinished();
        }

        protected abstract IEnumerator<Routine> OnPerformRewindableAttackRoutine(CancellationToken cancellationToken);
        protected abstract void OnAttackFinished();

        protected abstract void SaveState();
        protected abstract IEnumerator<Routine> RewindRoutine(CancellationToken cancellationToken);

        public static void ApplyStatesAndDestroyExcess<T>(IList<T> objects, IList<IAttackObjectState<T>> states) where T : MonoBehaviour {
            if (objects.Count > states.Count) {
                for (int i = objects.Count - 1; i >= states.Count; i--) {
                    Destroy(objects[i].gameObject);
                    objects.RemoveAt(i);
                }
            }

            for (int i = 0; i < states.Count; i++) {
                states[i].Apply(objects[i]);
            }
        }

        public static void ApplyStatesAndDisposeExcess<T>(IList<T> objects, IList<IAttackObjectState<T>> states) where T : IDisposable {
            if (objects.Count > states.Count) {
                for (int i = objects.Count - 1; i >= states.Count; i--) {
                    objects[i].Dispose();
                    objects.RemoveAt(i);
                }
            }

            for (int i = 0; i < states.Count; i++) {
                states[i].Apply(objects[i]);
            }
        }

        protected float GetAttackTimeScale() {
            return AttackTimeScale;
        }

        protected float GetAttackScaledDeltaTime() {
            return AttackScaledDeltaTime;
        }
    }
}
