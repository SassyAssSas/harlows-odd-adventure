using UnityEngine;

namespace Violoncello.Bluename {
    [RequireComponent(typeof(RectTransform))]
    public abstract class MenuButton : MonoBehaviour {
        public RectTransform RectTransform { get; private set; }

        public abstract bool Selected { get; set; }

        protected virtual void Awake() {
            RectTransform = GetComponent<RectTransform>();
        }
    }
}
