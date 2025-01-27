using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Violoncello.Bluename {
    public class ItemEquipCharacterDisplay : MonoBehaviour {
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

        public void Initialize(Character character) {
            
        }
    }
}
