using System;
using System.Threading;
using System.Collections.Generic;
using Violoncello.Harlow.Global.UI;
using Violoncello.Routines;
using System.Linq;
using UnityEngine;

namespace Violoncello.Harlow.Gameplay.Encounters {
    public class PlayerActionsSelector {
        private EncounterView _view;
        private EncounterModel _model;

        private SessionModel _sessionModel;
        private AudioPlayer _audioPlayer;
        private EncounterAudioConfig _audioConfig;

        private float initialTensionPoints;
        private int[] initialCharactersMana;

        private const int FightMainActionId = 0;
        private const int SkillMainActionId = 1;
        private const int ItemMainActionId = 2;
        private const int DefendMainActionId = 3;
        private const int FleeActionId = 4;

        private PlayerActions playerActions;

        public PlayerActionsSelector(
            EncounterView view,
            EncounterModel model,
            SessionModel sessionModel,
            AudioPlayer audioPlayer,
            EncounterAudioConfig audioConfig
        ) {
            _view = view;
            _model = model;
            _sessionModel = sessionModel;
            _audioPlayer = audioPlayer;
            _audioConfig = audioConfig;
        }

        public IEnumerator<Routine> SelectPlayerActionRoutine(HeapContainer<PlayerActions> selectedActions, EncounterStrategy encounter, int turn, CancellationToken cancellationToken) {
            playerActions = new();
            initialTensionPoints = _model.TensionPoints;
            initialCharactersMana = _sessionModel.PartyMembers.Select(c => c.Mana)
                                                              .ToArray();

            var activePartyMembersIds = _model.GetActivePartyMembersIds();

            if (activePartyMembersIds.Count == 0) { // if all the alive party members are paralyzed - player turn is skipped
                selectedActions.Value = playerActions;
                yield break;
            }

            var aliveCharacterId = 0;
            var characterOrderId = activePartyMembersIds[aliveCharacterId];

            var mainConfirmedSelection = new HeapContainer<bool>();
            var mainSelectedId = new HeapContainer<int>();

            var mainBlockSelectionCondition = new Func<int, bool>((id) => id switch {
                SkillMainActionId => _sessionModel.PartyMembers[characterOrderId].Skills.Length == 0,
                ItemMainActionId => _sessionModel.FoodItems.Count == 0,
                FleeActionId => !encounter.Fleeable,
                _ => false,
            });

            CancellationTokenSource displayLineCts = null;

            _view.BottomInfoPanel.SetSelectedCharacter(characterOrderId, false);

            var flavorText = turn == 0
                 ? encounter.GetFirstText()
                 : encounter.GetFlavorText();

            var typeTextboxText = true;

            while (aliveCharacterId < activePartyMembersIds.Count && !cancellationToken.IsCancellationRequested) {
                characterOrderId = activePartyMembersIds[aliveCharacterId];

                _view.BottomInfoPanel.SetSelectedCharacter(characterOrderId);

                displayLineCts ??= CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
                
                if (typeTextboxText) {
                    typeTextboxText = false;

                    Routine.Run(_view.NarrationTextTyper.TypeTextRoutine(new TextLine(flavorText, 25, textSfx: _audioConfig.TextSfx), false, displayLineCts.Token));
                }
                else {
                    _view.NarrationTextTyper.SetTextImmediately(flavorText);
                }

                yield return Routine.WaitForSubroutine(_view.MainActionButtonSelector.SelectButtonRoutine(
                    confirmedSelection: mainConfirmedSelection,
                    selectedContentId: mainSelectedId,
                    cancellationToken: cancellationToken,
                    blockSelectionCondition: mainBlockSelectionCondition,
                    canBeCancelled: aliveCharacterId != 0
                ));

                _view.NarrationTextTyper.Clear();

                displayLineCts.Cancel();
                displayLineCts.Dispose();
                displayLineCts = null;

                if (!mainConfirmedSelection) {
                    playerActions.RemoveLastAddedAction();
                    aliveCharacterId--;

                    UpdateTensitonAndManaPoints();
                    continue;
                }

                var subActionsConfirmedSelection = new HeapContainer<bool>();

                yield return mainSelectedId.Value switch {
                    FightMainActionId => Routine.WaitForSubroutine(SelectFightActionRoutine(subActionsConfirmedSelection, characterOrderId, cancellationToken)),
                    SkillMainActionId => Routine.WaitForSubroutine(SelectSkillActionRoutine(subActionsConfirmedSelection, characterOrderId, cancellationToken)),
                    ItemMainActionId => Routine.WaitForSubroutine(SelectItemActionRoutine(subActionsConfirmedSelection, characterOrderId, cancellationToken)),
                    DefendMainActionId => Routine.WaitForSubroutine(SelectDefendActionRoutine(subActionsConfirmedSelection, characterOrderId, cancellationToken)),
                    FleeActionId => Routine.WaitForSubroutine(SelectFleeActionRoutine(subActionsConfirmedSelection, cancellationToken)),
                    _ => throw new NotImplementedException($"Unhandled case: {mainSelectedId.Value}"),
                };

                if (!subActionsConfirmedSelection) {
                    continue;
                }

                if (mainSelectedId.Value == FleeActionId) {
                    playerActions.AttemptedFleeing = true;
                    break;
                }

                mainSelectedId.Value = 0;
                aliveCharacterId++;
            }

            _view.BottomInfoPanel.HideSelection();

            selectedActions.Value = playerActions;
        }

