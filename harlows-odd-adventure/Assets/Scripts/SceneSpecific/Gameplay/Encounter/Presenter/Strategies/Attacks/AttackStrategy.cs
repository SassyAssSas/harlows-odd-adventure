using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Routines;

namespace Violoncello.Harlow.Gameplay.Encounters {
    public abstract class AttackStrategy : ScriptableObject {
        [field: SerializeField]
        public Vector2 BoxSize { get; protected set; }

        protected virtual void Reset() {
            BoxSize = new Vector2(4f, 3.5f);
        }

        public abstract IEnumerator<Routine> PerformAttackRoutine(DodgeBox dodgeBox, Soul soul, CancellationToken cancellationToken = default);
    }
}
