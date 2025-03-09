using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using UnityEngine;
using Violoncello.Harlow.Gameplay.Encounters;
using Violoncello.Harlow.Global.UI;
using Violoncello.Routines;
using Zenject;

namespace Violoncello.Harlow.Gameplay {
    public class EncounterPlayerTurnState {
        private AudioPlayer _audioPlayer;
        private SessionModel _sessionModel;

        private EncounterView _view;
        private EncounterModel _model;

        private EncounterAudioConfig _audioConfig;

        private Encounter _currentEncounter;
        private int _currentTurn;

        private LinkedList<PlayerAction> playerActions;

        private const int FightMainActionId = 0;
        private const int SkillMainActionId = 1;
        private const int ItemMainActionId = 2;
        private const int DefendMainActionId = 3;
        private const int FleeActionId = 4;

        [Inject]
        public EncounterPlayerTurnState(
            EncounterView view,
            EncounterModel model,
            EncounterAudioConfig audioConfig,
            AudioPlayer audioPlayer,
            SessionModel sessionModel
        ) {
            _view = view;
            _model = model;

            _audioConfig = audioConfig;

            _audioPlayer = audioPlayer;
            _sessionModel = sessionModel;
        }

        public IEnumerator<Routine> PerformRoutine(Encounter encounter, int turn, HeapContainer<EncounterTurnResult> result, CancellationToken cancellationToken = default) {
            UpdatePartyMembers();

            _currentEncounter = encounter;
            _currentTurn = turn;

            var didFlee = new HeapContainer<bool>();

            yield return Routine.WaitForSubroutine(SelectActionsRoutine(didFlee, cancellationToken));

            if (didFlee) {
                var fleeSucecssed = new HeapContainer<bool>();

                yield return Routine.WaitForSubroutine(PerformFleeAction(fleeSucecssed, cancellationToken));

                if (fleeSucecssed) {
                    result.Value = EncounterTurnResult.Interrupted;
                }

                yield break;
            }

            yield return Routine.WaitForSubroutine(PerformItemAction());

            PerformDefendAction();

            yield return Routine.WaitForSubroutine(PerformFightAndEnemyTargettedSkill(cancellationToken));

            if (_model.Enemies.Count == 0) {
                result.Value = EncounterTurnResult.Victory;
                yield return Routine.WaitForSubroutine(VictoryRoutine(cancellationToken));

                yield break;
            }

            result.Value = EncounterTurnResult.InProgress;
        }

        private void UpdatePartyMembers() {
            foreach (var element in _model.PartyMembers) {
                element.Item.IsDefending = false;

                for (int i = 0; i < element.Item.StatusEffects.Count; i++) {
                    var effect = element.Item.StatusEffects[i];

                    effect.TurnsLeft--;
                }

                element.Item.StatusEffects.RemoveAll(e => e.TurnsLeft <= 0);
            }
        }

