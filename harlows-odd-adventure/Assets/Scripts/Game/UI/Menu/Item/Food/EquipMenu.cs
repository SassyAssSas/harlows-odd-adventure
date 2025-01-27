using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Routines;

namespace Violoncello.Bluename {
    public class EquipMenu : Menu {
        [SerializeField]
        private PlayerData _playerData;

        [SerializeField]
        private ButtonSelector _equipmentButtonSelector;

        private void Start() {
            UpdateContent();

            gameObject.SetActive(false);
        }

        public override void UpdateContent() {
            _equipmentButtonSelector.SetButtonsContent(
                sourceLength: _playerData.PartyMembers.Count,
                bindItem: (id, button) => ((CharacterEquipmentButton)button).Initialize(_playerData.PartyMembers[id])
            );
        }

        protected override IEnumerator<Routine> OnBrowseRoutine(CancellationToken cancellationToken = default) {
            UpdateContent();

            var equipConfirmedSelection = new HeapContainer<bool>();
            var equipSelectedButtonId = new HeapContainer<int>();

            while (!cancellationToken.IsCancellationRequested) {
                yield return Routine.NextFrame();

                yield return Routine.WaitForSubroutine(_equipmentButtonSelector.SelectButtonRoutine(equipConfirmedSelection, equipSelectedButtonId, cancellationToken));

                if (!equipConfirmedSelection) {
                    break;
                }

                var actionConfirmedSelection = new HeapContainer<bool>();
                var actionSelectedButtonId = new HeapContainer<int>();
            }
        }
    }
}
