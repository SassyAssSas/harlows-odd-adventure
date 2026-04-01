using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Routines;

namespace Violoncello.Harlow.Gameplay.Encounters {
    [CreateAssetMenu(fileName = "camera-switch-with-bombs", menuName = "Project/Encounters/Attack/Cameras/Box Lines with Bombs")]
    public class CameraLongLightningsAttackStrategy : AttackStrategy {
        protected override IEnumerator<Routine> OnPerformAttackRoutine(CancellationToken cancellationToken) {
            throw new System.NotImplementedException();
        }
    }
}
