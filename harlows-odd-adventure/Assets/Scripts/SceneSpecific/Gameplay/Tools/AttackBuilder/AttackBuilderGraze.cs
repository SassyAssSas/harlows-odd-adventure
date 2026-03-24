using UnityEngine;
using Violoncello.Harlow.Gameplay.Encounters;

namespace Violoncello.Harlow.Gameplay {
    [RequireComponent(typeof(SpriteRenderer))]
    public class AttackBuilderGraze : Graze {
        [SerializeField, Min(1)]
        private int _grazeAreaScale = 1;

        protected override int GetGrazeAreaScale() {
            return _grazeAreaScale;
        }

        protected override void OnMainGraze() {
            
        }

        protected override void OnSecondaryGraze() {
            
        }
    }
}
