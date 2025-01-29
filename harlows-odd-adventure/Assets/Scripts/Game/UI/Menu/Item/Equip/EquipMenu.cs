using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Routines;

namespace Violoncello.Bluename {
    public class EquipMenu : Menu {
        [SerializeField]
        private PlayerData _playerData;

        [SerializeField]
        private ButtonSelector _characterSelector;

        [SerializeField]
        private ButtonSelector _pieceSelector;

        [SerializeField]
        private ButtonSelector _itemSelector;

        public override void UpdateContent() {
            _characterSelector.SetButtonsContent(
                sourceLength: _playerData.PartyMembers.Count,
                bindItem: (id, button) => ((CharacterEquipmentButton)button).Initialize(_playerData.PartyMembers[id])
            );
        }

        public override void EnablePreview() {
            UpdateContent();

            _characterSelector.gameObject.SetActive(true);
        }

        public override void DisablePreview() {
            _characterSelector.gameObject.SetActive(false);
        }

        protected override IEnumerator<Routine> OnBrowseRoutine(CancellationToken cancellationToken = default) {
            UpdateContent();

            _characterSelector.gameObject.SetActive(true);

            var equipConfirmedSelection = new HeapContainer<bool>();
            var equipSelectedButtonId = new HeapContainer<int>();

            while (!cancellationToken.IsCancellationRequested) {
                yield return Routine.NextFrame();

                yield return Routine.WaitForSubroutine(_characterSelector.SelectButtonRoutine(equipConfirmedSelection, equipSelectedButtonId, cancellationToken));

                if (!equipConfirmedSelection) {
                    break;
                }

                var actionConfirmedSelection = new HeapContainer<bool>();
                var actionSelectedButtonId = new HeapContainer<int>();
            }

            _characterSelector.gameObject.SetActive(false);
        }
    }
}
