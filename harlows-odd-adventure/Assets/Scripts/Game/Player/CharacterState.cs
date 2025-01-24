using UnityEngine;

namespace Violoncello.Bluename {
    public readonly struct CharacterState {
        public readonly Vector2 MovementDirection { get; }
        public readonly Vector2 Direction { get; }
        public readonly float MovementSpeed { get; }
        public readonly float DeltaTime { get; }
        public readonly bool IsRunning { get; }

        public CharacterState(Vector2 movementDirection, Vector2 animationDirection, float movementSpeed, float deltaTime, bool isRunning) {
            MovementDirection = movementDirection;
            Direction = animationDirection;
            MovementSpeed = movementSpeed;
            DeltaTime = deltaTime;
            IsRunning = isRunning;
        }
    }
}
