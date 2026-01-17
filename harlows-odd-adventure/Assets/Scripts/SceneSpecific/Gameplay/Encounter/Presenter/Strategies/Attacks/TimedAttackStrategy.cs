using System;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Routines;

namespace Violoncello.Harlow.Gameplay.Encounters {
    public abstract class TimedAttackStrategy : AttackStrategy {
        [field: SerializeField]
        protected AttackModule[] Modules { get; private set; } = Array.Empty<AttackModule>();

        [field: SerializeField, Min(0f)]
        protected float AttackTimeSeconds { get; private set; } = 6f;

        public override void Initialize(AudioPlayer audioPlayer, DodgeBox dodgeBox, Soul soul) {
            base.Initialize(audioPlayer, dodgeBox, soul);

            foreach (var module in Modules) {
                module.Initialize(audioPlayer, dodgeBox, soul);
            }
        }

        protected sealed override IEnumerator<Routine> OnPerformAttack(CancellationToken cancellationToken) {
            var cts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);

            Routine.Run(OnPerformTimedAttackRoutine(cts.Token));

            foreach (var module in Modules) {
                Routine.Run(module.PerformRoutine(cts.Token));
            }

            yield return Routine.WaitForSeconds(AttackTimeSeconds);

            cts.Cancel();
            cts.Dispose();
        }

        protected abstract IEnumerator<Routine> OnPerformTimedAttackRoutine(CancellationToken cancellationToken);
    }
}
