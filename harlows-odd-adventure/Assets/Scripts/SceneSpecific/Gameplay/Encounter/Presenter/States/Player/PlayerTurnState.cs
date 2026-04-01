using System.Collections.Generic;
using System.Linq;
using System.Threading;
using UnityEngine;
using Violoncello.Harlow.Global.UI;
using Violoncello.Routines;
using Zenject;

namespace Violoncello.Harlow.Gameplay.Encounters {
    public class PlayerTurnState : System.IDisposable {
        private AudioPlayer _audioPlayer;
        private SessionModel _sessionModel;

        private EncounterView _view;
        private EncounterModel _model;

        private EncounterAudioConfig _audioConfig;

        private EncounterStrategy _encounter;

        private PlayerActions playerActions;
        private InputService input;

        private PlayerActionsSelector _playerActionsSelector;

        private FightPlayerActionStrategy _fightPlayerActionStrategy;
        private SkillPlayerActionStrategy _skillPlayerActionStrategy;
        private ItemPlayerActionStrategy _itemPlayerActionStrategy;
        private DefendPlayerActionStrategy _defendPlayerActionStrategy;

        private static readonly string[] FleePhrases = new string[] {
            "Harlow's out.",
            "The secret technique!",
            "Fuck this shit. I'm out."
        };

        [Inject]
        public PlayerTurnState(
            EncounterView view,
            EncounterModel model,
            EncounterAudioConfig audioConfig,
            AudioPlayer audioPlayer,
            SessionModel sessionModel,

            PlayerActionsSelector playerActionsSelector,
            FightPlayerActionStrategy fightPlayerActionStrategy,
            SkillPlayerActionStrategy skillPlayerActionStrategy,
            ItemPlayerActionStrategy itemPlayerActionStrategy,
            DefendPlayerActionStrategy defendPlayerActionStrategy
        ) {
            input = new();

            _view = view;
            _model = model;

            _audioConfig = audioConfig;

            _audioPlayer = audioPlayer;
            _sessionModel = sessionModel;

            _playerActionsSelector = playerActionsSelector;
            _fightPlayerActionStrategy = fightPlayerActionStrategy;
            _skillPlayerActionStrategy = skillPlayerActionStrategy;
            _itemPlayerActionStrategy = itemPlayerActionStrategy;
            _defendPlayerActionStrategy = defendPlayerActionStrategy;
        }

        public void Dispose() {
            input.Disable();
            input.Dispose();
        }

        public IEnumerator<Routine> PerformRoutine(EncounterStrategy encounter, int turn, HeapContainer<EncounterTurnResult> result, CancellationToken cancellationToken = default) {
            if (turn != 0) {
                ApplyPartyMembersPerTurnEffects();
            }

            _encounter = encounter;

            var actions = new HeapContainer<PlayerActions>();

            yield return Routine.WaitForSubroutine(_playerActionsSelector.SelectPlayerActionRoutine(actions, encounter, turn, cancellationToken));

            playerActions = actions.Value;

            if (actions.Value.AttemptedFleeing) {
                var fleeSucecssed = new HeapContainer<bool>();

                yield return Routine.WaitForSubroutine(PerformFleeAction(fleeSucecssed, cancellationToken));

                if (fleeSucecssed) {
                    result.Value = EncounterTurnResult.Interrupted;
                }

                yield break;
            }

            yield return Routine.WaitForSubroutine(_defendPlayerActionStrategy.PerformRoutine(cancellationToken, playerActions.DefendActions.ToArray()));

            yield return Routine.NextFrame();

            yield return Routine.WaitForSubroutine(_skillPlayerActionStrategy.PerformRoutine(cancellationToken, playerActions.SkillActions.ToArray()));

            yield return Routine.NextFrame();

            yield return Routine.WaitForSubroutine(_itemPlayerActionStrategy.PerformRoutine(cancellationToken, playerActions.ItemActions.ToArray()));

            if (_model.Enemies.Count == 0) {
                result.Value = EncounterTurnResult.Victory;
                yield return Routine.WaitForSubroutine(VictoryRoutine(cancellationToken));

                yield break;
            }

            yield return Routine.WaitForSubroutine(_fightPlayerActionStrategy.PerformRoutine(cancellationToken, playerActions.FightActions.ToArray()));

            if (_model.Enemies.Count == 0) {
                result.Value = EncounterTurnResult.Victory;
                yield return Routine.WaitForSubroutine(VictoryRoutine(cancellationToken));

                yield break;
            }

            result.Value = EncounterTurnResult.InProgress;
        }

        private void ApplyPartyMembersPerTurnEffects() {
            var healed = false;
            var damaged = false;
            var restoredMana = false;
            
            foreach (var wrapper in _model.PartyMembers) {
                var characterModel = wrapper.CharacterModel;

                wrapper.IsDefending = false;
                
                if (characterModel.Health != 0) {
                    wrapper.StatusEffects.SkipTurn();

                    // HEALTH
                    var health = characterModel.Health;

                    if (wrapper.StatusEffects.HasEffect(Effect.HealAura) && !characterModel.HasFullHealth) {
                        characterModel.Heal(Mathf.RoundToInt(characterModel.MaxHealth * 0.1f));
                    }

                    if (wrapper.StatusEffects.HasEffect(Effect.Poisoned)) {
                        characterModel.SafeDamage(Mathf.RoundToInt(characterModel.MaxHealth * 0.15f));
                    }

                    healed |= characterModel.Health > health;
                    damaged |= characterModel.Health < health;

                    // MANA
                    if (characterModel.BoostSlot.TryGetEquipment(out BoostItem boost) && boost.GiveManaPercentageEachTurn > 0 && !characterModel.HasFullMana) {
                        characterModel.RestoreMana(boost.GiveManaPercentageEachTurn);
                        restoredMana = true;
                    }
                }
                else {
                    wrapper.StatusEffects.Clear();
                }
            }

            if (healed) {
                _audioPlayer.PlayOneShot(_audioConfig.HealSfx.Name);
            }
            else if (damaged) {
                _audioPlayer.PlayOneShot(_audioConfig.HurtSfx.Name);
            }
            else if (restoredMana) {
                _audioPlayer.PlayOneShot(_audioConfig.HealSfx.Name);
            }

            _view.BottomInfoPanel.UpdateContent();
        }

