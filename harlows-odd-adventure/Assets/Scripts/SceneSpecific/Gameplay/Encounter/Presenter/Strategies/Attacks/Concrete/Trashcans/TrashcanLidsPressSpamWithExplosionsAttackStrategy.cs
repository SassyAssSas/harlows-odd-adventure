using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Routines;

namespace Violoncello.Harlow.Gameplay.Encounters {
    [CreateAssetMenu(fileName = "trashcan-lids-presses-spam-with-explosions", menuName = "Project/Encounters/Attack/Trashcans/Lids Presses Spam With Explosions")]
    public class TrashcanLidsPressSpamWithExplosionsAttackStrategy : AttackStrategy {
        [SerializeField]
        private Bullet _bulletPrefab;

        protected override IEnumerator<Routine> OnPerformAttackRoutine(CancellationToken cancellationToken) {
            var bullet = Instantiate(_bulletPrefab, DodgeBox.RoundPosition + Vector2.right, new());
            bullet.SetLocalScale(2);

            Routine.Run(MoveBulletRoutine(bullet, cancellationToken));

            yield break;
        }

        private IEnumerator<Routine> MoveBulletRoutine(Bullet bullet, CancellationToken cancellationToken) {
            var topPosition = bullet.RawPosition + Vector2.up;
            var bottomPosition = bullet.RawPosition + Vector2.down;

            while (!cancellationToken.IsCancellationRequested) {
                yield return Routine.DoOverTime(1f, cancellationToken, (t) => {
                    bullet.RawPosition = Vector2.Lerp(topPosition, bottomPosition, t);
                });

                yield return Routine.DoOverTime(1f, cancellationToken, (t) => {
                    bullet.RawPosition = Vector2.Lerp(bottomPosition, topPosition, t);
                });
            }
        }
    }
}
