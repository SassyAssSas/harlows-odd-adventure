using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using UnityEngine.UI;
using Violoncello.Extensions;
using Violoncello.Routines;
using Zenject;

namespace Violoncello.Bluename.Encounters {
    [RequireComponent(typeof(Image), typeof(CanvasGroup))]
    public class ReticleView : MonoBehaviour {
        [SerializeField]
        private Sprite _normal;

        [SerializeField]
        private Sprite _inverted;

        [SerializeField]
        private float _disappearTimeSeconds = 0.5f;

        [SerializeField]
        private float _disappearSizeMultiplier = 1.5f;

        [SerializeField]
        private Vector2 _halfSizePosition;

        [SerializeField]
        private Vector2 _thirdSizePosition;

        private CanvasGroup _canvasGroupBuffer;
        private CanvasGroup CanvasGroup => this.GetComponentBuffer(ref _canvasGroupBuffer);

        private Image _imageBuffer;
        private Image Image => this.GetComponentBuffer(ref _imageBuffer);

        private RectTransform _rectTransformBuffer;
        public RectTransform RectTransform => this.GetComponentBuffer(ref _rectTransformBuffer);

        public Color Color {
            get => Image.color;
            set => Image.color = value;
        }

        [SerializeField]
        private ReticleSize _size;
        public ReticleSize Size {
            get => _size;
            set {
                _size = value;

                var position = GetPositionForReticleSize(value);

                RectTransform.anchoredPosition = position;
                RectTransform.sizeDelta = ReticleSizeToVector2(value);
            }
        }

        public void ResetReticle() {
            CanvasGroup.alpha = 1f;
            RectTransform.sizeDelta = ReticleSizeToVector2(_size);
        }

        public IEnumerator<Routine> DisappearRoutine(CancellationToken cancellationToken) {
            var elapsedTime = 0f;

            var startSize = ReticleSizeToVector2(_size);
            var targetSize = startSize * _disappearSizeMultiplier;

            while (elapsedTime != 1f && !cancellationToken.IsCancellationRequested) {
                elapsedTime = _disappearTimeSeconds > 0
                    ? Mathf.Clamp01(elapsedTime + Time.deltaTime / _disappearTimeSeconds)
                    : 1f;
                CanvasGroup.alpha = 1f - elapsedTime;
                RectTransform.sizeDelta = Vector2.Lerp(startSize, targetSize, elapsedTime);

                yield return Routine.NextFrame();
            }

            gameObject.SetActive(false);
        }

        private Vector2 ReticleSizeToVector2(ReticleSize reticleSize) {
            return reticleSize switch {
                ReticleSize.Full => new Vector2(14f, 130f),
                ReticleSize.Half => new Vector2(14f, 63f),
                ReticleSize.Third => new Vector2(14f, 42f),
                _ => throw new System.NotImplementedException()
            };
        }

        private Vector2 GetPositionForReticleSize(ReticleSize reticleSize) {
            return reticleSize switch {
                ReticleSize.Full => new Vector2(),
                ReticleSize.Half => _halfSizePosition,
                ReticleSize.Third => _thirdSizePosition,
                _ => throw new System.NotImplementedException()
            };
        }

        public class Pool : MonoMemoryPool<ReticleView> { 
            
        }
    }
}
