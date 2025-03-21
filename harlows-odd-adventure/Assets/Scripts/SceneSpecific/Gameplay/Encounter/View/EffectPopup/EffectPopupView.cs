using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using UnityEngine.UI;
using Violoncello.Extensions;
using Violoncello.Routines;

namespace Violoncello.Harlow.Gameplay {
    [RequireComponent(typeof(RectTransform), typeof(Image), typeof(Animator))]
    public class EffectPopupView : MonoBehaviour {
        private RectTransform _rectTransformBuffer;
        public RectTransform RectTransform => this.GetComponentBuffer(ref _rectTransformBuffer);

        private Image _image;
        private Image Image => this.GetComponentBuffer(ref _image);
        public Sprite Sprite { 
            get => Image.sprite; 
            set {
                Image.sprite = value;
                Image.SetNativeSize();
            } 
        }

        private Animator _animator;
        private Animator Animator => this.GetComponentBuffer(ref _animator);

        public IEnumerator<Routine> AppearRoutine(CancellationToken cancellationToken) {
            Animator.Play("stretch-in");

            yield return Routine.NextFrame();
            yield return Routine.WaitForSeconds(Animator.GetCurrentAnimatorClipInfo(0).Length);
        }

        public IEnumerator<Routine> DisappearRoutine(CancellationToken cancellationToken) {
            Animator.Play("disappear");

            yield return Routine.NextFrame();
            yield return Routine.WaitForSeconds(Animator.GetCurrentAnimatorClipInfo(0).Length);
        }
    }
}
