using UnityEngine;

namespace Violoncello.Harlow.Gameplay {
    public readonly struct CharacterState {
        public readonly Vector3 RoundPosition { get; }
        public readonly Vector3 MovementDirection { get; }
        public readonly Vector2 AnimationDirection { get; }
        public readonly bool IsRunning { get; }

        public CharacterState(Vector3 roundPosition, Vector3 movementDirection, Vector2 animationDirection, bool isRunning) {
            RoundPosition = roundPosition;
            MovementDirection = movementDirection;
            AnimationDirection = animationDirection;
            IsRunning = isRunning;
        }
    }
}
