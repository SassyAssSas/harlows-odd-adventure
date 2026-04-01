using TMPro;
using UnityEngine;
using Violoncello.Harlow.Global.UI;

namespace Violoncello.Harlow.Gameplay {
    public class StatSkillButton : MenuButton {
        public override bool Selected { get; set; }

        [SerializeField]
        private PercentageValueDisplay _tpDisplay;
        public int TP {
            get => _tpDisplay.Value;
            set => _tpDisplay.Value = value;
        }

        [SerializeField]
        private PercentageValueDisplay _manaDisplay;
        private int Mana {
            get => _manaDisplay.Value;
            set => _manaDisplay.Value = value;
        }

        [SerializeField]
        private TextMeshProUGUI _nameDisplay;
        public string Name {
            get => _nameDisplay.text;
            set => _nameDisplay.text = value;
        }

        public void Initialize(Skill skill) {
            TP = skill.TensionPointsCost;
            Mana = skill.ManaCost;
            Name = skill.SpacelessName;
        }
    }
}
