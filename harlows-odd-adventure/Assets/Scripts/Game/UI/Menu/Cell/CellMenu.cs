using System.Collections.Generic;
using System.Threading;
using UnityEngine.InputSystem;
using Violoncello.Routines;

namespace Violoncello.Bluename {
    public class CellMenu : Menu {
        private InputService input;

        protected override void Awake() {
            base.Awake();

            input = new();
            input.Enable();
        }

        private void Start() {
            gameObject.SetActive(false);
        }

        protected override IEnumerator<Routine> OnBrowseRoutine(CancellationToken cancellationToken = default) {
            gameObject.SetActive(true);

            yield return Routine.WaitForEvent<InputAction.CallbackContext>(
                subscribe: (callback) => input.Player.X.started += callback,
                unsubscribe: (callback) => input.Player.X.started -= callback,
                cancellationToken: cancellationToken
            );

            gameObject.SetActive(false);
        }
    }
}
