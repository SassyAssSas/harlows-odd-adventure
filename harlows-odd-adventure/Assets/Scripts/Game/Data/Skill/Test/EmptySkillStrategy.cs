using System.Collections.Generic;
using UnityEngine;
using Violoncello.Routines;

namespace Violoncello.Bluename {
    [CreateAssetMenu(fileName = "empty-skill-strategy", menuName = "Project/Empty Skill Strategy")]
    public class EmptySkillStrategy : EnemyTargetSkillStragegy {
        public override IEnumerator<Routine> PerformSkillRoutine() {
            yield break;
        }

        public override IEnumerator<Routine> SelectTargetRoutine(string[] enemy) {
            yield break;
        }
    }
}
