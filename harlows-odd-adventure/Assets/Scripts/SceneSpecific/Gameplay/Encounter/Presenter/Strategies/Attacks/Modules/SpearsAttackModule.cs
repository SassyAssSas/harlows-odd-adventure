using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Routines;

namespace Violoncello.Harlow.Gameplay.Encounters {
    [CreateAssetMenu(fileName = "spears-attack-module", menuName = "Project/Encounters/Attack Module/Spears Module")]
    public class SpearsAttackModule : AttackModule {
        [SerializeField]
        private Bullet _prefab;

        [SerializeField]
        private int _bulletsPerSpear;

        [SerializeField]
        private float _bulletsSpacing;

        [SerializeField]
        private float _initialMovementSpeed;

        protected override IEnumerator<Routine> OnPerformRoutine(CancellationToken cancellationToken) {
            var spawnPosition = DodgeBox.RawPosition + new Vector2(5f, 0f);
            var direction = (Soul.RawPosition - spawnPosition).normalized;

            var bullets = new List<Bullet>(_bulletsPerSpear);

            for (int i = 0; i < _bulletsPerSpear; i++) {
                var bias = _bulletsSpacing * i * -direction;

                var bullet = Instantiate(_prefab, spawnPosition + bias, new());
                bullet.transform.localScale = new Vector3(2f, 2f, 1f);
                bullet.transform.up = direction;

                bullets.Add(bullet);
            }

            Routine.Run(HandleSpearMovementRoutine(bullets, spawnPosition, direction, cancellationToken));

            yield return Routine.WaitUntil(() => cancellationToken.IsCancellationRequested);

            foreach (var bullet in bullets) {
                Destroy(bullet.gameObject);
            }

            bullets.Clear();
        }

        private IEnumerator<Routine> HandleSpearMovementRoutine(List<Bullet> bullets, Vector2 spawnPosition, Vector2 direction, CancellationToken cancellationToken) {
            while (!cancellationToken.IsCancellationRequested) {
                foreach (var bullet in bullets) {
                    bullet.RawPosition += _initialMovementSpeed * Time.deltaTime * direction;
                }

                yield return Routine.NextFrame();
            }
        }

        private class Spear {
            public Bullet[] Bullets { get; }

            public Spear(Bullet[] bullets) {
                Bullets = bullets;
            }
        }
    }
}
