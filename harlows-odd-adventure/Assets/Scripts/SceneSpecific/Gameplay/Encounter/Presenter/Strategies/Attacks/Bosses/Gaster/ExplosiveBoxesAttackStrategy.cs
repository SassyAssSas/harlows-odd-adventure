using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Harlow.Gameplay.Encounters;
using Violoncello.Routines;

namespace Violoncello.Harlow.Gameplay {
    public class ExplosiveBoxesAttackStrategy : TimedAttackStrategy {
        [SerializeField]
        private GameObject _boxPrefab;

        [SerializeField]
        private Bullet _bulletPrefab;

        protected override IEnumerator<Routine> OnPerformTimedAttackRoutine(CancellationToken cancellationToken) {
            throw new System.NotImplementedException();
        }
    }
}
