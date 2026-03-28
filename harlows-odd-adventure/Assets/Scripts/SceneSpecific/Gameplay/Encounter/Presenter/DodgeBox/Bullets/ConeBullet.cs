using UnityEngine;

namespace Violoncello.Harlow.Gameplay.Encounters {
    [RequireComponent(typeof(BoxCollider2D))]
    public class ConeBullet : Bullet {
        [SerializeField, GetComponent]
        private BoxCollider2D _boxCollider;
        protected BoxCollider2D BoxCollider => _boxCollider;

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
            _boxCollider.size = _defaultHitboxSize;
            _boxCollider.offset = _defaultHitboxOffset;
        }

        public void SetFullWidthHitboxSize() {
            _boxCollider.size = _fullWidthSize;
            _boxCollider.offset = _fullWidthOffset;
        }
    }
}
