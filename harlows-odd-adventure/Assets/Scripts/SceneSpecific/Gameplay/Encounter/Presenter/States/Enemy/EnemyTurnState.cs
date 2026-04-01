using System.Collections.Generic;
using System.Linq;
using System.Threading;
using UnityEngine;
using Violoncello.Routines;
using Zenject;

namespace Violoncello.Harlow.Gameplay.Encounters {
    public class EnemyTurnState {
        private AudioPlayer _audioPlayer;
        private SessionModel _sessionModel;
        private ProjectModel _projectModel;
        private GameOver _gameOver;
        private SaveManager _saveManager;

        private EncounterView _view;
        private EncounterModel _model;

        private EncounterAudioConfig _audioConfig;

        private DevelopmentSettings _developmentSettings;

        private Vector2 lastHitSoulPosition;

        private const int TensionPointsForKilledPlayerPartyMember = 25;

        private List<int> PreActionAlivePartyMembersIds;

        [Inject]
        public EnemyTurnState(
            EncounterView view,
            EncounterModel model,
            EncounterAudioConfig audioConfig,
            AudioPlayer audioPlayer,
            SessionModel sessionModel,
            ProjectModel projectModel,
            GameOver gameOver,
            SaveManager saveManager,
            DevelopmentSettings settings
        ) {
            _view = view;
            _model = model;

            _audioConfig = audioConfig;

            _audioPlayer = audioPlayer;
            _sessionModel = sessionModel;
            _projectModel = projectModel;
            _gameOver = gameOver;
            _saveManager = saveManager;
            _developmentSettings = settings;
        }

        public IEnumerator<Routine> PerformRoutine(EncounterStrategy encounterStrategy, EnemyActions actions, int turn, HeapContainer<EncounterTurnResult> result, CancellationToken cancellationToken) {
            _model.EnemySkillPoints += Random.Range(encounterStrategy.MinEnemySkillPointsPerTurn, encounterStrategy.MaxEnemySkillPointsPerTurn + 1);

            ShowTargettedPartyMembersMarkers(actions.FightActions);

            if (actions.Any() && !_developmentSettings.SkipEnemyTurns) { // Might skip turn completely depending on the status effects
                yield return Routine.WaitForSeconds(0.25f);
                
                yield return Routine.WaitForSubroutine(PerformSkillActionsRoutine(actions.SkillActions, cancellationToken));

                if (!AnyPartyMemberAlive()) {
                    yield return Routine.WaitForSubroutine(ShowGameOverScreenRoutine(Vector2.zero, false, cancellationToken));

                    result.Value = EncounterTurnResult.Defeat;
                    yield break;
                }

                yield return Routine.WaitForSubroutine(PerformFightActionsRoutine(actions.FightActions, cancellationToken));

                if (!AnyPartyMemberAlive()) {
                    yield return Routine.WaitForSubroutine(ShowGameOverScreenRoutine(Vector2.zero, false, cancellationToken));

                    result.Value = EncounterTurnResult.Defeat;
                    yield break;
                }
                
                yield return Routine.WaitForSubroutine(PeformProjectileAttack(actions.FightActions, cancellationToken));

                if (!AnyPartyMemberAlive()) {
                    yield return Routine.WaitForSubroutine(ShowGameOverScreenRoutine(lastHitSoulPosition, true, cancellationToken)); 

                    result.Value = EncounterTurnResult.Defeat;
                    yield break;
                }
            }

            UpdateStatusEffects();
        }

        private IEnumerator<Routine> PerformFightActionsRoutine(List<FightEnemyAction> actions, CancellationToken cancellationToken) {
            for (int i = 0; i < actions.Count; i++) {
                PreActionAlivePartyMembersIds = _model.GetAlivePartyMembersIds();

                var action = actions[i];

                if (cancellationToken.IsCancellationRequested) {
                    yield break;
                }

                var characterModelWrapper = _model.PartyMembers[action.PartyMemberId];
                if (characterModelWrapper.CharacterModel.Health == 0) {
                    characterModelWrapper.IsTargeted = false;

                    characterModelWrapper = _model.PartyMembers.FirstOrDefault(w => w.CharacterModel.Health != 0);

                    characterModelWrapper.IsTargeted = true;

                    UpdateTargetsViews();
                }

                var enemyModel = _model.Enemies.GetAtFixedId(action.EnemyFixedId);
                var enemyView = _view.EnemyViews.GetAtFixedId(action.EnemyFixedId);

                var text = _view.NarrationTextTyper.FormatText($"* {enemyModel.Name} attacks {characterModelWrapper.CharacterModel.Name}!");

                _view.NarrationTextTyper.SetTextImmediately(text);

                _audioPlayer.PlayOneShot(_audioConfig.EnemyChargingUp.Name);

                yield return Routine.WaitForSubroutine(enemyView.ChargeRoutine(cancellationToken));

                yield return Routine.WaitForSeconds(0.5f);

                var damage = CalculateDamage(characterModelWrapper, enemyModel);

                characterModelWrapper.CharacterModel.Damage(damage);

                if (!TryUpdatePartyMembers(actions)) {
                    break;
                }

                _view.BottomInfoPanel.UpdatePartyMembersInformation(updateTargets: _model.PartyMembers.Count > 1);

                if (damage > 0) {
                    _audioPlayer.PlayOneShot(_audioConfig.EnemyDealingDamageSfx.Name);

                    text += characterModelWrapper.CharacterModel.Health > 0
                        ? $"\n* {characterModelWrapper.CharacterModel.Name} takes {damage} damage!"
                        : $"\n* {characterModelWrapper.CharacterModel.Name} is down!";
                }
                else {
                    text += $"\n* And misses!";
                }

                _view.NarrationTextTyper.SetTextImmediately(text);

                yield return Routine.WaitForSeconds(0.75f);

                _view.NarrationTextTyper.Clear();

                yield return Routine.WaitForSeconds(0.15f);
            }
        }

