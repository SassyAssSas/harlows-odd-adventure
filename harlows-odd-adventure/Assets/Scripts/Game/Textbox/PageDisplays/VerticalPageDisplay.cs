using UnityEngine;
using Violoncello.Extensions;

namespace Violoncello.Bluename {
    [RequireComponent(typeof(RectTransform))]
    public class VerticalPageDisplay : PageDisplay {
        [SerializeField]
        private RectTransform _selectionMarker;

        private RectTransform _rectTransform;

        private void Awake() {
            _rectTransform = GetComponent<RectTransform>();
        }

        public override void SetDotsAmount(int amount) {
            _rectTransform.sizeDelta = _rectTransform.sizeDelta.But(y: 20 + amount * 6);
        }

        public override void SelectDot(int id) {
            _selectionMarker.anchoredPosition = _selectionMarker.anchoredPosition.But(y: id * -6 - 7);
        }
    }
}
