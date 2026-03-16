using UnityEngine;

namespace Violoncello.Harlow.Gameplay {
    [CreateAssetMenu(fileName = "New Status Effect", menuName = "Project/Status Effect")]
    public class StatusEffectConfig : ScriptableObject {
        [field: SerializeField]
        public Sprite Icon { get; private set; }

        [field: SerializeField]
        public Effect Effects { get; private set; }

        [field: SerializeField]
        public EffectType Type { get; private set; }

        [field: SerializeField, Min(1)]
        public int MinLastsTurns { get; private set; }

        [field: SerializeField]
        public int MaxLastsTurns { get; private set; }

        private void OnValidate() {
            MinLastsTurns = Mathf.Max(1, MinLastsTurns);
            MaxLastsTurns = Mathf.Max(MaxLastsTurns, MinLastsTurns);
        }
    }
}
