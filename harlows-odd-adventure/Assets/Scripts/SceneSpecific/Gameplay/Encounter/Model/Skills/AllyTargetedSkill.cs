using UnityEngine;

namespace Violoncello.Harlow.Gameplay {
    [CreateAssetMenu(fileName = "New Ally Targeted Skill", menuName = "Project/Ally Targeted Skill")]
    public class AllyTargetedSkill : Skill {
        [field: SerializeField]
        public bool AffectAllAllies { get; private set; }
    }
}
