using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using UnityEngine;
using Violoncello.Bluename.Encounters;
using Violoncello.Routines;
using Zenject;

namespace Violoncello.Bluename {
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
        public EncounterPlayerTurnState(EncounterView view, EncounterModel model, EncounterAudioConfig audioConfig, AudioPlayer audioPlayer, SessionModel sessionModel) {
            _view = view;
            _model = model;

            _audioConfig = audioConfig;

            _audioPlayer = audioPlayer;
            _sessionModel = sessionModel;
        }

        public IEnumerator<Routine> PerformRoutine(Encounter encounter, int turn, HeapContainer<bool> finishEncounter, CancellationToken cancellationToken = default) {
            _currentEncounter = encounter;
            _currentTurn = turn;

            var didFlee = new HeapContainer<bool>();

            yield return Routine.WaitForSubroutine(SelectActionsRoutine(didFlee, cancellationToken));

            // Perform Flee

            if (didFlee) {
                var fleeSucecssed = new HeapContainer<bool>();

                yield return Routine.WaitForSubroutine(PerformFleeAction(fleeSucecssed, cancellationToken));
                
                if (fleeSucecssed) {
                    finishEncounter.Value = true;

                    yield break;
                }
            }

            // Perform Item



            // Perform Defend



            // Perform Fight and Skill

            yield return Routine.WaitForSubroutine(PerformFightAndSkill(cancellationToken));

            if (_model.Enemies.Count == 0) {
                finishEncounter.Value = true;
                yield return Routine.WaitForSubroutine(VictoryRoutine(cancellationToken));
            }
        }

        private IEnumerator<Routine> SelectActionsRoutine(HeapContainer<bool> didFlee, CancellationToken cancellationToken) {
            var partyMembersAmount = _sessionModel.PartyMembers.Count;
            playerActions = new();
            
            var mainConfirmedSelection = new HeapContainer<bool>();
            var mainSelectedId = new HeapContainer<int>();

            var mainBlockSelectionCondition = new Func<int, bool>((id) => id switch {
                ItemMainActionId => _sessionModel.FoodItems.Count == 0,
                _ => false,
            });

            CancellationTokenSource displayLineCts = null;

            var currentCharacterOrderId = 0;

            while (currentCharacterOrderId < partyMembersAmount && !cancellationToken.IsCancellationRequested) {
                _view.Stats.SetSelectedCharacter(currentCharacterOrderId);

                displayLineCts ??= CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
                Routine.Run(_view.Textbox.DisplayLineRoutine(new DialogueLine(_currentEncounter.IntroText, 25, SoundMode.Repeat, _audioConfig.TextSfx), displayLineCts.Token, false, false));

                yield return Routine.WaitForSubroutine(_view.MainActionButtonSelector.SelectButtonRoutine(mainConfirmedSelection, mainSelectedId, cancellationToken, blockSelectionCondition: mainBlockSelectionCondition, canBeCancelled: currentCharacterOrderId != 0));

                displayLineCts.Cancel();
                displayLineCts.Dispose();
                displayLineCts = null;

                if (!mainConfirmedSelection) {
                    playerActions.RemoveLast();
                    currentCharacterOrderId--;
                    continue;
                }

                var secondaryConfirmedSelection = new HeapContainer<bool>();
                var secondarySelectedId = new HeapContainer<int>();

                yield return mainSelectedId.Value switch {
                    FightMainActionId   => Routine.WaitForSubroutine(SelectFightActionRoutine(secondaryConfirmedSelection, secondarySelectedId, cancellationToken)),
                    SkillMainActionId   => Routine.WaitForSubroutine(SelectSkillActionRoutine(secondaryConfirmedSelection, secondarySelectedId, currentCharacterOrderId, cancellationToken)),
                    ItemMainActionId    => Routine.WaitForSubroutine(SelectItemActionRoutine(secondaryConfirmedSelection, secondarySelectedId, cancellationToken)),
                    DefendMainActionId  => Routine.WaitForSubroutine(SelectDefendActionRoutine(secondaryConfirmedSelection, secondarySelectedId, cancellationToken)),
                    FleeActionId        => Routine.WaitForSubroutine(SelectFleeActionRoutine(secondaryConfirmedSelection, secondarySelectedId, cancellationToken)),

                    _ => throw new NotImplementedException($"Unhandled case: {mainSelectedId.Value}"),
                };

                if (!secondaryConfirmedSelection) {
                    continue;
                }

                if (mainSelectedId.Value == FleeActionId) {
                    didFlee.Value = true;
                    break;
                }

                var playerAction = new PlayerAction(currentCharacterOrderId, mainSelectedId.Value, secondarySelectedId.Value);
                var linkedListNode = new LinkedListNode<PlayerAction>(playerAction);

                playerActions.AddLast(linkedListNode);

                currentCharacterOrderId++;
            }
        }

