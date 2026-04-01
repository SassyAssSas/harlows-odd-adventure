using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using UnityEngine.UI;
using Violoncello.Routines;
using Zenject;

namespace Violoncello.Harlow.Gameplay.Encounters {
    [RequireComponent(typeof(RectTransform), typeof(Image), typeof(CanvasGroup))]
    public class EnemyView : MonoBehaviour {
        [SerializeField, GetComponent]
        private RectTransform _rectTransform;
        public RectTransform RectTransform => _rectTransform;

        [SerializeField, GetComponent]
        private CanvasGroup _canvasGroup;

        [SerializeField, GetComponent]
        private Animator _animator;

        [SerializeField, GetComponent]
        private Image _image;

        [SerializeField]
        private float _disappearTimeSeconds = 0.5f;
        
        public Sprite Sprite {
            get => _image.sprite;
            set => _image.sprite = value;
        }
        
        public Vector2Int EffectsIconsOffset { get; private set; }

        public Vector2 GetEffectsIconsPosition() {
            return new Vector2(
                Mathf.RoundToInt(RectTransform.anchoredPosition.x + (142 - RectTransform.sizeDelta.x) / 2 - 10),
                Mathf.RoundToInt(RectTransform.anchoredPosition.y + RectTransform.sizeDelta.y / 2 - 15)
            ) + EffectsIconsOffset;
        }

        public IEnumerator<Routine> DisappearRoutine(CancellationToken cancellationToken = default) {
            var elapsedTime = 0f;

            while (elapsedTime != 1f && !cancellationToken.IsCancellationRequested) {
                elapsedTime = _disappearTimeSeconds > 0
                    ? Mathf.Clamp01(elapsedTime + Time.deltaTime / _disappearTimeSeconds)
                    : 1f;

                _canvasGroup.alpha = 1f - elapsedTime;

                yield return Routine.NextFrame();
            }

            gameObject.SetActive(false);

            _canvasGroup.alpha = 1f;
        }

        public IEnumerator<Routine> ChargeRoutine(CancellationToken cancellationToken = default) {
            _animator.Play("charge-up");
            
            yield return Routine.NextFrame();
            yield return Routine.NextFrame();

            yield return Routine.WaitForSeconds(_animator.GetCurrentAnimatorStateInfo(0).length);
        }

        public class Pool : MonoMemoryPool<Vector2, Sprite, Vector2Int, EnemyView> {
            protected override void Reinitialize(Vector2 position, Sprite sprite, Vector2Int effectsIconsOffset, EnemyView view) {
                view.RectTransform.anchoredPosition = position;
                view.Sprite = sprite;
                view._image.SetNativeSize();
                view.EffectsIconsOffset = effectsIconsOffset;
            }
        }
    }
}
