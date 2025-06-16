using System;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Extensions;
using Violoncello.Routines;
using Zenject;

namespace Violoncello.Harlow.Gameplay.Encounters {
    [RequireComponent(typeof(SpriteRenderer))]
    public class DodgeBox : PixelPerfectMonobehaviour {
        [SerializeField]
        private Soul _soul;

        private AudioPlayer _audioPlayer;

        [SerializeField]
        private SoundConfig _hurtSfx;

        private SpriteRenderer _spriteRendererBuffer;
        private SpriteRenderer SpriteRenderer => this.GetComponentBuffer(ref _spriteRendererBuffer);
        public Vector2 Size {
            get => SpriteRenderer.size;
        }

        [Inject]
        private void Construct(AudioPlayer audioPlayer) {
            _audioPlayer = audioPlayer;
        }

        public IEnumerator<Routine> PerformProjectileAttack(AttackStrategy attack, Action<Bullet, Vector2> onHit = null, CancellationToken cancellationToken = default) {
            gameObject.SetActive(true);
            _soul.gameObject.SetActive(true);

            _soul.SetRawPosition3D(RawPosition);

            attack.Initialize(_audioPlayer, this, _soul);

            var awaiter = Routine.Run(attack.PerformAttackRoutine(cancellationToken));

            while (!awaiter.IsComplete && !cancellationToken.IsCancellationRequested) {
                _soul.Move();

                if (!_soul.IsInvincible && _soul.TryGetTouchingBullet(out Bullet bullet)) {
                    Routine.Run(_soul.InvincibilityRoutine(cancellationToken));
                    _audioPlayer.PlayOneShot(_hurtSfx.Name);

                    onHit?.Invoke(bullet, _soul.RoundPosition);
                }

                yield return Routine.NextFrame();
            }

            _soul.gameObject.SetActive(false);
            gameObject.SetActive(false);
        }
    }
}