        // Select

        private IEnumerator<Routine> SelectFightActionRoutine(HeapContainer<bool> confirmedSelection, HeapContainer<int> selectedId, CancellationToken cancellationToken) {
            _view.Textbox.EnemyButtonSelector.SetButtonsContent(_model.Enemies.Count, (id, button) => {
                var enemyModel = _model.Enemies.GetAtOrderId(id);

                ((EncounterEnemyButton)button).Initialize(enemyModel.Name, (float)enemyModel.Health / enemyModel.MaxHealth);
            });

            _view.Textbox.EnemyButtonSelector.gameObject.SetActive(true);

            yield return Routine.WaitForSubroutine(_view.Textbox.EnemyButtonSelector.SelectButtonRoutine(confirmedSelection, selectedId, cancellationToken));

            _view.Textbox.EnemyButtonSelector.gameObject.SetActive(false);
        }

        private IEnumerator<Routine> SelectSkillActionRoutine(HeapContainer<bool> confirmedSelection, HeapContainer<int> selectedId, int characterId, CancellationToken cancellationToken) {
            var character = _sessionModel.PartyMembers[characterId];

            var onSelectionSwitch = new Action<int, int>((previousId, currentId) => _view.Textbox.BottomDescription.text = character.Skills[currentId].ShortDescription);

            onSelectionSwitch.Invoke(0, 0);

            _view.Textbox.GridButtons.SetNavigation(GridButtonSelector.Navigation.Horizontal);
            _view.Textbox.GridButtons.SetButtonsContent(character.Skills.Length, (id, button) => ((TextButton)button).Text = character.Skills[id].Name);
            var skillConfirmedSelection = new HeapContainer<bool>();

            while (!cancellationToken.IsCancellationRequested) {
                yield return Routine.WaitForSubroutine(_view.Textbox.SelectGridButtonRoutine(skillConfirmedSelection, selectedId, cancellationToken, onSelectionSwitch));

                if (!skillConfirmedSelection) {
                    confirmedSelection.Value = false;
                    break;
                }

                var skillTargetConfirmedSelection = new HeapContainer<bool>();

                yield return Routine.WaitForSubroutine(character.Skills[selectedId.Value].SelectTargetRoutine(skillTargetConfirmedSelection));

                if (skillTargetConfirmedSelection) {
                    confirmedSelection.Value = true;
                    break;
                }

                yield return Routine.NextFrame();
            }
        }