        private IEnumerator<Routine> SelectFightActionRoutine(HeapContainer<bool> confirmedSelection, int characterId, CancellationToken cancellationToken) {
            var enemySelectedOrderId = new HeapContainer<int>();
            var enemySelectedFixedId = new HeapContainer<int>();

            yield return Routine.WaitForSubroutine(SelectEnemyIdsRoutine(confirmedSelection, enemySelectedOrderId,  enemySelectedFixedId, characterId, cancellationToken));

            if (confirmedSelection) {
                playerActions.Add(new FightPlayerAction(characterId, enemySelectedOrderId, enemySelectedFixedId));
            }
        }

        private IEnumerator<Routine> SelectSkillActionRoutine(HeapContainer<bool> confirmedSelection, int characterId, CancellationToken cancellationToken) {
            var character = _sessionModel.PartyMembers[characterId];
            
            var blockSelectionCondition = new Func<int, bool>((id) => {
                var skill = character.Skills[id];

                return skill.BlockSelection(_sessionModel, _model) ||
                       skill.ManaCost > character.Mana ||
                       skill.TensionPointsCost > _model.TensionPoints;
            });

            var onButtonSwitch = new Action<int, int>((previousId, currentId) => {
                var skill = character.Skills[currentId];

                _view.SkillDescription.SetAllValues(skill.TensionPointsCost, skill.ManaCost, skill.Description);
                _view.TensionPointsBar.StartPreview(skill.TensionPointsCost);
            });

            onButtonSwitch.Invoke(0, 0);

            var skillConfirmedSelection = new HeapContainer<bool>();
            var skillSelectedId = new HeapContainer<int>();

            while (!cancellationToken.IsCancellationRequested) {
                _view.SkillDescription.gameObject.SetActive(true);

                _view.Textbox.GridButtons.SetNavigation(GridButtonSelector.Navigation.Horizontal);
                _view.Textbox.GridButtons.SetFloat(GridButtonSelector.FloatDirection.Top);
                _view.Textbox.GridButtons.SetButtonsContent(character.Skills.Length, (id, button) => ((TextButton)button).Text = character.Skills[id].Name);

                yield return Routine.WaitForSubroutine(_view.Textbox.GridButtons.SelectButtonRoutine(
                    confirmedSelection: skillConfirmedSelection,
                    selectedContentId: skillSelectedId,
                    cancellationToken: cancellationToken,
                    onButtonSwitch: onButtonSwitch,
                    blockSelectionCondition: blockSelectionCondition,
                    hideSelfAfterSelection: true
                ));

                _view.SkillDescription.gameObject.SetActive(false);
                _view.TensionPointsBar.StopPreview();

                if (!skillConfirmedSelection) {
                    confirmedSelection.Value = false;
                    break;
                }

                var skillTargetConfirmedSelection = new HeapContainer<bool>();

                var skill = character.Skills[skillSelectedId.Value];
                var skillStrategy = skill.CreateStrategy(_view, _model, _sessionModel, character, _audioPlayer, _audioConfig);

                yield return Routine.WaitForSubroutine(skillStrategy.SelectTargetRoutine(skillTargetConfirmedSelection, cancellationToken));

                if (skillTargetConfirmedSelection) {
                    confirmedSelection.Value = true;
                    playerActions.Add(new SkillPlayerAction(characterId, skillStrategy));

                    _model.TensionPoints -= skill.TensionPointsCost;
                    character.Mana -= skill.ManaCost;
                    break;
                }

                yield return Routine.NextFrame();
            }

            UpdateTensitonAndManaPoints();
        }

