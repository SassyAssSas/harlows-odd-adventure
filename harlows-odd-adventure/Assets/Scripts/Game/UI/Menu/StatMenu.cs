using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using UnityEngine.InputSystem;
using Violoncello.Routines;

namespace Violoncello.Bluename {
    public class StatMenu : Submenu {
        private InputService input;

        private void Awake() {
            input = new();
            input.Enable();

            gameObject.SetActive(false);
        }

        public override IEnumerator<Routine> ShowRoutine(CancellationToken cancellationToken) {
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
