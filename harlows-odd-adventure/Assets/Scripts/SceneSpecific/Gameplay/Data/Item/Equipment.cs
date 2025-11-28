using UnityEngine;

namespace Violoncello.Harlow.Gameplay {
    [CreateAssetMenu(fileName = "New Equipment Item", menuName = "Project/Items/Equipment")]
    public class Equipment : Item {
        [field: SerializeField]
        public int Attack { get; private set; }

        [field: SerializeField]
        public int Defense { get; private set; }

        [field: SerializeField]
        public EquipmentType Type { get; private set; }

        [field: SerializeField]
        public bool UseWhitelist { get; private set; }

        [field: SerializeField]
        public Character[] EquipWhilelist { get; private set; }
    }
}
