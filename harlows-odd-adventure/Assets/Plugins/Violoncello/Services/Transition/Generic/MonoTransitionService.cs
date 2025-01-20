using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using Violoncello.Routines;

namespace Violoncello.Services.Generic {
    public class MonoTransitionService : MonoBehaviour, ITransitionService {
        private Animator _animator;

        public float CurrentTransitionProgress { get; private set; }
        public bool IsTransitioning { get; private set; }

        private string _targetSceneName;
        private TransitionOptions _transitionOptions;

        private void Awake() {
            _animator = GetComponent<Animator>();
            _transitionOptions = new();
        }

        public void Transition(string targetSceneName, TransitionOptions options = null) {
            if (IsTransitioning) {
                throw new Exception("Attempted to start a transition whilst the previous one hasn't finished yet");
            }

            IsTransitioning = true;

            _targetSceneName = targetSceneName;
            _transitionOptions = options ?? new();

            Routine.Run(BeginTransitionNextFrameRoutine());
        }

        public T GetExtras<T>(string key) where T : class {
            if (!_transitionOptions.Extras.TryGetValue(key, out object value)) {
                throw new Exception($"Couldn't find extra data with the {key} key");
            }

            var unboxedValue = value as T;

            if (unboxedValue == null) {
                throw new Exception($"Couldn't unbox extra data with the {key} key to {typeof(T)} type.");
            }

            return unboxedValue;
        }

        private IEnumerator<Routine> BeginTransitionNextFrameRoutine() {
            yield return Routine.NextFrame();

            if (_transitionOptions.IntermediateLoadingSceneOptions != null) {
                yield return Routine.WaitForSubroutine(PerformTransitionRoutine());
            }
            else {
                yield return Routine.WaitForSubroutine(PerformNoLoadingSceneTransitionRoutine());
            }
        }

        private IEnumerator<Routine> PerformTransitionRoutine() {
            var loadingSceneLoadAsyncOperation = BeginDefaultLoadSceneAsync(_transitionOptions.IntermediateLoadingSceneOptions.LoadingSceneName, LoadSceneMode.Single);
            var targetSceneLoadAsyncOperation = BeginDefaultLoadSceneAsync(_targetSceneName, LoadSceneMode.Single);

            yield return Routine.WaitForSubroutine(TryPlayExitAnimationRoutine(_transitionOptions.ExitAnimationName));

            loadingSceneLoadAsyncOperation.allowSceneActivation = true;

            yield return Routine.WaitForSubroutine(TryPlayEntranceAnimationRoutine(_transitionOptions.IntermediateLoadingSceneOptions.EntranceAnimationName));

            yield return Routine.WaitForSubroutine(UpdateProgressUntilSceneIsReadyRoutine(targetSceneLoadAsyncOperation));

            yield return Routine.WaitForSubroutine(TryPlayExitAnimationRoutine(_transitionOptions.IntermediateLoadingSceneOptions.ExitAnimationName));

            targetSceneLoadAsyncOperation.allowSceneActivation = true;

            IsTransitioning = false;

            yield return Routine.WaitForSubroutine(TryPlayEntranceAnimationRoutine(_transitionOptions.EntranceAnimationName));
        }

        private IEnumerator<Routine> PerformNoLoadingSceneTransitionRoutine() {
            var targetSceneLoadAsyncOperation = BeginDefaultLoadSceneAsync(_targetSceneName, LoadSceneMode.Single);

            yield return Routine.WaitForSubroutine(TryPlayExitAnimationRoutine(_transitionOptions.ExitAnimationName));

            yield return Routine.WaitForSubroutine(UpdateProgressUntilSceneIsReadyRoutine(targetSceneLoadAsyncOperation));

            targetSceneLoadAsyncOperation.allowSceneActivation = true;

            IsTransitioning = false;

            yield return Routine.WaitForSubroutine(TryPlayEntranceAnimationRoutine(_transitionOptions.EntranceAnimationName));
        }

        private IEnumerator<Routine> TryPlayEntranceAnimationRoutine(string animationName) {
            if (string.IsNullOrEmpty(animationName)) {
                yield break;
            }

            yield return Routine.WaitForSubroutine(PlayAnimationRoutine(animationName + "Entrance"));
        }

        private IEnumerator<Routine> TryPlayExitAnimationRoutine(string animationName) {
            if (string.IsNullOrEmpty(animationName)) {
                yield break;
            }

            yield return Routine.WaitForSubroutine(PlayAnimationRoutine(animationName + "Exit"));
        }

        private IEnumerator<Routine> PlayAnimationRoutine(string animationName) {
            _animator.Play(animationName);

            yield return Routine.NextFrame();
            yield return Routine.WaitForSeconds(_animator.GetCurrentAnimatorClipInfo(0).Length);
        }

        private IEnumerator<Routine> UpdateProgressUntilSceneIsReadyRoutine(AsyncOperation operation) {
            do {
                CurrentTransitionProgress = operation.progress;

                yield return Routine.NextFrame();
            } while (operation.progress < 0.9f);
        }

        public AsyncOperation BeginDefaultLoadSceneAsync(string sceneName, LoadSceneMode loadSceneMode) {
            var operation = SceneManager.LoadSceneAsync(sceneName, loadSceneMode);
            operation.allowSceneActivation = false;

            return operation;
        }
    }
}