        private IEnumerator<Routine> PerformSkillActionsRoutine(List<SkillEnemyAction> actions, CancellationToken cancellationToken) {
            if (actions.Count == 0) {
                yield break;
            }

            foreach (var action in actions) {
                yield return Routine.WaitForSubroutine(action.SkillStrategy.PerformRoutine(cancellationToken));

                yield return Routine.WaitForSeconds(0.1f);
            }
        }

        private IEnumerator<Routine> PeformProjectileAttack(List<FightEnemyAction> actions, CancellationToken cancellationToken) {
            if (actions.Count == 0) {
                yield break;
            }

            var mostPrioritizedActiveGroup = GetActiveEnemies().Where(e => e.Item.Attacks.HasAttacks)
                                                               .GroupBy(e => e.Item.Priority)
                                                               .OrderByDescending(g => g.First().Item.Priority)
                                                               .FirstOrDefault()
                                                               ?.ToArray();

            if (mostPrioritizedActiveGroup == null) {
                yield break; 
            }

            var enemyModel = mostPrioritizedActiveGroup[Random.Range(0, mostPrioritizedActiveGroup.Length)].Item;
            var attack = enemyModel.Attacks.Pick();

            yield return Routine.WaitForSubroutine(_view.Textbox.TransformRoutine(attack.BoxPosition * 40f, attack.BoxSize * 40f, cancellationToken));

            _view.Textbox.Hide();

            var cts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);

            var onHit = new System.Action<Bullet, Vector2>((bullet, soulPosition) => {
                lastHitSoulPosition = soulPosition;
                
                var partyMembersIds = actions.Select(a => a.PartyMemberId)
                                             .Distinct();

                foreach (var partyMemberId in partyMembersIds) {
                    var greatestProjectileDamage = actions.Where(a => a.PartyMemberId == partyMemberId)
                                                          .Max(a => _model.Enemies.GetAtFixedId(a.EnemyFixedId).ProjectileDamage);

                    var characterModelWrapper = _model.PartyMembers[partyMemberId];
                    var damage = characterModelWrapper.IsDefending
                      ? Mathf.Max(1, Mathf.RoundToInt(greatestProjectileDamage * 0.4f))
                      : greatestProjectileDamage;

                    characterModelWrapper.CharacterModel.Damage(damage);

                    if (!TryUpdatePartyMembers(actions)) {
                        break;
                    }
                }

                _view.BottomInfoPanel.UpdatePartyMembersInformation(updateTargets: _model.PartyMembers.Count > 1);
                
                if (!AnyPartyMemberAlive()) {
                    cts?.Cancel();
                    cts?.Dispose();
                    cts = null;
                }
            });

            yield return Routine.WaitForSubroutine(_view.Dodgebox.PerformProjectileAttackRoutine(attack, onHit, cts.Token));

            if (!AnyPartyMemberAlive()) {
                yield break;
            }

            cts?.Cancel();
            cts?.Dispose();
            cts = null;

            DeselectTargets();

            _view.Textbox.Show();

            yield return Routine.WaitForSubroutine(_view.Textbox.TransformToDefaultRoutine(cancellationToken));
        }

        private IEnumerator<Routine> ShowGameOverScreenRoutine(Vector2 soulPosition, bool soulWorldPosition, CancellationToken cancellationToken) {
            _audioPlayer.StopBackgroundMusic();

            _view.Cover.Show(0f);

            yield return Routine.WaitForSubroutine(_view.SoulExplosion.ShowRoutine(soulPosition, soulWorldPosition));

            yield return Routine.WaitForSubroutine(_gameOver.ShowRoutine(cancellationToken));

            _view.DespawnAllEnemies();

            yield return Routine.WaitForSubroutine(_saveManager.InitializeSessionRoutine(_projectModel.CurrentSaveFileID, false, false));
        }

