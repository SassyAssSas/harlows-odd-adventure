using System;
using UnityEngine;
using Violoncello.Extensions;

namespace Violoncello.Harlow.Gameplay {
    [RequireComponent(typeof(Animator))]
    public class ActorView : MonoBehaviour {
        [SerializeField]
        private Actor actor;

        [SerializeField, Min(1f)]
        private float _runningAnimationSpeed;

        private Animator _animatorBuffer;
        private Animator Animator => this.GetComponentBuffer(ref _animatorBuffer);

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
            Animator.speed = value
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
            Animator.runtimeAnimatorController = value.AnimatorController;

            UpdateAnimation();
        }

        private void UpdateAnimation() {
            if (!actor.gameObject.activeInHierarchy) {
                return;
            }

            if (actor.IsMoving.Value) {
                Animator.Play($"walk-{GetDirectionName(actor.FacingDirection.Value)}");
            }
            else {
                Animator.Play($"idle-{GetDirectionName(actor.FacingDirection.Value)}");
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
