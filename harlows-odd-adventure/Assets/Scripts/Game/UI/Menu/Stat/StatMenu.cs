using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using UnityEngine.InputSystem;
using Violoncello.Routines;

namespace Violoncello.Bluename {
    public class StatMenu : Menu {
        [SerializeField]
        private PlayerData _playerData;

        private InputService input;

        [SerializeField]
        private CharacterStatsDisplay[] _characterStatsDisplays;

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

            for (int i = 0; i < _playerData.PartyMembers.Count; i++) {
                _characterStatsDisplays[i].Initialize(_playerData.PartyMembers[i]);
            }

            yield return Routine.WaitForEvent<InputAction.CallbackContext>(
                subscribe: (acttion) => input.Player.X.started += acttion,
                unsubscribe: (acttion) => input.Player.X.started -= acttion,
                cancellationToken: cancellationToken
            );

            gameObject.SetActive(false);
        }
    }
}
