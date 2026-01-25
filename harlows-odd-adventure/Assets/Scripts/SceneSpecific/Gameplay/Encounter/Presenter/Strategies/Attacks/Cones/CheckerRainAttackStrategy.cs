using ModestTree;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Extensions;
using Violoncello.Routines;

namespace Violoncello.Harlow.Gameplay.Encounters {
    [CreateAssetMenu(fileName = "checker", menuName = "Project/Attacks/Cone/Checker")]
    public class CheckerRainAttackStrategy : TimedAttackStrategy {
        [SerializeField]
        private Bullet _bulletPrefab;

        [Header("Waves")]
        [SerializeField, Min(0)]
        private int _bulletsPerLine;

        [SerializeField]
        private float _waveSpawnY;

        [SerializeField]
        private float _waveDisappearY;

        [SerializeField, Min(0)]
        private float _waveLineWidth;

        [SerializeField, Min(0)]
        private float _waveLineSpawnDelaySeconds;

        [SerializeField, Min(0)]
        private float _waveLineMovementSpeed;

        [SerializeField, Min(0)]
        private float _waveLineFadeInTimeSeconds;

        [Header("Aims")]
        [SerializeField, Min(0)]
        private float _aimBulletSpawnAreaDistace;

        [SerializeField]
        private Vector2 _aimBulletSpawnAreaSize;

        [SerializeField, Min(0)]
        private float _aimBulletMaxX;

        [SerializeField, Min(0)]
        private float _aimBulletSpawnDelaySeconds;

        [SerializeField, Min(0)]
        private float _aimBulletMovementSpeed;

        private List<Bullet> bullets;
        private List<Bullet> aimedBullets;

        protected override IEnumerator<Routine> OnPerformTimedAttackRoutine(CancellationToken cancellationToken) {
            bullets = new();
            aimedBullets = new();

            yield return Routine.WaitForAll(
                SpawnWavesRoutine(cancellationToken),
                SpawnAimedBulletsRoutine(cancellationToken),
                HandleBulletsMovementRoutine(cancellationToken)
            );

            foreach (var bullet in bullets) {
                Destroy(bullet.gameObject);
            }

            foreach (var bullet in aimedBullets) {
                Destroy(bullet.gameObject);
            }

            bullets.Clear();
            aimedBullets.Clear();
        }

        private IEnumerator<Routine> SpawnWavesRoutine(CancellationToken cancellationToken) {
            yield return Routine.WaitForSeconds(0.25f, cancellationToken);

            var step = _waveLineWidth / (_bulletsPerLine - 1);
            var firstStartX = DodgeBox.RawPosition.x - _waveLineWidth / 2;
            var secondStartX = DodgeBox.RawPosition.x - _waveLineWidth / 2 + step / 2;

            while (!cancellationToken.IsCancellationRequested) {
                for (int i = 0; i < _bulletsPerLine; i++) {
                    var bullet = Instantiate(_bulletPrefab, DodgeBox.RawPosition + new Vector2(firstStartX + step * i, _waveSpawnY), Quaternion.Euler(0f, 0f, 180f));
                    Routine.Run(bullet.FadeInRoutine(_waveLineFadeInTimeSeconds, cancellationToken));

                    bullets.Add(bullet);
                }

                yield return Routine.WaitForSeconds(_waveLineSpawnDelaySeconds, cancellationToken);

                if (cancellationToken.IsCancellationRequested) {
                    break;
                }

                for (int i = 0; i < _bulletsPerLine - 1; i++) {
                    var bullet = Instantiate(_bulletPrefab, DodgeBox.RawPosition + new Vector2(secondStartX + step * i, _waveSpawnY), Quaternion.Euler(0f, 0f, 180f));
                    Routine.Run(bullet.FadeInRoutine(_waveLineFadeInTimeSeconds, cancellationToken));

                    bullets.Add(bullet);
                }

                yield return Routine.WaitForSeconds(_waveLineSpawnDelaySeconds, cancellationToken);
            }
        }

