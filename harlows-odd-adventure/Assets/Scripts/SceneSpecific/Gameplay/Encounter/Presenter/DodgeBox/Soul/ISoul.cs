using System.Collections.Generic;
using System.Threading;
using Violoncello.Harlow.Gameplay.Encounters;
using Violoncello.Routines;

namespace Violoncello.Harlow.Gameplay {
    public abstract class Soul : PixelPerfectMonobehaviour {
        public abstract bool IsInvincible { get; protected set; }
        public abstract bool TryGetTouchingBullet(out Bullet bullet);
        public abstract void Move();
        public abstract IEnumerator<Routine> InvincibilityRoutine(CancellationToken cancellationToken);
    }
}
