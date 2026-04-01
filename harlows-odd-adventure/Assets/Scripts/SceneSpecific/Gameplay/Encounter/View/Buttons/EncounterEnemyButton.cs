using TMPro;
using UnityEngine;
using Violoncello.Harlow.Global.UI;

namespace Violoncello.Harlow.Gameplay.Encounters {
    public class EncounterEnemyButton : TextButton {
        [SerializeField]
        private BarDisplay _healthBar;
        public BarDisplay HealthBar => _healthBar;

        [SerializeField]
        private TextMeshProUGUI _level;
        public TextMeshProUGUI LevelDisplay => _level;

        public void Initialize(string text, float healthBarFilling, int level, bool greaterThanCharacterLevel) {
            Text = text;
            HealthBar.FillingPercentage = healthBarFilling;
            LevelDisplay.text = $"LV {level}";
            LevelDisplay.color = greaterThanCharacterLevel
                ? Color.red
                : Color.white;
        }
    }
}
