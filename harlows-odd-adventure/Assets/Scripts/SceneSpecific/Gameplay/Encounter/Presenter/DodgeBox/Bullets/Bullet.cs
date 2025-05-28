using UnityEngine;
using Violoncello.Extensions;

namespace Violoncello.Harlow.Gameplay.Encounters {
    [RequireComponent(typeof(SpriteRenderer))]
    public class Bullet : PixelPerfectMonobehaviour {
        private SpriteRenderer _srBuffer;
        public SpriteRenderer SpriteRenderer => this.GetComponentBuffer(ref _srBuffer);
    }
}
