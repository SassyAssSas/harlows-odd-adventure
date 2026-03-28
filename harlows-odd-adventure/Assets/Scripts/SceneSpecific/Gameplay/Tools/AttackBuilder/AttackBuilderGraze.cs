using UnityEngine;
using Violoncello.Harlow.Gameplay.Encounters;
using Violoncello.Harlow.Global.UI;

namespace Violoncello.Harlow.Gameplay {
    [RequireComponent(typeof(SpriteRenderer))]
    public class AttackBuilderGraze : Graze {
        [SerializeField]
        private PercentageValueDisplay _tensionPointsDisplay;

        [SerializeField, Min(1)]
        private int _grazeAreaScale = 1;

        private float _tensionPoints;
        private float TensionPoints {
            get => _tensionPoints;
            set => _tensionPoints = Mathf.Clamp(value, 0, 100);
        }

        public void ResetTensionPoints() {
            _tensionPoints = 0f;
        }

        protected override int GetGrazeAreaScale() {
            return _grazeAreaScale;
        }

        protected override void OnMainGraze(float tensionPoints) {
            TensionPoints += tensionPoints;
            _tensionPointsDisplay.Value = Mathf.FloorToInt(TensionPoints);
        }

        protected override void OnSecondaryGraze() {
            TensionPoints += SecondaryTensionPointsAmount;
            _tensionPointsDisplay.Value = Mathf.FloorToInt(TensionPoints);
        }
    }
}