        private IEnumerator<Routine> SelectItemActionRoutine(HeapContainer<bool> confirmedSelection, int characterId, CancellationToken cancellationToken) {
            var items = _sessionModel.FoodItems.Clone();

            foreach (var action in playerActions.ItemActions) {
                items.RemoveAt(action.ItemId, 1);
            }

            var onButtonSwitch = new Action<int, int>((previousId, currentId) => {
                var item = items[currentId].Item;
                
                if (item.OverrideEncounterDescription) {
                    _view.Textbox.BottomDescription.text = item.EncounterDescription;
                }
                else {
                    var textPieces = new List<string>(2);

                    if (item.RestoreHealth != 0) {
                        var text = item.RestoreHealthInPercents
                            ? $"{item.RestoreHealth}% HP"
                            : $"{item.RestoreHealth} HP";

                        textPieces.Add(text);
                    }

                    if (item.RestoreMana != 0) {
                        var text = item.RestoreManaInPercents
                            ? $"{item.RestoreMana}% MN"
                            : $"{item.RestoreMana} MN";

                        textPieces.Add(text);
                    }

                    _view.Textbox.BottomDescription.text = $"Restores {string.Join(" and ", textPieces)}";
                } 
            });

            onButtonSwitch.Invoke(0, 0);

            _view.Textbox.GridButtons.SetNavigation(GridButtonSelector.Navigation.Horizontal);
            _view.Textbox.GridButtons.SetFloat(GridButtonSelector.FloatDirection.Top);

            var itemSelectedId = new HeapContainer<int>();
            var itemConfirmedSelection = new HeapContainer<bool>();

            while (!cancellationToken.IsCancellationRequested) {
                _view.Textbox.BottomDescription.gameObject.SetActive(true);

                _view.Textbox.GridButtons.SetButtonsContent(items.Count, (id, button) => {
                    var itemName = items[id].Item.ShortestName;
                    var itemAmount = items[id].Amount > 1 ? $"(x{items[id].Amount})" : string.Empty;

                    ((TextButton)button).Text = string.Join(' ', itemName, itemAmount);
                });

                yield return Routine.WaitForSubroutine(_view.Textbox.GridButtons.SelectButtonRoutine(
                    confirmedSelection: itemConfirmedSelection,
                    selectedContentId: itemSelectedId,
                    cancellationToken: cancellationToken,
                    onButtonSwitch: onButtonSwitch,
                    hideSelfAfterSelection: true
                ));

                _view.Textbox.BottomDescription.gameObject.SetActive(false);

                if (!itemConfirmedSelection) {
                    break;
                }

                if (_sessionModel.PartyMembers.Count == 1) { // We don't need to select the character if there's only one of them
                    playerActions.Add(new ItemPlayerAction(characterId, 0, itemSelectedId.Value));
                    confirmedSelection.Value = true;
                    break;
                }
                else {
                    var targetPartyMemberBlockSelectionCondition = new Func<int, bool>((id) => {
                        return !(items[itemSelectedId.Value].Item.CanBeUsedOnFallen || _sessionModel.PartyMembers[id].Health != 0);
                    });

                    var selectedTargetPartyMemberId = new HeapContainer<int>();
                    var confirmedTargetPartyMemberSelection = new HeapContainer<bool>();

                    _view.Textbox.PartyMemberButtonSelector.SetButtonsContent(_sessionModel.PartyMembers.Count, (id, button) => {
                        ((TextButton)button).Text = _sessionModel.PartyMembers[id].Name;
                    });

                    yield return Routine.WaitForSubroutine(_view.Textbox.PartyMemberButtonSelector.SelectButtonRoutine(
                        confirmedSelection: confirmedTargetPartyMemberSelection,
                        selectedContentId: selectedTargetPartyMemberId,
                        cancellationToken: cancellationToken,
                        hideSelfAfterSelection: true,
                        blockSelectionCondition: targetPartyMemberBlockSelectionCondition
                    ));

                    if (confirmedTargetPartyMemberSelection) {
                        playerActions.Add(new ItemPlayerAction(characterId, selectedTargetPartyMemberId.Value, itemSelectedId.Value));
                        confirmedSelection.Value = true;
                        break;
                    }
                }  
            }
        }

