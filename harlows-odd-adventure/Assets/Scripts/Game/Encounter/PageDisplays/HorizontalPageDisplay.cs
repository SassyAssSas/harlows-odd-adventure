using UnityEngine;
using Violoncello.Extensions;

namespace Violoncello.Bluename {
    [RequireComponent(typeof(RectTransform))]
    public class HorizontalPageDisplay : PageDisplay {
        [SerializeField]
        private RectTransform _selectionMarker;

        private RectTransform _rectTransform;

        private void Awake() {
            _rectTransform = GetComponent<RectTransform>();
        }

        public override void SetDotsAmount(int amount) {
            _rectTransform.sizeDelta = _rectTransform.sizeDelta.But(x: 20 + amount * 6);
        }

        public override void SelectDot(int id) {
            _selectionMarker.anchoredPosition = _selectionMarker.anchoredPosition.But(x: 10 + id * 6);
        }
    }
}
