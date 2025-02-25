using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Violoncello.Harlow.Gameplay {
    public class EquipPieceSelectionMenuInfoDisplay : MonoBehaviour {
        [SerializeField]
        private Image _avatarDisplay;
        public Sprite Avatar {
            get => _avatarDisplay.sprite;
            set => _avatarDisplay.sprite = value;
        }

        [SerializeField]
        private TextMeshProUGUI _nameDisplay;
        public string Name {
            get => _nameDisplay.text;
            set => _nameDisplay.text = value;
        }

        [SerializeField]
        private TextMeshProUGUI _attackValueDisplay;

        private int _characterAttackValue;
        public int CharacterAttackValue {
            get => _characterAttackValue;
            set {
                _characterAttackValue = value;

                UpdateAttackValueDisplay();
            }
        }

        private int _equipmentAttackValue;
        public int EquipmentAttackValue {
            get => _equipmentAttackValue;
            set {
                _equipmentAttackValue = value;

                UpdateAttackValueDisplay();
            }
        }

        [SerializeField]
        private TextMeshProUGUI _defenseValueDisplay;

        private int _characterDefenseValue;
        public int CharacterDefenseValue {
            get => _characterDefenseValue;
            set {
                _characterDefenseValue = value;

                UpdateDefenseValueDisplay();
            }
        }

        private int _equipmentDefenseValue;
        public int EquipmentDefenseValue {
            get => _equipmentDefenseValue;
            set {
                _equipmentDefenseValue = value;

                UpdateDefenseValueDisplay();
            }
        }

        public void Initialize(CharacterModel data) {
            Avatar = data.Config.MenuAvatar;
            Name = data.Config.Name;

            SetCharacterAndEquipmentAttackValues(data.Attack, data.GetTotalEquipmentAttack());
            SetCharacterAndEquipmentDefenseValues(data.Defense, data.GetTotalEquipmentDefense());
        }

        public void SetCharacterAndEquipmentAttackValues(int character, int equipment) {
            _characterAttackValue = character;
            _equipmentAttackValue = equipment;

            UpdateAttackValueDisplay();
        }

        public void SetCharacterAndEquipmentDefenseValues(int character, int equipment) {
            _characterDefenseValue = character;
            _equipmentDefenseValue = equipment;

            UpdateDefenseValueDisplay();
        }

        private void UpdateAttackValueDisplay() {
            var equipmentAttackValueText = EquipmentAttackValue > 0
                ? $"(+{EquipmentAttackValue})"
                : string.Empty;

            _attackValueDisplay.text = $"{CharacterAttackValue} {equipmentAttackValueText}";
        }

        private void UpdateDefenseValueDisplay() {
            var equipmentDefenseValueText = EquipmentDefenseValue > 0
                ? $"(+{EquipmentDefenseValue})"
                : string.Empty;

            _defenseValueDisplay.text = $"{CharacterDefenseValue} {equipmentDefenseValueText}";
        }
    }
}