        private IEnumerator<Routine> SelectActionsRoutine(HeapContainer<bool> didFlee, CancellationToken cancellationToken) {
            var partyMembersAmount = _sessionModel.PartyMembers.Count;
            playerActions = new();

            var currentCharacterOrderId = 0;

            var mainConfirmedSelection = new HeapContainer<bool>();
            var mainSelectedId = new HeapContainer<int>();

            var mainBlockSelectionCondition = new Func<int, bool>((id) => id switch {
                SkillMainActionId => _sessionModel.PartyMembers[currentCharacterOrderId].Skills.Length == 0,
                ItemMainActionId => _sessionModel.FoodItems.Count == 0,
                _ => false,
            });

            CancellationTokenSource displayLineCts = null;
            
            while (currentCharacterOrderId < partyMembersAmount && !cancellationToken.IsCancellationRequested) {
                _view.Stats.SetSelectedCharacter(currentCharacterOrderId);

                displayLineCts ??= CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
                Routine.Run(_view.Textbox.DisplayLineRoutine(new DialogueLine(_currentEncounter.IntroText, 25, SoundMode.Repeat, _audioConfig.TextSfx), displayLineCts.Token, false, false));

                yield return Routine.WaitForSubroutine(_view.MainActionButtonSelector.SelectButtonRoutine(
                    confirmedSelection: mainConfirmedSelection,
                    selectedContentId: mainSelectedId,
                    cancellationToken: cancellationToken,
                    blockSelectionCondition: mainBlockSelectionCondition,
                    canBeCancelled: currentCharacterOrderId != 0
                ));

                displayLineCts.Cancel();
                displayLineCts.Dispose();
                displayLineCts = null;

                if (!mainConfirmedSelection) {
                    playerActions.RemoveLast();
                    currentCharacterOrderId--;
                    continue;
                }

                var subActionsConfirmedSelection = new HeapContainer<bool>();
                var selectedSubActionsIds = new HeapContainer<int[]>();

                yield return mainSelectedId.Value switch {
                    FightMainActionId   => Routine.WaitForSubroutine(SelectFightActionRoutine(subActionsConfirmedSelection, selectedSubActionsIds, cancellationToken)),
                    SkillMainActionId   => Routine.WaitForSubroutine(SelectSkillActionRoutine(subActionsConfirmedSelection, selectedSubActionsIds, currentCharacterOrderId, cancellationToken)),
                    ItemMainActionId    => Routine.WaitForSubroutine(SelectItemActionRoutine(subActionsConfirmedSelection, selectedSubActionsIds, cancellationToken)),
                    DefendMainActionId  => Routine.WaitForSubroutine(SelectDefendActionRoutine(subActionsConfirmedSelection, selectedSubActionsIds, cancellationToken)),
                    FleeActionId        => Routine.WaitForSubroutine(SelectFleeActionRoutine(subActionsConfirmedSelection, selectedSubActionsIds, cancellationToken)),
                    _ => throw new NotImplementedException($"Unhandled case: {mainSelectedId.Value}"),
                };

                if (!subActionsConfirmedSelection) {
                    continue;
                }

                if (mainSelectedId.Value == FleeActionId) {
                    didFlee.Value = true;
                    break;
                }

                var playerAction = new PlayerAction(currentCharacterOrderId, mainSelectedId.Value, selectedSubActionsIds.Value);
                var linkedListNode = new LinkedListNode<PlayerAction>(playerAction);

                playerActions.AddLast(linkedListNode);

                currentCharacterOrderId++;
            }

            _view.Stats.SetSelectedCharacter(0);
        }

        // Select

        private IEnumerator<Routine> SelectFightActionRoutine(HeapContainer<bool> confirmedSelection, HeapContainer<int[]> selectedId, CancellationToken cancellationToken) {
            var enemySelectedId = new HeapContainer<int>();
            
            yield return Routine.WaitForSubroutine(SelectEnemyRoutine(confirmedSelection, enemySelectedId, cancellationToken));

            if (confirmedSelection) {
                selectedId.Value = new int[] { enemySelectedId.Value };
            }    
        }

        private IEnumerator<Routine> SelectSkillActionRoutine(HeapContainer<bool> confirmedSelection, HeapContainer<int[]> selectedId, int characterId, CancellationToken cancellationToken) {
            var character = _sessionModel.PartyMembers[characterId];

            var onButonSwitch = new Action<int, int>((previousId, currentId) => _view.Textbox.BottomDescription.text = character.Skills[currentId].ShortDescription);

            onButonSwitch.Invoke(0, 0);

            _view.Textbox.GridButtons.SetNavigation(GridButtonSelector.Navigation.Horizontal);
            _view.Textbox.GridButtons.SetButtonsContent(character.Skills.Length, (id, button) => ((TextButton)button).Text = character.Skills[id].Name);

            var skillConfirmedSelection = new HeapContainer<bool>();
            var skillSelectedId = new HeapContainer<int>();

            while (!cancellationToken.IsCancellationRequested) {
                yield return Routine.WaitForSubroutine(_view.Textbox.SelectGridButtonRoutine(
                    confirmedSelection: skillConfirmedSelection, 
                    selectedContentId: skillSelectedId, 
                    cancellationToken: cancellationToken, 
                    onButtonSwitch: onButonSwitch
                ));

                if (!skillConfirmedSelection) {
                    confirmedSelection.Value = false;
                    break;
                }

                var skillTargetSelectedId = new HeapContainer<int>();
                var skillTargetConfirmedSelection = new HeapContainer<bool>();

                switch (character.Skills[skillSelectedId.Value].Target) {
                    case SkillTarget.Teammate:
                        yield return Routine.WaitForSubroutine(SelectPartyMemberRoutine(skillTargetConfirmedSelection, skillTargetSelectedId, cancellationToken));
                        break;
                    case SkillTarget.Enemy:
                        yield return Routine.WaitForSubroutine(SelectEnemyRoutine(skillTargetConfirmedSelection, skillTargetSelectedId, cancellationToken));
                        break;
                    case SkillTarget.AllTeammates:
                        skillTargetConfirmedSelection.Value = true;
                        break;
                    case SkillTarget.AllEnemies:
                        skillTargetConfirmedSelection.Value = true;
                        break;
                    default:
                        throw new NotImplementedException();
                }
                
                if (skillTargetConfirmedSelection) {
                    confirmedSelection.Value = true;
                    selectedId.Value = new int[] {
                        skillSelectedId.Value,
                        skillTargetSelectedId.Value
                    };
                    break;
                }

                yield return Routine.NextFrame();
            }
        }

