using System;
using UnityEngine;

namespace Violoncello.Harlow.Gameplay {
    [RequireComponent(typeof(Animator))]
    public class ActorView : MonoBehaviour {
        [SerializeField, GetComponent]
        private Animator _animator;

        [SerializeField]
        private Actor actor;

        [SerializeField, Min(1f)]
        private float _runningAnimationSpeed;

        private void Start() {
            OnCharacterConfigValueChanged(actor.CharacterConfig, actor.CharacterConfig.Value);

            actor.IsMoving.ValueChanged += OnIsMovingValueChanged;
            actor.IsRunning.ValueChanged += OnIsRunningValueChanged;
            actor.FacingDirection.ValueChanged += OnFacingDirectionValueChanged;
            actor.MovementDirection.ValueChanged += OnMovementDirectionValueChanged;
            actor.CharacterConfig.ValueChanged += OnCharacterConfigValueChanged;
        }

        private void OnDestroy() {
            actor.IsMoving.ValueChanged -= OnIsMovingValueChanged;
            actor.IsRunning.ValueChanged -= OnIsRunningValueChanged;
            actor.FacingDirection.ValueChanged -= OnFacingDirectionValueChanged;
            actor.MovementDirection.ValueChanged -= OnMovementDirectionValueChanged;
            actor.CharacterConfig.ValueChanged -= OnCharacterConfigValueChanged;
        }

        private void OnIsMovingValueChanged(IReadOnlyObservable<bool> sender, bool value) {
            UpdateAnimation();
        }

        private void OnIsRunningValueChanged(IReadOnlyObservable<bool> sender, bool value) {
            _animator.speed = value
                ? _runningAnimationSpeed
                : 1f;
        }

        private void OnFacingDirectionValueChanged(IReadOnlyObservable<Vector2> sender, Vector2 value) {
            UpdateAnimation();
        }

        private void OnMovementDirectionValueChanged(IReadOnlyObservable<Vector2> sender, Vector2 value) {
            UpdateAnimation();
        }

        private void OnCharacterConfigValueChanged(IReadOnlyObservable<Character> sender, Character value) {
            _animator.runtimeAnimatorController = value.AnimatorController;

            UpdateAnimation();
        }

        private void UpdateAnimation() {
            if (!actor.gameObject.activeInHierarchy) {
                return;
            }

            if (actor.IsMoving.Value) {
                _animator.Play($"walk-{GetDirectionName(actor.FacingDirection.Value)}");
            }
            else {
                _animator.Play($"idle-{GetDirectionName(actor.FacingDirection.Value)}");
            }
        }

        private string GetDirectionName(Vector2 direction) {
            return (direction.x, direction.y) switch {
                (0, 1)  => "up",
                (0, -1) => "down",
                (-1, 0)  => "left",
                (1, 0) => "right",
                _ => throw new NotImplementedException($"Unhandled facing direction {direction}")
            };
        }
    }
}
