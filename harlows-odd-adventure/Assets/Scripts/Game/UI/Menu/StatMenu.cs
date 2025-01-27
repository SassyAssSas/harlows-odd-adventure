using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using UnityEngine.InputSystem;
using Violoncello.Routines;

namespace Violoncello.Bluename {
    public class StatMenu : Menu {
        private InputService input;

        protected override void Awake() {
            base.Awake();

            input = new();
            input.Enable();
        }

        private void Start() {
            gameObject.SetActive(false);
        }

        protected override IEnumerator<Routine> OnBrowseRoutine(CancellationToken cancellationToken) {
            gameObject.SetActive(true);

            yield return Routine.WaitForEvent<InputAction.CallbackContext>(
                subscribe: (acttion) => input.Player.X.started += acttion,
                unsubscribe: (acttion) => input.Player.X.started -= acttion,
                cancellationToken: cancellationToken
            );

            gameObject.SetActive(false);
        }
    }
}
