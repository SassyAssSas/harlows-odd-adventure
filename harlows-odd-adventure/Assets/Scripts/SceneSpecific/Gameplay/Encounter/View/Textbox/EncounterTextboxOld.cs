using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Routines;
using Violoncello.Extensions;
using Violoncello.Harlow.Global.UI;
using TMPro;

namespace Violoncello.Harlow.Gameplay.Encounters {
    public class EncounterTextboxOld : Textbox {
        [SerializeField]
        private Vector2Int _defaultSize = new(578, 140);
        public Vector2Int DefaultSize => _defaultSize;

        [SerializeField]
        private Vector2Int _defaultPosition;
        public Vector2Int DefaultPosition => _defaultPosition;

        [SerializeField]
        private float _changeSizeTimeSeconds;

        [SerializeField]
        private ListButtonSelector _enemyButtonSelector;
        public ListButtonSelector EnemyButtonSelector => _enemyButtonSelector;

        [SerializeField]
        private TextMeshProUGUI _bottomDescription;
        public TextMeshProUGUI BottomDescription => _bottomDescription;

        private RectTransform _rectTransformBuffer;
        private RectTransform RectTransform => this.GetComponentBuffer(ref _rectTransformBuffer);

        public void SetSizeToDefault() {
            SetSize(_defaultSize);
        }

        public void SetSize(Vector2 size) {
            RectTransform.sizeDelta = size;
        }

        public void SetPositionToDefault() {
            SetPosition(_defaultPosition);
        }

        public void SetPosition(Vector2 position) {
            RectTransform.anchoredPosition = position;
        }

        public IEnumerator<Routine> ChangeSizeRoutine(Vector2 targetSize, CancellationToken cancellationToken) {
            var startSize = RectTransform.sizeDelta;

            var elapsedTime = 0f;

            while (elapsedTime != 1f && !cancellationToken.IsCancellationRequested) {
                elapsedTime = _changeSizeTimeSeconds > 0
                    ? Mathf.Clamp01(elapsedTime + Time.deltaTime / _changeSizeTimeSeconds)
                    : 1f;

                RectTransform.sizeDelta = Vector2.Lerp(startSize, targetSize, elapsedTime);

                yield return Routine.NextFrame();
            }
        }

        public IEnumerator<Routine> TransformToDefaultRoutine(CancellationToken cancellationToken) {
            return TransformRoutine(_defaultPosition, _defaultSize, cancellationToken);
        }

        public IEnumerator<Routine> TransformRoutine(Vector2 anchoredPosition, Vector2 size, CancellationToken cancellationToken) {
            var startPosition = RectTransform.anchoredPosition;
            var startSize = RectTransform.sizeDelta;

            var elapsedTime = 0f;

            while (elapsedTime != 1f && !cancellationToken.IsCancellationRequested) {
                elapsedTime = _changeSizeTimeSeconds > 0
                    ? Mathf.Clamp01(elapsedTime + Time.deltaTime / _changeSizeTimeSeconds)
                    : 1f;

                RectTransform.anchoredPosition = Vector2.Lerp(startPosition, anchoredPosition, elapsedTime);
                RectTransform.sizeDelta = Vector2.Lerp(startSize, size, elapsedTime);

                yield return Routine.NextFrame();
            }
        }
    }
}
