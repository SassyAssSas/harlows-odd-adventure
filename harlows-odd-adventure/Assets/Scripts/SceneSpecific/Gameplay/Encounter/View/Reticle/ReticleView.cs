using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using UnityEngine.UI;
using Violoncello.Extensions;
using Violoncello.Routines;
using Zenject;

namespace Violoncello.Harlow.Gameplay.Encounters {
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

        public IEnumerator<Routine> DisappearRoutine(CancellationToken cancellationToken) {
            var elapsedTime = 0f;

            var startSize = RectTransform.sizeDelta;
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

        public class Pool : MonoMemoryPool<Vector2, Vector2, Color, ReticleView> {
            protected override void Reinitialize(Vector2 position, Vector2 size, Color color, ReticleView view) {
                view.RectTransform.anchoredPosition = position;
                view.RectTransform.sizeDelta = size;
                view.Color = color;

                view.CanvasGroup.alpha = 1f;
            }
        }
    }
}
