using System;
using UnityEngine;
using UnityEngine.UI;
using Violoncello.Extensions;

namespace Violoncello.Harlow.Gameplay {
    [RequireComponent(typeof(Image))]
    public class EncounterHarlowView : MonoBehaviour {
        [SerializeField]
        private Sprite _leftSprite;

        [SerializeField]
        private Sprite _rightSprite;

        [SerializeField]
        private Sprite _upSprite;

        [SerializeField]
        private Sprite _downSprite;

        private Image _imageBuffer;
        private Image Image => this.GetComponentBuffer(ref _imageBuffer);

        public void SetFacingDirection(Vector2 facingDirection) {
            var sprite = GetSpriteFromFacingDirection(facingDirection);

            Image.sprite = sprite;
        }

        private Sprite GetSpriteFromFacingDirection(Vector2 facingDirection) {
            return (facingDirection.x, facingDirection.y) switch {
                (0, 1) => _upSprite,
                (0, -1) => _downSprite,
                (-1, 0) => _leftSprite,
                (1, 0) => _rightSprite,
                _ => throw new NotImplementedException($"Unhandled facing direction {facingDirection}")
            };
        }
    }
}
