using UnityEngine;
using Violoncello.Harlow.Encounters;
using Violoncello.Routines;

namespace Violoncello.Harlow.Tools {
    public class AttackBuilderRoot : MonoBehaviour {
        [SerializeField]
        private DodgeBox _dodgebox;

        [SerializeField]
        private AttackStrategy _attackStrategy;

        private void Start() {
            if (_attackStrategy != null) {
                
            }
        }


    }
}
