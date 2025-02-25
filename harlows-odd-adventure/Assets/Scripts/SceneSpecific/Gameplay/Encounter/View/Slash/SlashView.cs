using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Violoncello.Extensions;
using Violoncello.Routines;
using Zenject;

namespace Violoncello.Harlow.Gameplay.Encounters {
    [RequireComponent(typeof(Animator), typeof(Image), typeof(RectTransform))]
    public class SlashView : MonoBehaviour {
        private Animator _animatorBuffer;
        private Animator Animator => this.GetComponentBuffer(ref _animatorBuffer);

        private Image _imageBuffer;
        private Image Image => this.GetComponentBuffer(ref _imageBuffer);

        private RectTransform _rectTransformBuffer;
        public RectTransform RectTransform => this.GetComponentBuffer(ref _rectTransformBuffer);

        public Color Color {
            get => Image.color;
            set => Image.color = value;
        }

        public void PlaySlashAnimation() {
            Animator.Play("slash");
        }

        public IEnumerator<Routine> PlaySlashAnimationRoutine() {
            Animator.Play("slash");

            yield return Routine.NextFrame();
            yield return Routine.WaitForSeconds(Animator.GetCurrentAnimatorClipInfo(0).Length - 0.5f);
        }

        public class Pool : MonoMemoryPool<Vector2, Color, SlashView> {
            protected override void Reinitialize(Vector2 position, Color color, SlashView view) {
                view.RectTransform.anchoredPosition = position;
                view.Color = color;
            }
        }
    }
}
