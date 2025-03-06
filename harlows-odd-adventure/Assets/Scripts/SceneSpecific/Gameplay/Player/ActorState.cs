using System;
using UnityEngine;

namespace Violoncello.Harlow.Gameplay {
    public class ActorState {
        public Actor Actor { get; private set; }
        public bool IsMoving { get; private set; }
        public bool IsRunning { get; private set; }
        public Vector2 RoundPosition { get; private set; }
        public Vector2 MovementDirection { get; private set; }
        public Vector2 DeltaRawPosition { get; private set; }
        public Vector2 FacingDirection { get; private set; }
       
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
