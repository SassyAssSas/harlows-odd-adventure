using UnityEngine;

namespace Violoncello.Harlow.Gameplay.Encounters {
    [RequireComponent(typeof(BoxCollider2D))]
    public class ConeBullet : Bullet {
        [SerializeField]
        private BoxCollider2D _collider;
        protected BoxCollider2D Collider => _collider;

        [Header("Default Hitbox")]
        [SerializeField]
        private Vector2 _defaultHitboxOffset;

        [SerializeField]
        private Vector2 _defaultHitboxSize;

        [Header("Full Width Hitbox")]
        [SerializeField]
        private Vector2 _fullWidthOffset;

        [SerializeField]
        private Vector2 _fullWidthSize;


        public void SetDefaultHitboxSize() {
            _collider.size = _defaultHitboxSize;
            _collider.offset = _defaultHitboxOffset;
        }

        public void SetFullWidthHitboxSize() {
            _collider.size = _fullWidthSize;
            _collider.offset = _fullWidthOffset;
        }
    }
}
