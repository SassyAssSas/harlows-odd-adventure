using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Routines;

namespace Violoncello.Harlow.Gameplay.Encounters {
    [CreateAssetMenu(fileName = "gaster-falling-intersecting-walls", menuName = "Project/Encounters/Attack/Gaster/Falling Intersecting Walls")]
    public class FallingIntersectingWallsAttackStrategy : TimedAttackStrategy {
        [SerializeField]
        private Bullet _bulletPrefab;

        private List<Bullet> bullets;

        protected override IEnumerator<Routine> OnPerformTimedAttackRoutine(CancellationToken cancellationToken) {
            bullets = new();

            

            foreach (var bullet in bullets) {
                Destroy(bullet.gameObject);
            }

            bullets.Clear();

            yield break;
        }

        protected IEnumerator<Routine> SpawnWallsRoutine(CancellationToken cancellationToken) {
            yield break;
        }

        protected IEnumerator<Routine> HandleWallsRoutine(CancellationToken cancellationToken) {
            yield break;
        }
    }
}
