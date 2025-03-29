using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Routines;
using Violoncello.Harlow.Global.UI;
using Zenject;
using UnityEngine.SceneManagement;

namespace Violoncello.Harlow.Disclaimer {
    public class DisclaimerRoot : MonoBehaviour {
        [SerializeField]
        private string _nextSceneName;

        [SerializeField]
        private float _skipDisclaimerAfterTimeSeconds;

        private CancellationTokenSource cts;
        private InputService input;

        private Cover _cover;

        [Inject]
        private void Construct(Cover cover) {
            _cover = cover;
        }

        private void Awake() {
            cts = new();
            input = new();
        }

        private void Start() {
            Routine.Run(StartRoutine(cts.Token));
        }

        private void OnDestroy() {
            input.Disable();
            input.Dispose();

            cts?.Cancel();
            cts?.Dispose();
            cts = null;
        }

        private IEnumerator<Routine> StartRoutine(CancellationToken cancellationToken) {
            yield return Routine.WaitForSubroutine(_cover.HideRoutine(1f));

            yield return Routine.WaitForSeconds(1f, cancellationToken);

            yield return Routine.WaitForSubroutine(WaitForTimeOrInputRoutine(cancellationToken));

            yield return Routine.WaitForSubroutine(_cover.ShowRoutine(1f));

            SceneManager.LoadScene(_nextSceneName);
        }

        private IEnumerator<Routine> WaitForTimeOrInputRoutine(CancellationToken cancellationToken) {
            input.Enable();

            var elapsedTime = 0f;

            while (elapsedTime != 1f && !cancellationToken.IsCancellationRequested) {
                if (input.Player.Z.WasPressedThisFrame()) {
                    break;
                }

                elapsedTime = _skipDisclaimerAfterTimeSeconds > 0
                    ? Mathf.Clamp01(elapsedTime + Time.deltaTime / _skipDisclaimerAfterTimeSeconds)
                    : 1f;

                yield return Routine.NextFrame();
            }

            input.Disable();
        }
    }
}
