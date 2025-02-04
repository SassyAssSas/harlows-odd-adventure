using UnityEngine;
using Violoncello.Extensions;

namespace Violoncello.Bluename {
    [RequireComponent(typeof(Camera))]
    public class CameraBehaviour : PixelPerfectMonobehaviour {
        private Camera _camera;

        protected override void Awake() {
            base.Awake();

            _camera = GetComponent<Camera>();
        }

        public void SetPosition(Vector2 position) {
            RawPosition = ((Vector3)position).But(z: -10);
        }

        public void SwitchRoom(Room room) {
            
        }
    }
}
