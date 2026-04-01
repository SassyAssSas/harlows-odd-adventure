using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Routines;
using Violoncello.Harlow.Global.UI;
using TMPro;

namespace Violoncello.Harlow.Gameplay.Encounters {
    public class EncounterTextboxOld : Textbox {
        [SerializeField, GetComponent]
        private RectTransform _rectTransform;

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
        private ListButtonSelector _partyMemberButtonSelector;
        public ListButtonSelector PartyMemberButtonSelector => _partyMemberButtonSelector;

        [SerializeField]
        private TextMeshProUGUI _bottomDescription;
        public TextMeshProUGUI BottomDescription => _bottomDescription;
        
        public void SetSizeToDefault() {
            SetSize(_defaultSize);
        }

        public void SetSize(Vector2 size) {
            _rectTransform.sizeDelta = size;
        }

        public void SetPositionToDefault() {
            SetPosition(_defaultPosition);
        }

        public void SetPosition(Vector2 position) {
            _rectTransform.anchoredPosition = position;
        }

        public IEnumerator<Routine> ChangeSizeRoutine(Vector2 targetSize, CancellationToken cancellationToken) {
            var startSize = _rectTransform.sizeDelta;

            var elapsedTime = 0f;

            while (elapsedTime != 1f && !cancellationToken.IsCancellationRequested) {
                elapsedTime = _changeSizeTimeSeconds > 0
                    ? Mathf.Clamp01(elapsedTime + Time.deltaTime / _changeSizeTimeSeconds)
                    : 1f;

                _rectTransform.sizeDelta = Vector2.Lerp(startSize, targetSize, elapsedTime);

                yield return Routine.NextFrame();
            }
        }

        public IEnumerator<Routine> TransformToDefaultRoutine(CancellationToken cancellationToken) {
            return TransformRoutine(_defaultPosition, _defaultSize, cancellationToken);
        }

        public IEnumerator<Routine> TransformRoutine(Vector2 anchoredPosition, Vector2 size, CancellationToken cancellationToken) {
            var startPosition = _rectTransform.anchoredPosition;
            var startSize = _rectTransform.sizeDelta;

            var elapsedTime = 0f;

            while (elapsedTime != 1f && !cancellationToken.IsCancellationRequested) {
                elapsedTime = _changeSizeTimeSeconds > 0
                    ? Mathf.Clamp01(elapsedTime + Time.deltaTime / _changeSizeTimeSeconds)
                    : 1f;

                _rectTransform.anchoredPosition = Vector2.Lerp(startPosition, anchoredPosition, elapsedTime);
                _rectTransform.sizeDelta = Vector2.Lerp(startSize, size, elapsedTime);

                yield return Routine.NextFrame();
            }
        }
    }
}