        private IEnumerator<Routine> SelectItemActionRoutine(HeapContainer<bool> confirmedSelection, HeapContainer<int> selectedId, CancellationToken cancellationToken) {
            var items = _sessionModel.FoodItems.Clone();

            foreach (var action in playerActions) {
                if (action.MainActionId == ItemMainActionId) {
                    items.RemoveAt(action.SecondaryActionId, 1);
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

            _view.Textbox.BottomDescription.gameObject.SetActive(true);

            yield return Routine.WaitForSubroutine(_view.Textbox.SelectGridButtonRoutine(confirmedSelection, selectedId, cancellationToken, onSelectionSwitch));

            _view.Textbox.BottomDescription.gameObject.SetActive(false);
        }

        private IEnumerator<Routine> SelectDefendActionRoutine(HeapContainer<bool> confirmedSelection, HeapContainer<int> selectedId, CancellationToken cancellationToken) {
            _view.Textbox.GridButtons.SetNavigation(GridButtonSelector.Navigation.Vertical);

            _view.Textbox.GridButtons.SetButtonsContent(_sessionModel.PartyMembers.Count, (id, button) => {
                ((TextButton)button).Text = _sessionModel.PartyMembers[id].Name;
            });

            yield return Routine.WaitForSubroutine(_view.Textbox.SelectGridButtonRoutine(confirmedSelection, selectedId, cancellationToken));
        }

        private IEnumerator<Routine> SelectFleeActionRoutine(HeapContainer<bool> confirmedSelection, HeapContainer<int> selectedId, CancellationToken cancellationToken) {
            _view.Textbox.GridButtons.SetNavigation(GridButtonSelector.Navigation.Horizontal);

            _view.Textbox.GridButtons.SetButtonsContent(1, (id, button) => {
                ((TextButton)button).Text = "Flee";
            });

            _view.Textbox.BottomDescription.text = "(All your turns will be skipped)";

            _view.Textbox.BottomDescription.gameObject.SetActive(true);

            yield return Routine.WaitForSubroutine(_view.Textbox.SelectGridButtonRoutine(confirmedSelection, selectedId, cancellationToken));

            _view.Textbox.BottomDescription.gameObject.SetActive(false);
        }

        // Perform

        private IEnumerator<Routine> PerformFightAndSkill(CancellationToken cancellationToken) {
            var fightActions = playerActions.Where(a => a.MainActionId == FightMainActionId).ToArray();
            var skillActions = playerActions.Where(a => a.MainActionId == SkillMainActionId).ToArray();

            if (fightActions.Length == 0 && skillActions.Length == 0) {
                yield break;
            }

            _view.ReticleTarget.Show();
            _view.ReticleTarget.ResetBackground();

            var awaiters = new RoutineAwaiter[fightActions.Length];

            var shuffledIds = CreateShuffledIdsArray(fightActions.Length);

            for (int i = 0; i < fightActions.Length; i++) {
                var id = shuffledIds[i];

                (ReticleType reticleType, ReticleSize reticleSize) = fightActions.Length switch {
                    1 => (ReticleType.Middle, ReticleSize.Full),
                    2 => (id == 0 ? ReticleType.Top : ReticleType.Bottom, ReticleSize.Half),
                    3 => ((ReticleType)id, ReticleSize.Third),
                    _ => throw new NotImplementedException($"Unhandled case: {fightActions.Length}")
                };

                var spawnSide = UnityEngine.Random.Range(0, 2) == 0
                    ? ReticleSpawnSide.Left
                    : ReticleSpawnSide.Right;

                var characterModel = _sessionModel.PartyMembers[fightActions[id].CharacterId];

                awaiters[i] = Routine.Run(HitEnemyRoutine(id, characterModel, fightActions[id].SecondaryActionId, reticleType, reticleSize, spawnSide, cancellationToken));

                yield return Routine.WaitForSeconds(UnityEngine.Random.Range(0.25f, 0.5f));
            }

            yield return Routine.WaitForAll(awaiters);

            yield return Routine.WaitForSeconds(0.5f);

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
            
            yield return Routine.WaitForSeconds(0.75f);

            _view.DespawnAllDamageDisplays();

            yield return Routine.WaitForSubroutine(_view.ReticleTarget.ShirnkBackgroundRoutine(cancellationToken));

            _view.ReticleTarget.Hide();
        }

        private IEnumerator<Routine> PerformFleeAction(HeapContainer<bool> fleeSuccessed, CancellationToken cancellationToken) {
            fleeSuccessed.Value = true;

            _audioPlayer.PlayOneShot(_audioConfig.FleeSfx.Name);

            yield return Routine.WaitForSeconds(0.5f);
        }

        private IEnumerator<Routine> HitEnemyRoutine(int actionId, CharacterModel characterModel, int enemyOrderId, ReticleType reticleType, ReticleSize reticleSize, ReticleSpawnSide spawnSide, CancellationToken cancellationToken) {
            var accuracy = new HeapContainer<float>();

            yield return Routine.WaitForSubroutine(_view.ReticleTarget.HitRoutine(accuracy, reticleType, reticleSize, spawnSide, characterModel.AssociatedColor, cancellationToken));

            _view.SpawnSlashOnEnemyOrderId(actionId, enemyOrderId, characterModel.AssociatedColor);

            _audioPlayer.PlayOneShot(_audioConfig.SlashSfx.Name);

            yield return Routine.WaitForSubroutine(_view.SlashAnimateAndDespawnRoutine(actionId));

            const int damageBonus = 10;

            var enemyModel = _model.Enemies.GetAtOrderId(enemyOrderId);

            var damage = Mathf.RoundToInt(((characterModel.GetTotalAttack() + damageBonus) * accuracy.Value) - enemyModel.Defense);
            if (damage < 0) {
                damage = 0;
            }

            enemyModel.Health = Mathf.Max(enemyModel.Health - damage, 0);

            var targetFilling = (float)enemyModel.Health / enemyModel.MaxHealth;

            if (!_view.DamageViews.ContainsFixedId(enemyOrderId)) {
                _view.SpawnDamageDisplayOnEnemyOrderId(enemyOrderId, enemyOrderId);
            }

            if (accuracy.Value == 0) {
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

        private IEnumerator<Routine> VictoryRoutine(CancellationToken cancellationToken) {
            _audioPlayer.StopBackgroundMusic();

            var experience = 0;
            var gold = 0;

            foreach (var enemy in _currentEncounter.Enemies) {
                experience += enemy.EnemyConfig.Experience;
                gold += enemy.EnemyConfig.Gold;
            }

            _sessionModel.Gold += gold;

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
            public readonly int SecondaryActionId { get; }

            public PlayerAction(int characterId, int mainActionId, int secondaryActionId) {
                CharacterId = characterId;
                MainActionId = mainActionId;
                SecondaryActionId = secondaryActionId;
            }
        }
    }
}