        private IEnumerator<Routine> SelectItemActionRoutine(HeapContainer<bool> confirmedSelection, HeapContainer<int[]> selectedId, CancellationToken cancellationToken) {
            var items = _sessionModel.FoodItems.Clone();

            foreach (var action in playerActions) {
                if (action.MainActionId == ItemMainActionId) {
                    items.RemoveAt(action.SubActionsIds[0], 1);
                }
            }

            var onSelectionSwitch = new Action<int, int>((previousId, currentId) => {
                var textItems = new List<string>(2);

                if (items[currentId].Item.RestoreHealth != 0) {
                    textItems.Add($"{items[currentId].Item.RestoreHealth} HP");
                }

                if (items[currentId].Item.RestoreMana != 0) {
                    textItems.Add($"{items[currentId].Item.RestoreMana} MANA");
                }

                _view.Textbox.BottomDescription.text = $"Restores {string.Join(" and ", textItems)}.";
            });

            onSelectionSwitch.Invoke(0, 0);

            _view.Textbox.GridButtons.SetNavigation(GridButtonSelector.Navigation.Horizontal);

            _view.Textbox.GridButtons.SetButtonsContent(items.Count, (id, button) => {
                var itemName = items[id].Item.ShortestName;
                var itemAmount = items[id].Amount > 1 ? $"(x{items[id].Amount})" : string.Empty;

                ((TextButton)button).Text = string.Join(' ', itemName, itemAmount);
            });

            var itemSelectedId = new HeapContainer<int>();

            _view.Textbox.BottomDescription.gameObject.SetActive(true);

            yield return Routine.WaitForSubroutine(_view.Textbox.SelectGridButtonRoutine(confirmedSelection, itemSelectedId, cancellationToken, onSelectionSwitch));

            _view.Textbox.BottomDescription.gameObject.SetActive(false);

            if (confirmedSelection) {
                selectedId.Value = new int[] { itemSelectedId.Value };
            }
        }

        private IEnumerator<Routine> SelectDefendActionRoutine(HeapContainer<bool> confirmedSelection, HeapContainer<int[]> selectedId, CancellationToken cancellationToken) {
            confirmedSelection.Value = true;

            yield break;
        }

        private IEnumerator<Routine> SelectFleeActionRoutine(HeapContainer<bool> confirmedSelection, HeapContainer<int[]> selectedId, CancellationToken cancellationToken) {
            _view.Textbox.GridButtons.SetNavigation(GridButtonSelector.Navigation.Horizontal);

            _view.Textbox.GridButtons.SetButtonsContent(1, (id, button) => {
                ((TextButton)button).Text = "Flee";
            });

            _view.Textbox.BottomDescription.text = "(All your turns will be skipped)";

            var buttonSelectedId = new HeapContainer<int>();

            _view.Textbox.BottomDescription.gameObject.SetActive(true);

            yield return Routine.WaitForSubroutine(_view.Textbox.SelectGridButtonRoutine(confirmedSelection, buttonSelectedId, cancellationToken));

            _view.Textbox.BottomDescription.gameObject.SetActive(false);

            if (confirmedSelection) {
                selectedId.Value = new int[] { buttonSelectedId.Value };
            }
        }

        // Perform

