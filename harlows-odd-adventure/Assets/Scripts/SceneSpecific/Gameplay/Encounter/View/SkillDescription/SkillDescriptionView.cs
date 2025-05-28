using TMPro;
using UnityEngine;
using Violoncello.Extensions;

namespace Violoncello.Harlow.Gameplay {
    public class SkillDescriptionView : MonoBehaviour {
        [SerializeField]
        private TextMeshProUGUI _tensionPointsDisplay;

        [SerializeField]
        private TextMeshProUGUI _manaDisplay;

        [SerializeField]
        private TextMeshProUGUI _description;

        public void SetAllValues(int tensionPoints, int mana, string description) {
            _tensionPointsDisplay.text = $"{tensionPoints}% TP";
            // _tensionPointsDisplay.rectTransform.sizeDelta = _tensionPointsDisplay.rectTransform.sizeDelta.But(x: _tensionPointsDisplay.preferredWidth);

            _manaDisplay.text = $"{mana}% MN";
            // _manaDisplay.rectTransform.sizeDelta = _manaDisplay.rectTransform.sizeDelta.But(x: _manaDisplay.preferredWidth);

            _description.text = description;
        }
    }
}
