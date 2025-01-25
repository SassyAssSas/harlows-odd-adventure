using UnityEditor.Animations;
using UnityEngine;

namespace Violoncello.Bluename {
    [CreateAssetMenu(menuName = "Project/Party Member", fileName = "New Party Member")]
    public class PartyMemberConfig : ScriptableObject {
        [field: Header("Overworld")]
        [field: SerializeField]
        public AnimatorController AnimatorController { get; private set; }

        [field: Header("Encounters")]
        [field: SerializeField]
        public Sprite EncounterIcon { get; private set; }
    }
}