        private IEnumerator<Routine> PerformFightAndEnemyTargettedSkill(CancellationToken cancellationToken) {
            var fightActions = playerActions.Where(a => a.MainActionId == FightMainActionId).ToArray();
            var skillActions = playerActions.Where(a => a.MainActionId == SkillMainActionId)
                                            .Where(a => _sessionModel.PartyMembers[a.CharacterId].Skills[a.SubActionsIds[0]].Target == SkillTarget.Enemy)
                                            .ToArray();

            var totalActionsAmount = fightActions.Length + skillActions.Length;

            if (totalActionsAmount == 0) {
                yield break;
            }

            _view.ReticleTarget.Show();
            _view.ReticleTarget.ResetBackground();

            var awaiters = new RoutineAwaiter[totalActionsAmount];

            var fixedId = 0;

            for (int i = 0; i < fightActions.Length; i++) {
                var characterModel = _sessionModel.PartyMembers[fightActions[i].CharacterId];
                var firstSpawnDelay = UnityEngine.Random.Range(0, 0.4f) * i;
                var spawnSide = (ReticleSpawnSide)UnityEngine.Random.Range(0, 2);

                var reticleQueueSettings = new ReticleQueueSettings(1, i, totalActionsAmount, firstSpawnDelay, 0, spawnSide, characterModel.AssociatedColor, string.Empty);

                awaiters[i] = Routine.Run(HitEnemyRoutine(fixedId, fightActions[i].SubActionsIds[0], characterModel, reticleQueueSettings, cancellationToken));

                fixedId++;
            }

            for (int i = 0; i < skillActions.Length; i++) {
                var characterModel = _sessionModel.PartyMembers[skillActions[i].CharacterId];
                var skill = characterModel.Skills[skillActions[i].SubActionsIds[0]];

                var spawnSide = (ReticleSpawnSide)UnityEngine.Random.Range(0, 2);

                var reticleQueueSettings = new ReticleQueueSettings(
                    amount: skill.ReticlesAmount,
                    rowOrderId: fixedId,
                    totalRowsAmount: totalActionsAmount,
                    firstSpawnDelaySeconds: 0,
                    spawnDelaySeconds: skill.ReticleSpawnDelaySecond,
                    spawnSide: spawnSide,
                    color: characterModel.AssociatedColor,
                    hitSoundName: skill.ReticleHitSound.Name
                );

                awaiters[i] = Routine.Run(SkillEnemyRoutine(skillActions[i].SubActionsIds[1], skill, reticleQueueSettings, cancellationToken));

                fixedId++;
            }

            yield return Routine.WaitForAll(awaiters);

            yield return Routine.WaitForSeconds(0.3f);

            var enemiesToRemoveFixedIds = new List<int>();

            foreach (var element in _model.Enemies) {
                if (element.Item.Health <= 0) {
                    enemiesToRemoveFixedIds.Add(element.FixedId);
                }
            }

            foreach (var enemyFixedId in enemiesToRemoveFixedIds) {
                _model.Enemies.RemoveAtFixedId(enemyFixedId);
                Routine.Run(_view.DespawnEnemyAnimatedRoutine(enemyFixedId));
            }
            
            if (enemiesToRemoveFixedIds.Count != 0 && _audioConfig.DeathScreams.Length != 0) {
                var screamId = UnityEngine.Random.Range(0, _audioConfig.DeathScreams.Length);

                _audioPlayer.PlayOneShot(_audioConfig.DeathScreams[screamId].Name);
            }
            
            Routine.Run(_view.AnimateAndDespawnAllDamageDisplaysRoutine());
            Routine.Run(_view.AnimateAndDespawnAllEffectPopups());

            yield return Routine.WaitForSubroutine(_view.ReticleTarget.ShirnkBackgroundRoutine(cancellationToken));

            _view.ReticleTarget.Hide();
        }

        private IEnumerator<Routine> PerformItemAction() {
            var itemActions = playerActions.Where(a => a.MainActionId == ItemMainActionId).ToArray();

            if (itemActions.Length == 0) {
                yield break;
            }

            foreach (var action in itemActions) {
                var character = _sessionModel.PartyMembers[action.CharacterId];
                var item = _sessionModel.FoodItems[action.SubActionsIds[0]].Item;

                character.Health = Mathf.Clamp(character.Health + item.RestoreHealth, 0, character.MaxHealth);
                character.Mana = Mathf.Clamp(character.Mana + item.RestoreMana, 0, 100);

                _sessionModel.FoodItems.RemoveAt(action.SubActionsIds[0], 1);

                _audioPlayer.PlayOneShot(_audioConfig.HealSfx.Name);
                _view.Stats.UpdateContent();

                yield return Routine.WaitForSeconds(0.5f);
            }
        }

