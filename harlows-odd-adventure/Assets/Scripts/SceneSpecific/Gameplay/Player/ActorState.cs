using UnityEngine;

namespace Violoncello.Harlow.Gameplay {
    public class ActorState {
        public Actor Actor { get; }
        public bool IsMoving { get; }
        public bool IsRunning { get; }
        public Vector2 RoundPosition { get; }
        public Vector2 MovementDirection { get; }
        public Vector2 DeltaRawPosition { get; }
        public Vector2 FacingDirection { get; }
       
        public ActorState(Actor actor, Vector2 roundPosition, Vector2 movementDirection, Vector2 deltaRawPosition, Vector2 facingDirection, bool isRunning, bool isMoving) {
            Actor = actor;
            RoundPosition = roundPosition;
            MovementDirection = movementDirection;
            DeltaRawPosition = deltaRawPosition;
            FacingDirection = facingDirection;
            IsRunning = isRunning;
            IsMoving = isMoving;
        }
    }
}
