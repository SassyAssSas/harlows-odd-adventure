using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Routines;

namespace Violoncello.Harlow.Gameplay.Encounters {
    public class CameraCircleExplosionAttack : TimedAttackStrategy {
        [SerializeField]
        private Bullet _bulletPrefab;

        protected override IEnumerator<Routine> OnPerformTimedAttackRoutine(CancellationToken cancellationToken) {
            throw new System.NotImplementedException();
        }
    }
}
