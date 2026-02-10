using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Extensions;
using Violoncello.Routines;

namespace Violoncello.Harlow.Gameplay.Encounters {
    [CreateAssetMenu(fileName = "meteors", menuName = "Project/Encounters/Attack/DISCARDED/Meteors")]
    public class MeteorsAttackStrategy : TimedAttackStrategy {
        [SerializeField]
        private Bullet _meteorBulletPrefab;

        [SerializeField]
        private Bullet _debrisBulletPrefab;

        [Header("Delays")]
        [SerializeField, Min(0.001f)]
        private float _meteorSpawnDelaySeconds;

        [Header("Meteors Properties")]
        [SerializeField, Min(0f)]
        private float _meteorStartFallSpeed;

        [SerializeField, Min(0f)]
        private float _meteorMaxFallSpeed;

        [SerializeField, Min(0f)]
        private float _meteorFadeInTimeSeconds;

        private List<Meteor> meteors;
        private List<Vector2> explosionsPositions;

        protected override IEnumerator<Routine> OnPerformTimedAttackRoutine(CancellationToken cancellationToken) {
            meteors = new();

            yield return Routine.WaitForAll(
                Routine.Run(SpawnMeteorsRoutine(cancellationToken)),
                Routine.Run(HandleMeteorsMovementRoutine(cancellationToken))
            );

            meteors.Clear();
        }

        private IEnumerator<Routine> SpawnMeteorsRoutine(CancellationToken cancellationToken) {
            while (!cancellationToken.IsCancellationRequested) {
                var bullet = Instantiate(_meteorBulletPrefab, DodgeBox.RawPosition + new Vector2(0f, 5f), Quaternion.Euler(0f, 0f, 180f));
                bullet.transform.localScale = new Vector3(2f, 2f, 1f);
                Routine.Run(bullet.FadeInRoutine(_meteorFadeInTimeSeconds, cancellationToken));

                var velocity = new Vector2(Random.Range(-0.5f, 0.5f), -_meteorStartFallSpeed);

                meteors.Add(new(bullet, velocity));

                yield return Routine.WaitForSeconds(_meteorSpawnDelaySeconds);
            }
        }

        private IEnumerator<Routine> HandleMeteorsMovementRoutine(CancellationToken cancellationToken) {
            var minY = DodgeBox.RawPosition.y - DodgeBox.Size.y / 2;
            var gravity = new Vector2(0f, -9.8f);

            while (!cancellationToken.IsCancellationRequested) {
                for (int i = meteors.Count - 1; i >= 0; i--) {
                    var meteor = meteors[i];

                    meteor.Velocity += Time.deltaTime * gravity;
                    if (meteor.Velocity.y < -_meteorMaxFallSpeed) {
                        meteor.Velocity = meteor.Velocity.But(y: -_meteorMaxFallSpeed);
                    }

                    meteor.Bullet.RawPosition += Time.deltaTime * meteor.Velocity;

                    if (meteor.Bullet.RawPosition.y <= minY) {
                        meteor.Bullet.RawPosition = meteor.Bullet.RawPosition.But(y: minY);
                        meteors.RemoveAt(i);
                        Destroy(meteor.Bullet.gameObject);

                        explosionsPositions.Add(meteor.Bullet.RawPosition);
                    }
                }
                
                yield return Routine.NextFrame();
            }
        }

        private class Meteor {
            public Bullet Bullet { get; }
            public Vector2 Velocity { get; set; }

            public Meteor(Bullet bullet, Vector2 velocity = default) {
                Bullet = bullet;
                Velocity = velocity;
            }
        }
    }
}
