using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Violoncello.Harlow.Global.UI;

namespace Violoncello.Harlow.Gameplay {
    public class CharacterEquipmentButton : MenuButton {
        public override bool Selected { get; set; }

        [SerializeField]
        private Image _avatar;
        public Sprite Avatar {
            get => _avatar.sprite;
            set => _avatar.sprite = value;
        }

        [SerializeField]
        private TextMeshProUGUI _nameDisplay;
        public string Name {
            get => _nameDisplay.text;
            set => _nameDisplay.text = value;
        }

        [SerializeField]
        private TextMeshProUGUI _weaponDisplay;
        public string Weapon {
            get => _weaponDisplay.text;
            set => _weaponDisplay.text = value;
        }

        [SerializeField]
        private TextMeshProUGUI _armorDisplay;
        public string Armor {
            get => _armorDisplay.text;
            set => _armorDisplay.text = value;
        }

        [SerializeField]
        private TextMeshProUGUI _shieldDisplay;
        public string Shield {
            get => _shieldDisplay.text;
            set => _shieldDisplay.text = value;
        }

        [SerializeField]
        private TextMeshProUGUI _boostDisplay;
        public string Boost {
            get => _boostDisplay.text;
            set => _boostDisplay.text = value;
        }

        public void Initialize(CharacterModel data) {
            const string ItemMissingText = "(None)";

            Avatar = data.Config.MenuAvatar;
            Name = data.Config.Name;

            if (data.Weapon != null) {
                var weaponStatsText = data.Weapon.Attack > 0
                    ? $"(+{data.Weapon.Attack})"
                    : string.Empty;

                Weapon = $"{data.Weapon.Name} {weaponStatsText}";
            }
            else {
                Weapon = ItemMissingText;
            }

            if (data.Armor != null) {
                var armorStatsText = data.Armor.Defense > 0
                    ? $"(+{data.Armor.Defense})"
                    : string.Empty;

                Armor = $"{data.Armor.Name} {armorStatsText}";
            }
            else {
                Armor = ItemMissingText;
            }

            if (data.Shield != null) {
                var shieldStatsText = data.Shield.Defense > 0
                ? $"(+{data.Shield.Defense})"
                : string.Empty;

                Shield = $"{data.Shield.Name} {shieldStatsText}";
            }
            else {
                Shield = ItemMissingText;
            }

            Boost = data.Boost != null
                ? $"{data.Weapon.Name}"
                : ItemMissingText;
        }
    }
}