        private void PerformDefendAction() {
            foreach (var action in playerActions) {
                if (action.MainActionId == DefendMainActionId) {
                    _model.PartyMembers.GetAtFixedId(action.CharacterId).IsDefending = true;
                }
            }
        }

        private IEnumerator<Routine> PerformFleeAction(HeapContainer<bool> fleeSuccessed, CancellationToken cancellationToken) {
            var chance = Mathf.Clamp01(0.5f + 0.1f * _model.FleeAttempts);

            fleeSuccessed.Value = UnityEngine.Random.value <= chance;

            if (fleeSuccessed.Value) {
                _view.Textbox.Text.gameObject.SetActive(true);
                _view.Textbox.Text.SetButtonAlignedText("  Nigerundayooooo!\n\n" +
                                                        "* The secret technique!");

                _audioPlayer.PlayOneShot(_audioConfig.FleeSfx.Name);
                yield return Routine.WaitForSubroutine(_view.SoulFlee.AnimateRoutine());
            }
            else {
                _model.FleeAttempts++;
            }
        }

        private IEnumerator<Routine> HitEnemyRoutine(int id, int enemyOrderId, CharacterModel characterModel, ReticleQueueSettings reticlesQueueSettings, CancellationToken cancellationToken) {
            var accuracy = new HeapContainer<float>();

            yield return Routine.WaitForSubroutine(_view.ReticleTarget.HitRoutine(accuracy, reticlesQueueSettings, cancellationToken));
        
            _view.SpawnSlashOnEnemyOrderId(id, enemyOrderId, characterModel.AssociatedColor);

            _audioPlayer.PlayOneShot(_audioConfig.SlashSfx.Name);

            yield return Routine.WaitForSubroutine(_view.SlashAnimateAndDespawnRoutine(id));

            const int damageBonus = 10;

            var enemyModel = _model.Enemies.GetAtOrderId(enemyOrderId);

            var damage = Mathf.RoundToInt(((characterModel.GetTotalAttack() + damageBonus) * accuracy) - enemyModel.Defense);
            if (damage < 0) {
                damage = 0;
            }

            var startFilling = (float)enemyModel.Health / enemyModel.MaxHealth;

            enemyModel.Health = Mathf.Max(enemyModel.Health - damage, 0);

            var targetFilling = (float)enemyModel.Health / enemyModel.MaxHealth;

            if (!_view.DamageViews.ContainsFixedId(enemyOrderId)) {
                _view.SpawnDamageDisplayOnEnemyOrderId(enemyOrderId, startFilling, enemyOrderId);
            }

            if (accuracy == null) {
                _view.DamageViews.GetAtFixedId(enemyOrderId).StackMissValue(characterModel.AssociatedColor, targetFilling);
            }
            else if (damage == 0) {
                _audioPlayer.PlayOneShot(_audioConfig.HitBlockedSfx.Name);
                _view.DamageViews.GetAtFixedId(enemyOrderId).StackBlockedValue(characterModel.AssociatedColor, targetFilling);
            }
            else {
                _audioPlayer.PlayOneShot(_audioConfig.EnemyGettingDamagedSfx.Name);
                _view.DamageViews.GetAtFixedId(enemyOrderId).StackDamageValue(damage, characterModel.AssociatedColor, targetFilling);
            }
        }

        private IEnumerator<Routine> SkillEnemyRoutine(int enemyOrderId, Skill skill, ReticleQueueSettings reticlesQueueSettings, CancellationToken cancellationToken) {
            var accuracy = new HeapContainer<float>();

            yield return Routine.WaitForSubroutine(_view.ReticleTarget.HitRoutine(accuracy, reticlesQueueSettings, cancellationToken));

            var success = UnityEngine.Random.value <= accuracy * skill.StatusEffectChance;

            if (!_view.EffectPopupViews.ContainsFixedId(enemyOrderId)) {
                _view.SpawnEffectPopupOnEnemyOrderId(enemyOrderId, enemyOrderId, skill.EffectIcon);
            }

            if (success) {
                _audioPlayer.PlayOneShot(skill.EffectSound.Name);
                yield return Routine.WaitForSubroutine(_view.EffectPopupViews.GetAtFixedId(enemyOrderId).StackEffectRoutine(skill.EffectIcon, cancellationToken));
            }
            else {
                yield return Routine.WaitForSubroutine(_view.EffectPopupViews.GetAtFixedId(enemyOrderId).StackEffectRoutine(skill.NoEffectIcon, cancellationToken));
            }
        }