        private IEnumerator<Routine> SelectDefendActionRoutine(HeapContainer<bool> confirmedSelection, int characterId, CancellationToken cancellationToken) {
            confirmedSelection.Value = true;
            playerActions.Add(new DefendPlayerAction(characterId));

            _model.TensionPoints += 16;
            _view.TensionPointsBar.SetValue(_model.RoundTensionPoints);

            yield break;
        }

        private IEnumerator<Routine> SelectFleeActionRoutine(HeapContainer<bool> confirmedSelection, CancellationToken cancellationToken) {
            _view.Textbox.GridButtons.SetNavigation(GridButtonSelector.Navigation.Horizontal);

            _view.Textbox.GridButtons.SetButtonsContent(1, (id, button) => {
                ((TextButton)button).Text = "Flee";
            });

            _view.Textbox.BottomDescription.text = "Your turn will be skipped.";

            var selectedId = new HeapContainer<int>();

            _view.Textbox.BottomDescription.gameObject.SetActive(true);

            yield return Routine.WaitForSubroutine(_view.Textbox.GridButtons.SelectButtonRoutine(
                confirmedSelection: confirmedSelection,
                selectedContentId: selectedId,
                cancellationToken: cancellationToken,
                hideSelfAfterSelection: true
            ));

            _view.Textbox.BottomDescription.gameObject.SetActive(false);
        }

        private IEnumerator<Routine> SelectEnemyIdsRoutine(HeapContainer<bool> confirmedSelection, HeapContainer<int> selectedOrderId, HeapContainer<int> selectedFixedId, int characterId, CancellationToken cancellationToken) {
            var character = _sessionModel.PartyMembers[characterId];

            _view.Textbox.EnemyButtonSelector.SetButtonsContent(_model.Enemies.Count, (id, button) => {
                var enemyModel = _model.Enemies.GetAtOrderId(id);

                var enemyButton = (EncounterEnemyButton)button;

                var name = enemyModel.Name.Length > 18
                    ? enemyModel.ShortName
                    : enemyModel.Name;

                enemyButton.Initialize(name, (float)enemyModel.Health / enemyModel.MaxHealth, enemyModel.Level, enemyModel.Level > character.Level);
            });

            var selectedButtonId = new HeapContainer<int>();

            yield return Routine.WaitForSubroutine(_view.Textbox.EnemyButtonSelector.SelectButtonRoutine(
                confirmedSelection: confirmedSelection,
                selectedContentId: selectedButtonId,
                cancellationToken: cancellationToken,
                hideSelfAfterSelection: true
            ));

            selectedOrderId.Value = selectedButtonId;
            selectedFixedId.Value = _model.Enemies.GetAtOrderIdWithMeta(selectedButtonId).FixedId;
        }

        private void UpdateTensitonAndManaPoints() {
            var tensionPointsDelta = 0;

            if (playerActions.SkillActions.Count > 0) {
                tensionPointsDelta -= playerActions.SkillActions.Select(a => a.SkillStrategy.GetSkill())
                                                                    .Select(s => s.TensionPointsCost)
                                                                    .Aggregate((total, next) => total + next);
            }

            tensionPointsDelta += playerActions.DefendActions.Count * 16;

            _model.TensionPoints = initialTensionPoints + tensionPointsDelta;

            for (int i = 0; i < initialCharactersMana.Length; i++) {
                var characterModel = _sessionModel.PartyMembers[i];
                var usedMana = playerActions.SkillActions.FirstOrDefault(s => s.CharacterId == i)?
                                                         .SkillStrategy
                                                         .GetSkill()
                                                         .ManaCost ?? 0;

                characterModel.Mana = initialCharactersMana[i] - usedMana;
            }

            _view.TensionPointsBar.SetValue(_model.RoundTensionPoints);
            _view.BottomInfoPanel.UpdateContent();
        }
    }
}
