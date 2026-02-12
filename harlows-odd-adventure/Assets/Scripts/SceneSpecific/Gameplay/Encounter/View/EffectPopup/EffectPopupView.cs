using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using UnityEngine.UI;
using Violoncello.Routines;

namespace Violoncello.Harlow.Gameplay {
    [RequireComponent(typeof(RectTransform), typeof(Image), typeof(Animator))]
    public class EffectPopupView : MonoBehaviour {
        [SerializeField, GetComponent]
        private RectTransform _rectTransform;
        public RectTransform RectTransform => _rectTransform;

        [SerializeField, GetComponent]
        private Image _image;
        
        [SerializeField, GetComponent]
        private Animator _animator;

        public Sprite Sprite { 
            get => _image.sprite; 
            set {
                _image.sprite = value;
                _image.SetNativeSize();
            } 
        }

        public IEnumerator<Routine> AppearRoutine(CancellationToken cancellationToken) {
            _animator.Play("stretch-in");

            yield return Routine.NextFrame();
            yield return Routine.WaitForSeconds(_animator.GetCurrentAnimatorClipInfo(0).Length);
        }

        public IEnumerator<Routine> DisappearRoutine(CancellationToken cancellationToken) {
            _animator.Play("disappear");

            yield return Routine.NextFrame();
            yield return Routine.WaitForSeconds(_animator.GetCurrentAnimatorClipInfo(0).Length);
        }
    }
}
