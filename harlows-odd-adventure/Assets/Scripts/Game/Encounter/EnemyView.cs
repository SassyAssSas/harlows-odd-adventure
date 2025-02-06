using System.Collections.Generic;
using UnityEngine;
using Violoncello.Extensions;
using Violoncello.Routines;

namespace Violoncello.Bluename {
    [RequireComponent(typeof(Animator), typeof(SpriteRenderer))]
    public class EnemyView : MonoBehaviour {
        private Animator _animatorBuffer;
        private Animator Animator => this.GetComponentBuffer(ref _animatorBuffer);

        private SpriteRenderer _spriteRendererBuffer;
        private SpriteRenderer SpriteRenderer => this.GetComponentBuffer(ref _spriteRendererBuffer);
        public Sprite Sprite {
            get => SpriteRenderer.sprite;
            set => SpriteRenderer.sprite = value;
        }

        public void PlaySlashAnimation() {
            Animator.Play("slash");
        }

        public IEnumerator<Routine> PlaySlashAnimationRoutine() {
            Animator.Play("slash");

            yield return Routine.NextFrame();
            yield return Routine.WaitForSeconds(Animator.GetCurrentAnimatorClipInfo(0).Length);
        }
    }
}