        private List<DoubleIdCollectionItem<EnemyModel>> GetActiveEnemies() {
            return _model.Enemies.Where(e => !e.Item.StatusEffects.Any(s => s.Config.Effects.HasFlag(Effect.SkipTurn)))
                                 .ToList();
        }

        private void DeselectTargets() {
            foreach (var characterWrapper in _model.PartyMembers) {
                characterWrapper.IsTargeted = false;
            }

            _view.BottomInfoPanel.UpdateTargets();
        }

        private bool AnyPartyMemberAlive() {
            return _model.PartyMembers.Any(w => w.CharacterModel.Health != 0);
        }

        private bool TryUpdatePartyMembers(List<FightEnemyAction> actions) {
            var alivePartyMembersIds = new List<int>();
            var deadPartyMembersIds = new List<int>();

            for (int i = 0; i < _model.PartyMembers.Count; i++) {
                if (_model.PartyMembers[i].CharacterModel.Health == 0) {
                    deadPartyMembersIds.Add(i);
                }
                else {
                    alivePartyMembersIds.Add(i);
                }
            }
            
            if (alivePartyMembersIds.Count == 0) {
                return false;
            }

            if (deadPartyMembersIds.Contains(0)) {
                foreach (var member in _model.PartyMembers) {
                    member.StatusEffects.Remove(Effect.HarlowCover);
                }
            }

            foreach (var id in deadPartyMembersIds) {
                if (!PreActionAlivePartyMembersIds.Contains(id)) {
                    continue;
                }
                
                var deadPartyMemberWrapper = _model.PartyMembers[id];

                _model.TensionPoints += TensionPointsForKilledPlayerPartyMember;
                _view.TensionPointsBar.SetValue(_model.RoundTensionPoints);

                deadPartyMemberWrapper.IsTargeted = false;
                deadPartyMemberWrapper.StatusEffects.Clear();

                var aliveId = alivePartyMembersIds[Random.Range(0, alivePartyMembersIds.Count)];
                var alivePartyMemberWrapper = _model.PartyMembers[aliveId].StatusEffects.HasEffect(Effect.HarlowCover)
                    ? _model.PartyMembers[0] 
                    : _model.PartyMembers[aliveId]; 
                
                foreach (var action in actions) {
                    if (action.PartyMemberId == id) {
                        action.PartyMemberId = aliveId;
                        alivePartyMemberWrapper.IsTargeted = true;
                    }
                }
            }

            return true;
        }

        private void ShowTargettedPartyMembersMarkers(List<FightEnemyAction> actions) {
            foreach (var action in actions) {
                var wrapper = _model.PartyMembers[action.PartyMemberId];
                wrapper.IsTargeted = true;
            }

            UpdateTargetsViews();
        }

        private void UpdateTargetsViews() {
            if (_model.PartyMembers.Count > 1) {
                _view.BottomInfoPanel.UpdateTargets();
            }
        }

        private void UpdateStatusEffects() {
            var isHarlowDead = _model.PartyMembers[0].CharacterModel.Health == 0;

            foreach (var meta in _model.Enemies) {
                meta.Item.StatusEffects.SkipTurn();

                if (isHarlowDead) {
                    meta.Item.StatusEffects.Remove(Effect.HarlowBait);
                }

                _view.EffectIconViews.GetAtOrderId(meta.OrderId)
                                     .Reinitialize(meta.Item.StatusEffects);
            }
        }

        private int CalculateDamage(EncounterModel.CharacterModelWrapper characterModelWrapper, EnemyModel attackingEnemy) {
            var defense = characterModelWrapper.CharacterModel.GetTotalDefense();

            if (characterModelWrapper.IsDefending) {
                defense += Mathf.Max(Mathf.CeilToInt(characterModelWrapper.CharacterModel.Defense * 1.3f), 2);
            }

            if (characterModelWrapper.StatusEffects.HasEffect(Effect.DefenseUp)) {
                defense += Mathf.Max(Mathf.CeilToInt(characterModelWrapper.CharacterModel.Defense * 1.3f), 2);
            }

            if (characterModelWrapper.StatusEffects.HasEffect(Effect.DefenseDown)) {
                defense -= Mathf.Max(Mathf.CeilToInt(characterModelWrapper.CharacterModel.Defense * 1.3f), 2);
            }

            if (characterModelWrapper.CharacterModel.Level < attackingEnemy.Level) {
                defense = Mathf.RoundToInt(defense * 0.15f);
            }

            var isBlind = attackingEnemy.StatusEffects.HasEffect(Effect.Blind);
            var accuracy = isBlind
                ? Random.Range(0.65f, 0.7f)
                : 1f;

            var damage = Random.Range(attackingEnemy.MinAttack, attackingEnemy.MaxAttack + 1);

            return isBlind 
                ? Mathf.RoundToInt(Mathf.Max(damage - defense, 0) * accuracy)
                : Mathf.RoundToInt(Mathf.Max(damage - defense, 1) * accuracy);
        }
    }
}
