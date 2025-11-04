using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using UnityEngine.UI;
using Violoncello.Extensions;
using Violoncello.Routines;
using Zenject;

namespace Violoncello.Harlow.Gameplay.Encounters {
    [RequireComponent(typeof(RectTransform), typeof(Image), typeof(CanvasGroup))]
    public class EnemyView : MonoBehaviour {
        [SerializeField]
        private float _disappearTimeSeconds = 0.5f;

        private RectTransform _rectTransformBuffer;
        public RectTransform RectTransform => this.GetComponentBuffer(ref _rectTransformBuffer);

        private CanvasGroup _canvasGroupBuffer;
        private CanvasGroup CanvasGroup => this.GetComponentBuffer(ref _canvasGroupBuffer);

        private Animator _animatorBuffer;
        private Animator Animator => this.GetComponentBuffer(ref _animatorBuffer);

        private Image _spriteRendererBuffer;
        private Image Image => this.GetComponentBuffer(ref _spriteRendererBuffer);
        public Sprite Sprite {
            get => Image.sprite;
            set => Image.sprite = value;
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

                CanvasGroup.alpha = 1f - elapsedTime;

                yield return Routine.NextFrame();
            }

            gameObject.SetActive(false);

            CanvasGroup.alpha = 1f;
        }

        public IEnumerator<Routine> ChargeRoutine(CancellationToken cancellationToken = default) {
            Animator.Play("charge-up");
            
            yield return Routine.NextFrame();
            yield return Routine.NextFrame();

            yield return Routine.WaitForSeconds(Animator.GetCurrentAnimatorStateInfo(0).length);
        }

        public class Pool : MonoMemoryPool<Vector2, Sprite, Vector2Int, EnemyView> {
            protected override void Reinitialize(Vector2 position, Sprite sprite, Vector2Int effectsIconsOffset, EnemyView view) {
                view.RectTransform.anchoredPosition = position;
                view.Sprite = sprite;
                view.Image.SetNativeSize();
                view.EffectsIconsOffset = effectsIconsOffset;
            }
        }
    }
}
