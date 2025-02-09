using UnityEngine;
using Violoncello.Bluename.Encounters;
using Violoncello.Routines;

namespace Violoncello.Bluename.Tools {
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
