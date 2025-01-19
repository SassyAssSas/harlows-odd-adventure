using UnityEngine;

namespace Violoncello.Bluename {
    public class InteractableObject : PixelPerfectMonobehaviour {
        [field: SerializeField]
        public Dialogue Dialogue { get; private set; }
    }
}