        private IEnumerator<Routine> PerformFleeAction(HeapContainer<bool> fleeSuccessed, CancellationToken cancellationToken) {
            fleeSuccessed.Value = _encounter.AllowFlee();

            _model.FleeAttempts++;

            if (fleeSuccessed.Value) {
                _audioPlayer.StopBackgroundMusic();

                _view.NarrationTextTyper.SetTextImmediately($"\n* {FleePhrases[Random.Range(0, FleePhrases.Length)]}");

                _audioPlayer.PlayOneShot(_audioConfig.FleeSfx.Name);

                yield return Routine.WaitForSubroutine(_view.SoulFlee.AnimateRoutine(cancellationToken));
            }
        }

        private IEnumerator<Routine> VictoryRoutine(CancellationToken cancellationToken) {
            Routine.Run(_audioPlayer.FadeOutAndStopBackgroundMusic(0.07f)); // ???

            var enemies = _encounter.GetEnemies();

            var reducedRewards = false;
            var experience = 0;
            var gold = 0;

            foreach (var enemy in enemies) {
                var reduceRewards = enemy.Config.ReduceRewardsConditionRange switch {
                    EnemyConfig.ConditionRange.All => _sessionModel.PartyMembers.All(m => m.Level >= enemy.Config.ReduceRewardsAtLevel),
                    EnemyConfig.ConditionRange.Any => _sessionModel.PartyMembers.Any(m => m.Level >= enemy.Config.ReduceRewardsAtLevel),
                    _ => throw new System.NotImplementedException($"Unahndled case: {enemy.Config.ReduceRewardsConditionRange}"),
                };

                reducedRewards |= reduceRewards;

                experience += reduceRewards
                    ? Random.Range(enemy.Config.MinReducedExperienceReward, enemy.Config.MaxReducedExperienceReward)
                    : Random.Range(enemy.Config.MinExperienceReward, enemy.Config.MaxExperienceReward);

                gold += reduceRewards
                    ? Random.Range(enemy.Config.MinReducedGoldReward, enemy.Config.MaxReducedGoldReward)
                    : Random.Range(enemy.Config.MinGoldReward, enemy.Config.MaxGoldReward);
            }

            if (!reducedRewards) {
                // Bonus gold for fighting multiple enemies
                var enemiesAmountBonus = enemies.Count switch {
                    2 => Mathf.RoundToInt(gold * 0.08f),
                    3 => Mathf.RoundToInt(gold * 0.15f),
                    _ => 0
                };

                // Bonus gold for keeping tension points
                var tensionPointsBonus = Mathf.RoundToInt(gold * ((_model.TensionPoints - (_model.TensionPoints % 10)) * 0.001f));

                gold += enemiesAmountBonus + tensionPointsBonus;
            }
            
            _model.TensionPoints = 0;
            _view.TensionPointsBar.SetValue(0);

            _sessionModel.Gold.Value += gold;
            _sessionModel.Kills.Value += enemies.Count;

            var leveledUp = false;

            foreach (var member in _sessionModel.PartyMembers) {
                var level = member.Level;

                member.Experience = Mathf.Clamp(member.Experience + experience, 0, Constants.MaxExperience);

                if (member.Level != level) {
                    leveledUp = true;
                    member.Health = member.MaxHealth;
                    member.RestoreMana(25);
                }
            }

            var lines = new List<string>() {
                "* YOU WON!\n",
                $"* You got {experience} EXP and {gold} GRM.\n",
            };

            if (leveledUp) {
                if (_sessionModel.PartyMembers.Count == 1) {
                    lines.Add($"* {_sessionModel.PartyMembers[0].Name} has leveled up!\n");
                }
                else {
                    lines.Add("* Your party has leveled up!\n");
                }

                _view.BottomInfoPanel.UpdateContent();
                _audioPlayer.PlayOneShot(_audioConfig.LevelUpSfx.Name);
            }

            if (_encounter.ItemDropTable.TryGetDrop(out Item item)) {
                lines.Add($"* You got a <color=#FFFF00>{item.Name}</color>!\n");

                _sessionModel.AddItem(item, 1);
            }

            var textLinesAmount = Mathf.CeilToInt(lines.Count / 2);

            input.Enable();

            for (int i = 0; i < textLinesAmount; i++) {
                var text = string.Empty;

                for (int j = i * 3; j < Mathf.Min(lines.Count, i * 3 + 3); j++) {
                    text += lines[j];
                }

                var line = new TextLine(
                    text: text,
                    charactersPerSecond: 25,
                    textSfx: _audioConfig.TextSfx
                );

                yield return Routine.WaitForSubroutine(_view.NarrationTextTyper.TypeTextRoutine(line, false, cancellationToken));

                yield return Routine.WaitUntil(input.Player.Z.WasPressedThisFrame);
            }

            input.Disable();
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
