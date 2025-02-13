using System.Collections.Generic;
using UnityEngine;
using Violoncello.Routines;

namespace Violoncello.Bluename {
    public abstract class SkillStrategy : ScriptableObject {
        public abstract IEnumerator<Routine> SelectTargetRoutine(string[] enemy);
        public abstract IEnumerator<Routine> PerformSkillRoutine();
    }
}
