using UnityEngine;

namespace Violoncello.Harlow.Gameplay {
    [ExecuteInEditMode, RequireComponent(typeof(Camera))]
    public class CameraRectFixer : MonoBehaviour {
#if UNITY_EDITOR
        private void Awake() {
            var camera = GetComponent<Camera>();

            camera.rect = new Rect(0, 0, 1, 1);
        }
#endif
    }
}
