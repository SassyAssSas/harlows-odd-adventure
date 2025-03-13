using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Routines;

namespace Violoncello.Harlow.Gameplay.Encounters {
    public abstract class SkillViewStrategy : ScriptableObject {
        public abstract IEnumerator<Routine> PlayRoutine(Animator animator, CancellationToken cancellationToken);
    }
}
