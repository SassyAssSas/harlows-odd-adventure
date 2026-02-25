using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Routines;

namespace Violoncello.Harlow.Gameplay.Encounters {
    [CreateAssetMenu(fileName = "camera-box-lines-with-bombs", menuName = "Project/Encounters/Attack/Cameras/Box Lines with Bombs")]
    public class CameraBoxLinesWithBombsAttackStrategy : TimedAttackStrategy {
        [SerializeField]
        private Bullet _bulletPrefab;

        [Header("Spawn Areas")]
        [SerializeField, Min(0f)]
        private float _spawnVerticalDistance;

        protected override IEnumerator<Routine> OnPerformTimedAttackRoutine(CancellationToken cancellationToken) {
            yield return Routine.WaitForAll(
                SpawnBoxesRoutine(cancellationToken)
            );
        }

        private IEnumerator<Routine> SpawnBoxesRoutine(CancellationToken cancellationToken) {
            yield break;
        }

        public override void DrawGizmos(DodgeBox dodgeBox, Soul soul) {
            Gizmos.color = Color.green;
            Gizmos.DrawLine(dodgeBox.transform.position + new Vector3(-3f, _spawnVerticalDistance), dodgeBox.transform.position + new Vector3(3f, _spawnVerticalDistance));
        }
    }
}
