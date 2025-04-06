using System;
using System.Collections.Generic;
using System.Threading;
using System.Linq;
using UnityEngine;
using Violoncello.Routines;
using Violoncello.Harlow.Global.UI;
using Zenject;

namespace Violoncello.Harlow.Gameplay {
    public class EquipMenu : Menu {
        [SerializeField]
        private ListButtonSelector _characterSelector;

        [SerializeField]
        private ListButtonSelector _pieceSelector;

        [SerializeField]
        private EquipPieceSelectionMenuInfoDisplay _pieceSelectionMenuInfo;

        [SerializeField]
        private ListButtonSelector _itemSelector;

        private bool inPreviewMode;

        private const int MaxNameWidth = 186;

        private SessionModel _sessionModel;

        [Inject]
        private void Construct(SessionModel sessionModel) {
            _sessionModel = sessionModel;
        }

        public override void UpdateContent() {
            _characterSelector.SetButtonsContent(
                sourceLength: _sessionModel.PartyMembers.Count,
                bindItem: (id, button) => ((CharacterEquipmentButton)button).Initialize(_sessionModel.PartyMembers[id])
            );
        }

        public override void EnablePreview() {
            if (inPreviewMode) {
                return;
            }

            inPreviewMode = true;

            UpdateContent();

            _characterSelector.ShowPreview();
            _characterSelector.gameObject.SetActive(true);
        }

        public override void DisablePreview() {
            if (!inPreviewMode) {
                return;
            }

            inPreviewMode = false;

            _characterSelector.Show();
            _characterSelector.gameObject.SetActive(false);
        }

        protected override IEnumerator<Routine> OnBrowseRoutine(CancellationToken cancellationToken = default) {
            DisablePreview();

            _characterSelector.gameObject.SetActive(true);

            var characterSelectionConfirmed = new HeapContainer<bool>();
            var characterSelectedContentId = new HeapContainer<int>();

            while (!cancellationToken.IsCancellationRequested) {
                UpdateContent();

                yield return Routine.NextFrame();

                yield return Routine.WaitForSubroutine(_characterSelector.SelectButtonRoutine(characterSelectionConfirmed, characterSelectedContentId, cancellationToken));

                if (!characterSelectionConfirmed) {
                    break;
                }
                _characterSelector.gameObject.SetActive(false);

                yield return Routine.WaitForSubroutine(EquipMenuRoutine(_sessionModel.PartyMembers[characterSelectedContentId.Value], cancellationToken));

                _characterSelector.gameObject.SetActive(true);
            }

            _characterSelector.gameObject.SetActive(false);
        }

        private IEnumerator<Routine> EquipMenuRoutine(CharacterModel data, CancellationToken cancellationToken = default) {
            _pieceSelector.gameObject.SetActive(true);

            var pieceSelectionConfirmed = new HeapContainer<bool>();
            var pieceSelectedContentId = new HeapContainer<int>();

            InitializePieceSelectionMenu(data);

            var blockSelectionCondition = new Func<int, bool>((id) => !_sessionModel.EquipmentItems.Any((p) => EquipmentFilter(p.Item, (EquipmentSlot)id, data.Config)));

            while (!cancellationToken.IsCancellationRequested) {
                yield return Routine.WaitForSubroutine(_pieceSelector.SelectButtonRoutine(pieceSelectionConfirmed, pieceSelectedContentId, cancellationToken, blockSelectionCondition: blockSelectionCondition));

                if (!pieceSelectionConfirmed) {
                    break;
                }

                _pieceSelector.gameObject.SetActive(false);
                _itemSelector.gameObject.SetActive(true);

                var selectedSlot = (EquipmentSlot)pieceSelectedContentId.Value;
                var filteredEquipment = _sessionModel.EquipmentItems.Where(p => EquipmentFilter(p.Item, selectedSlot, data.Config)).ToArray();

                _itemSelector.SetButtonsContent(filteredEquipment.Length, (id, button) => {
                    var pair = filteredEquipment[id];
                    var labelValueButton = (LabelValueButton)button;

                    var name = labelValueButton.GetTextDisplayPreferredSize(pair.Item.Name).x <= MaxNameWidth
                        ? pair.Item.Name
                        : labelValueButton.GetTextDisplayPreferredSize(pair.Item.ShortName).x <= MaxNameWidth
                            ? pair.Item.ShortName
                            : pair.Item.ShortestName;

                    var amount = pair.Amount > 1
                        ? $"(x{pair.Amount})"
                        : string.Empty;

                    labelValueButton.SetTextAndValue(name, amount);
                });

                var itemSelectionConfirmed = new HeapContainer<bool>();
                var itemSelectedContentId = new HeapContainer<int>();

                yield return Routine.WaitForSubroutine(_itemSelector.SelectButtonRoutine(
                    confirmedSelection: itemSelectionConfirmed, 
                    selectedContentId: itemSelectedContentId
                ));

                _pieceSelector.gameObject.SetActive(true);
                _itemSelector.gameObject.SetActive(false);

                if (!itemSelectionConfirmed) {
                    continue;
                }

                if (filteredEquipment[itemSelectedContentId.Value].Amount > 1) {
                    filteredEquipment[itemSelectedContentId.Value].Amount--;
                }
                else {
                    _sessionModel.EquipmentItems.Remove(filteredEquipment[itemSelectedContentId.Value].Item, 1);
                }

                if (data.Equipment[pieceSelectedContentId.Value] != null) {
                    _sessionModel.EquipmentItems.Add(data.Equipment[pieceSelectedContentId.Value], 1);
                }

                data.ReplaceEquipmentInSlot(selectedSlot, filteredEquipment[itemSelectedContentId.Value].Item);

                InitializePieceSelectionMenu(data);

                yield return Routine.NextFrame();
            }

            _pieceSelector.gameObject.SetActive(false);
        }

        private bool EquipmentFilter(Equipment equipment, EquipmentSlot slot, Character character) {
            if (equipment.UseWhitelist) {
                return equipment.Slot == slot && equipment.EquipWhilelist.Contains(character);
            }

            return equipment.Slot == slot;
        }

        private void InitializePieceSelectionMenu(CharacterModel data) {
            _pieceSelectionMenuInfo.Initialize(data);
            _pieceSelector.SetButtonsContent(data.Equipment.Length, (id, button) => ((TextButton)button).Text = data.Equipment[id] != null ? data.Equipment[id].Name : "(none)");
        }
    }
}