        private IEnumerator<Routine> VictoryRoutine(CancellationToken cancellationToken) {
            _audioPlayer.StopBackgroundMusic();

            var experience = 0;
            var gold = 0;

            foreach (var enemy in _currentEncounter.Enemies) {
                experience += enemy.EnemyConfig.Experience;
                gold += enemy.EnemyConfig.Gold;
            }

            _sessionModel.Gold.Value += Mathf.Clamp(gold, 0, Constants.MaxGold - _sessionModel.Gold);

            var leveledUp = false;

            foreach (var member in _sessionModel.PartyMembers) {
                var level = member.Level;

                member.Experience += experience;

                if (member.Level != level) {
                    leveledUp = true;
                    member.Health = member.MaxHealth;
                }
            }

            if (leveledUp) {
                _view.Stats.UpdateContent();
                _audioPlayer.PlayOneShot(_audioConfig.LevelUpSfx.Name);
            }

            var line = new DialogueLine(
                text: $"* YOU WON!\n" +
                      $"* You earned {experience} EXP and {gold} gold.\n" +
                      (leveledUp ? "* Your party has leveled up!" : string.Empty),
                charactersPerSecond: 25,
                soundMode: SoundMode.Repeat,
                sound: _audioConfig.TextSfx
            );

            yield return Routine.WaitForSubroutine(_view.Textbox.DisplayLineRoutine(line, cancellationToken, false, true, false));
        }

        private IEnumerator<Routine> SelectPartyMemberRoutine(HeapContainer<bool> confirmedSelection, HeapContainer<int> selectedId, CancellationToken cancellationToken) {
            _view.Textbox.GridButtons.SetNavigation(GridButtonSelector.Navigation.Vertical);

            _view.Textbox.GridButtons.SetButtonsContent(_sessionModel.PartyMembers.Count, (id, button) => {
                ((TextButton)button).Text = _sessionModel.PartyMembers[id].Name;
            });

            yield return Routine.WaitForSubroutine(_view.Textbox.SelectGridButtonRoutine(
                confirmedSelection: confirmedSelection,
                selectedContentId: selectedId,
                cancellationToken: cancellationToken
            ));
        }

        private IEnumerator<Routine> SelectEnemyRoutine(HeapContainer<bool> confirmedSelection, HeapContainer<int> selectedId, CancellationToken cancellationToken) {
            _view.Textbox.EnemyButtonSelector.SetButtonsContent(_model.Enemies.Count, (id, button) => {
                var enemyModel = _model.Enemies.GetAtOrderId(id);

                ((EncounterEnemyButton)button).Initialize(enemyModel.Name, (float)enemyModel.Health / enemyModel.MaxHealth);
            });
            
            yield return Routine.WaitForSubroutine(_view.Textbox.EnemyButtonSelector.SelectButtonRoutine(
                confirmedSelection: confirmedSelection,
                selectedContentId: selectedId,
                cancellationToken: cancellationToken,
                hideSelfAfterSelection: true
            ));
        }

        private int[] CreateShuffledIdsArray(int length) {
            var shuffledIds = new int[length];

            for (int i = 0; i < shuffledIds.Length; i++) {
                shuffledIds[i] = i;
            }

            ShuffleArray(shuffledIds, shuffledIds.Length - 1);

            return shuffledIds;
        }

        private void ShuffleArray<T>(T[] array, int iterations) {
            for (int i = 0; i < iterations; i++) {
                var a = UnityEngine.Random.Range(0, array.Length);
                var b = UnityEngine.Random.Range(0, array.Length);

                (array[a], array[b]) = (array[b], array[a]);
            }
        }

        private readonly struct PlayerAction {
            public readonly int CharacterId { get; }
            public readonly int MainActionId { get; }
            public readonly int[] SubActionsIds { get; }

            public PlayerAction(int characterId, int mainActionId, int[] subActinonsIds) {
                CharacterId = characterId;
                MainActionId = mainActionId;
                SubActionsIds = subActinonsIds;
            }
        }
    }
}
