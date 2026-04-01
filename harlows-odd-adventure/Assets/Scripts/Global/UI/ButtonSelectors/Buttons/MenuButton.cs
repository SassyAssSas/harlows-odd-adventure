using UnityEngine;

namespace Violoncello.Harlow.Global.UI {
    [RequireComponent(typeof(RectTransform))]
    public abstract class MenuButton : MonoBehaviour {
        [field: SerializeField, GetComponent]
        public RectTransform RectTransform { get; private set; }

        public abstract bool Selected { get; set; }
    }
}
