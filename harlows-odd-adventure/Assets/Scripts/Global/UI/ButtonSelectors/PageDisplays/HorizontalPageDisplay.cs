using UnityEngine;
using Violoncello.Extensions;

namespace Violoncello.Harlow.Global.UI {
    [RequireComponent(typeof(RectTransform))]
    public class HorizontalPageDisplay : PageDisplay {
        [SerializeField]
        private RectTransform _selectionMarker;

        private RectTransform _rectTransformBuffer;
        private RectTransform RectTransform => this.GetComponentBuffer(ref _rectTransformBuffer);

        public override void SetDotsAmount(int amount) {
            RectTransform.sizeDelta = RectTransform.sizeDelta.But(x: 14 + amount * 6);
        }

        public override void SelectDot(int id) {
            _selectionMarker.anchoredPosition = _selectionMarker.anchoredPosition.But(x: 10 + id * 6);
        }
    }
}
