using UnityEngine;
using Violoncello.Harlow.Global.UI;

namespace Violoncello.Harlow.Gameplay.Encounters {
    public class EncounterEnemyButton : TextButton {
        [SerializeField]
        private BarDisplay _healthBar;
        public BarDisplay HealthBar => _healthBar;

        public void Initialize(string text, float healthBarFilling) {
            Text = text;
            HealthBar.FillingPercentage = healthBarFilling;
        }
    }
}
