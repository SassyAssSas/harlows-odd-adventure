using UnityEngine;

namespace Violoncello.Bluename {
    [RequireComponent(typeof(SpriteRenderer))]
    public class Enemy : MonoBehaviour {
        public int Health { get; set; }

        public Sprite Sprite { get => _sr.sprite; set => _sr.sprite = value; }

        private SpriteRenderer _sr;

        private void Awake() {
            _sr = GetComponent<SpriteRenderer>();
        }
    }
}
