using UnityEngine;
using Violoncello.Extensions;

namespace Violoncello.Harlow.Global.UI {
    [RequireComponent(typeof(RectTransform))]
    public class VerticalPageDisplay : PageDisplay {
        [SerializeField, GetComponent]
        private RectTransform _rectTransform;

        [SerializeField]
        private RectTransform _selectionMarker;

        public override void SetDotsAmount(int amount) {
            _rectTransform.sizeDelta = _rectTransform.sizeDelta.But(y: 14 + amount * 6);
        }

        public override void SelectDot(int id) {
            _selectionMarker.anchoredPosition = _selectionMarker.anchoredPosition.But(y: id * -6 - 7);
        }
    }
}
