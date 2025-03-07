using UnityEngine;
using Violoncello.Extensions;

namespace Violoncello.Harlow.Global.UI {
    [RequireComponent(typeof(RectTransform))]
    public abstract class MenuButton : MonoBehaviour {
        private RectTransform _rectTransformBuffer;
        public RectTransform RectTransform => this.GetComponentBuffer(ref _rectTransformBuffer);

        public abstract bool Selected { get; set; }
    }
}
