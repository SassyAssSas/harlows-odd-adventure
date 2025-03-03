using UnityEngine;

namespace Violoncello.Harlow.Gameplay {
    public abstract class Actor : PixelPerfectMonobehaviour {
        public abstract bool IsMoving { get; }
        public abstract bool IsRunning { get;  }
        public abstract Vector2 MovementDirection { get; }
        public abstract Vector2 DeltaRawPosition { get; }
        public abstract Vector2 FacingDirection { get; }

        public abstract ActorState GetActorState();
    }
}
