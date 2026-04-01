using UnityEngine;

namespace Violoncello.Harlow.Gameplay {
    public abstract class Actor : PixelPerfectMonobehaviour {
        public abstract IReadOnlyObservable<bool> IsMoving { get; }
        public abstract IReadOnlyObservable<bool> IsRunning { get; }
        public abstract IReadOnlyObservable<Vector2> MovementDirection { get; }
        public abstract IReadOnlyObservable<Vector2> DeltaRawPosition { get; }
        public abstract IReadOnlyObservable<Vector2> FacingDirection { get; }
        public abstract IReadOnlyObservable<Character> CharacterConfig { get; }

        public abstract ActorState GetActorState();
        public abstract void FaceDirection(Vector2 direction);
    }
}
