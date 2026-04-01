using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Violoncello.Routines;
using Zenject;

namespace Violoncello.Harlow.Gameplay.Encounters {
    [RequireComponent(typeof(Animator), typeof(Image), typeof(RectTransform))]
    public class SlashView : MonoBehaviour {
        [SerializeField, GetComponent]
        private Animator _animator;

        [SerializeField, GetComponent]
        private Image _image;

        [SerializeField, GetComponent]
        private RectTransform _rectTransform;
        public RectTransform RectTransform => _rectTransform;

        public Color Color {
            get => _image.color;
            set => _image.color = value;
        }

        public void PlaySlashAnimation() {
            _animator.Play("slash");
        }

        public IEnumerator<Routine> PlaySlashAnimationRoutine() {
            _animator.Play("slash");

            yield return Routine.NextFrame();
            yield return Routine.WaitForSeconds(_animator.GetCurrentAnimatorClipInfo(0).Length - 0.5f);
        }

        public class Pool : MonoMemoryPool<Vector2, Color, SlashView> {
            protected override void Reinitialize(Vector2 position, Color color, SlashView view) {
                view.RectTransform.anchoredPosition = position;
                view.Color = color;
            }
        }
    }
}
