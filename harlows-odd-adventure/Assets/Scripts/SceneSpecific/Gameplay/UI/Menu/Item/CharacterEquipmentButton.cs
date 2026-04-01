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
            const string ItemMissingText = "(none)";

            Avatar = data.Config.MenuAvatar;
            Name = data.Config.Name;

            if (data.WeaponSlot.TryGetEquipment(out Equipment weapon)) {
                var text = weapon.Attack > 0
                    ? $"(+{weapon.Attack})"
                    : string.Empty;

                Weapon = $"{weapon.Name} {text}";
            }
            else {
                Weapon = ItemMissingText;
            }

            if (data.ArmorSlot.TryGetEquipment(out Equipment armor)) {
                var text = armor.Defense > 0
                    ? $"(+{armor.Defense})"
                    : string.Empty;

                Armor = $"{armor.Name} {text}";
            }
            else {
                Armor = ItemMissingText;
            }

            if (data.ShieldSlot.TryGetEquipment(out Equipment shield)) {
                var text = shield.Defense > 0
                    ? $"(+{shield.Defense})"
                    : string.Empty;

                Shield = $"{shield.Name} {text}";
            }
            else {
                Shield = ItemMissingText;
            }

            Boost = data.BoostSlot.TryGetEquipment(out BoostItem boost)
                ? Boost = boost.Name
                : ItemMissingText;
        }
    }
}