        private IEnumerator<Routine> SpawnAimedBulletsRoutine(CancellationToken cancellationToken) {
            while (!cancellationToken.IsCancellationRequested) {
                for (int i = 0; i < 2; i++) {
                    var side = i % 2 == 0 ? -1 : 1f;
                    var bounds = new Bounds(new Vector2(DodgeBox.RawPosition.x + _aimBulletSpawnAreaDistace * side, Soul.RawPosition.y), _aimBulletSpawnAreaSize);

                    var bullet = Instantiate(_bulletPrefab, bounds.RandomPosition(), new());
                    bullet.transform.up = Soul.RawPosition3D - bullet.RawPosition3D;
                    bullet.transform.localScale = new Vector3(2f, 2f, 1f);

                    Routine.Run(bullet.FadeInRoutine(0.5f, cancellationToken));

                    aimedBullets.Add(bullet);

                    yield return Routine.WaitForSeconds(_aimBulletSpawnDelaySeconds, cancellationToken);
                }

                yield return Routine.NextFrame();
            }
        }

        private IEnumerator<Routine> HandleBulletsMovementRoutine(CancellationToken cancellationToken) {
            var minY = DodgeBox.RawPosition.y + _waveDisappearY;

            while (!cancellationToken.IsCancellationRequested) {
                for (int i = bullets.Count - 1; i >= 0; i--) {
                    var bullet = bullets[i];

                    bullet.RawPosition += Time.deltaTime * new Vector2(0f, -_waveLineMovementSpeed);                    

                    if (bullet.RawPosition.y < minY && !bullet.IsFadingOut) {
                        Routine.Run(bullet.FadeOutRoutine(0.5f, cancellationToken));
                    }

                    if (bullet.Alpha == 0f) {
                        Destroy(bullet.gameObject);
                        bullets.RemoveAt(i);
                    }
                }

                foreach (var bullet in aimedBullets) {
                    bullet.RawPosition3D += Time.deltaTime * _aimBulletMovementSpeed * bullet.transform.up; 
                }

                yield return Routine.NextFrame();
            }
        }

        public override void DrawGizmos(DodgeBox dodgeBox, Soul soul) {
            Gizmos.color = Color.green;
            var from = new Vector3(dodgeBox.transform.position.x - _waveLineWidth / 2, dodgeBox.transform.position.y + _waveSpawnY);
            var to = new Vector3(dodgeBox.transform.position.x + _waveLineWidth / 2, dodgeBox.transform.position.y + _waveSpawnY);

            Gizmos.DrawLine(from, to);

            Gizmos.color = Color.red;
            from = new Vector3(dodgeBox.transform.position.x - _waveLineWidth / 2, dodgeBox.transform.position.y + _waveDisappearY);
            to = new Vector3(dodgeBox.transform.position.x + _waveLineWidth / 2, dodgeBox.transform.position.y + _waveDisappearY);

            Gizmos.DrawLine(from, to);

            Gizmos.color = Color.green;

            Gizmos.DrawWireCube(new Vector3(dodgeBox.transform.position.x + _aimBulletSpawnAreaDistace, soul.transform.position.y), _aimBulletSpawnAreaSize);
            Gizmos.DrawWireCube(new Vector3(dodgeBox.transform.position.x - _aimBulletSpawnAreaDistace, soul.transform.position.y), _aimBulletSpawnAreaSize);

            Gizmos.color = Color.red;

            from = dodgeBox.transform.position + new Vector3(_aimBulletMaxX, 2f);
            to = dodgeBox.transform.position + new Vector3(_aimBulletMaxX, -2f);
            Gizmos.DrawLine(from, to);


            from = dodgeBox.transform.position + new Vector3(-_aimBulletMaxX, 2f);
            to = dodgeBox.transform.position + new Vector3(-_aimBulletMaxX, -2f);
            Gizmos.DrawLine(from, to);
        }
    }
}
