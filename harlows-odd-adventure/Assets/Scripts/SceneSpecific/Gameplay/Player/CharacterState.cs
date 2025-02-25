using UnityEngine;

namespace Violoncello.Harlow.Gameplay {
    public readonly struct CharacterState {
        public readonly Vector2 Position { get; }
        public readonly Vector2 Direction { get; }
        public readonly bool IsRunning { get; }

        public CharacterState(Vector2 position, Vector2 animationDirection, bool isRunning) {
            Position = position;
            Direction = animationDirection;
            IsRunning = isRunning;
        }
    }
}
