using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Routines;

namespace Violoncello.Harlow.Gameplay.Encounters {
    [CreateAssetMenu(fileName = "gamma-switching-sides-cones", menuName = "Project/Encounters/Attack/Traffic Cones/GAMMA/Switcing Sides Cones")]
    public class SwitchingSidesBulletsAttackStrategy : TimedAttackStrategy {
        [SerializeField]
        private Bullet _bulletPrefab;

        [Header("Spawn Areas")]
        [SerializeField, Min(0f)]
        private float _spawnLineDistance;

        [SerializeField, Min(0f)]
        private float _spawnLineLength;

        [Header("Debug")]
        [SerializeField]
        private bool _drawSpawnLinesGizmos = true;


        protected override IEnumerator<Routine> OnPerformTimedAttackRoutine(CancellationToken cancellationToken) {
            yield break;
        }

        public override void DrawGizmos(DodgeBox dodgeBox, Soul soul) {
            if (_drawSpawnLinesGizmos) {
                Gizmos.color = Color.green;
                var extents = _spawnLineLength / 2f;

                // Right
                Gizmos.DrawLine(dodgeBox.transform.position + new Vector3(_spawnLineDistance, extents), dodgeBox.transform.position + new Vector3(_spawnLineDistance, -extents));
                // Left
                Gizmos.DrawLine(dodgeBox.transform.position + new Vector3(-_spawnLineDistance, extents), dodgeBox.transform.position + new Vector3(-_spawnLineDistance, -extents));
                // Top
                Gizmos.DrawLine(dodgeBox.transform.position + new Vector3(extents, _spawnLineDistance), dodgeBox.transform.position + new Vector3(-extents, _spawnLineDistance));
                // Bottom
                Gizmos.DrawLine(dodgeBox.transform.position + new Vector3(extents, -_spawnLineDistance), dodgeBox.transform.position + new Vector3(-extents, -_spawnLineDistance));
            }
        }
    }

}
