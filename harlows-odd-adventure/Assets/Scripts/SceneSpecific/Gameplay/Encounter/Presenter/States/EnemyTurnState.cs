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
        private GameOver _gameOver;
        private SaveManager _saveManager;

        private EncounterView _view;
        private EncounterModel _model;

        private EncounterAudioConfig _audioConfig;

        private DevelopmentSettings _developmentSettings;

        private Vector2 lastHitSoulPosition;

        private EncounterStrategy _encounter;

        private const int TensionPointsForKilledPlayerPartyMember = 50;

        [Inject]
        public EnemyTurnState(
            EncounterView view,
            EncounterModel model,
            EncounterAudioConfig audioConfig,
            AudioPlayer audioPlayer,
            SessionModel sessionModel,
            GameOver gameOver,
            SaveManager saveManager,
            DevelopmentSettings settings
        ) {
            _view = view;
            _model = model;

            _audioConfig = audioConfig;

            _audioPlayer = audioPlayer;
            _sessionModel = sessionModel;
            _gameOver = gameOver;
            _saveManager = saveManager;
            _developmentSettings = settings;
        }

        public IEnumerator<Routine> PerformRoutine(EncounterStrategy encounter, int turn, HeapContainer<EncounterTurnResult> result, CancellationToken cancellationToken) {
            _encounter = encounter;

            var targets = SelectTargets();

            if (targets.Count > 0 && !_developmentSettings.SkipEnemyTurns) { // Might skip turn completely depending on the status effects
                yield return Routine.WaitForSeconds(0.25f);

                yield return Routine.WaitForSubroutine(DealGuaranteedDamageRoutine(targets, cancellationToken));

                if (!AnyPartyMemberAlive()) {
                    yield return Routine.WaitForSubroutine(ShowGameOverScreenRoutine(Vector2.zero, false, cancellationToken));

                    result.Value = EncounterTurnResult.Defeat;
                    yield break;
                }

                yield return Routine.WaitForSubroutine(PeformProjectileAttack(targets, cancellationToken));

                if (!AnyPartyMemberAlive()) {
                    yield return Routine.WaitForSubroutine(ShowGameOverScreenRoutine(lastHitSoulPosition, true, cancellationToken)); 

                    result.Value = EncounterTurnResult.Defeat;
                    yield break;
                }
            }

            UpdateStatusEffects();
        }

        private void UpdateStatusEffects() {
            var harlow = _model.PartyMembers.FirstOrDefault().Item;
            var isHarlowDead = harlow == null || harlow.CharacterModel.Health == 0;

            foreach (var meta in _model.Enemies) {
                meta.Item.StatusEffects.SkipTurn();

                if (isHarlowDead) {
                    meta.Item.StatusEffects.Remove(Effect.HarlowBait);
                }

                _view.EffectIconViews.GetAtOrderId(meta.OrderId)
                                     .Reinitialize(meta.Item.StatusEffects);
            }
        }

        private List<EnemyIdCharacterIdPair> SelectTargets() {
            var aliveCharacters = _model.PartyMembers.Where(c => c.Item.CharacterModel.Health > 0)
                                                     .Select(c => c.FixedId)
                                                     .ToArray();

            var enabledEnemies = GetActiveEnemies().Select(e => e.FixedId)
                                                   .ToArray();

            var pairs = new List<EnemyIdCharacterIdPair>();

            foreach (var enemyFixedId in enabledEnemies) {
                var enemyModel = _model.Enemies.GetAtFixedId(enemyFixedId);

                var characterFixedId = enemyModel.StatusEffects.HasEffect(Effect.HarlowBait)
                    ? 0
                    : aliveCharacters[Random.Range(0, aliveCharacters.Length)];

                if (_model.PartyMembers.GetAtFixedId(characterFixedId).StatusEffects.HasEffect(Effect.HarlowCover)) {
                    characterFixedId = 0;
                }

                if (_sessionModel.PartyMembers.Count > 1) {
                    _model.PartyMembers.GetAtFixedId(characterFixedId).IsTargeted = true;
                }

                pairs.Add(new(enemyFixedId, characterFixedId));
            }
            
            _view.Stats.UpdateTargets();

            return pairs;
        }

        private IEnumerator<Routine> DealGuaranteedDamageRoutine(List<EnemyIdCharacterIdPair> targets, CancellationToken cancellationToken) {
            for (int i = targets.Count - 1; i >= 0; i--) {
                var target = targets[i];

                if (cancellationToken.IsCancellationRequested) {
                    yield break;
                }

                var characterModelWrapper = _model.PartyMembers.GetAtFixedId(target.CharacterFixedId);
                if (characterModelWrapper.CharacterModel.Health == 0) {
                    characterModelWrapper.IsTargeted = false;

                    characterModelWrapper = _model.PartyMembers.FirstOrDefault(c => c.Item.CharacterModel.Health != 0).Item;

                    characterModelWrapper.IsTargeted = true;

                    _view.Stats.UpdateTargets();
                }

                var enemyModel = _model.Enemies.GetAtFixedId(target.EnemyFixedId);
                var enemyView = _view.EnemyViews.GetAtFixedId(target.EnemyFixedId);

                var text = _view.NarrationTextTyper.FormatText($"* {enemyModel.Name} attacks {characterModelWrapper.CharacterModel.Name}!");

                _view.NarrationTextTyper.SetTextImmediately(text);

                _audioPlayer.PlayOneShot(_audioConfig.EnemyChargingUp.Name);

                yield return Routine.WaitForSubroutine(enemyView.ChargeRoutine(cancellationToken));

                yield return Routine.WaitForSeconds(0.5f);

                var damage = CalculateDamage(characterModelWrapper, enemyModel);

                characterModelWrapper.CharacterModel.Damage(damage);

                if (characterModelWrapper.CharacterModel.Health == 0) {
                    _model.TensionPoints += TensionPointsForKilledPlayerPartyMember;
                    _view.TensionPointsBar.SetValue(_model.TensionPoints);

                    characterModelWrapper.IsTargeted = false;

                    characterModelWrapper.StatusEffects.Clear();

                    if (target.CharacterFixedId == 0) { // if Harlow is down - remove Harlow Cover effect
                        foreach (var member in _model.PartyMembers) {
                            member.Item.StatusEffects.Remove(Effect.HarlowCover);
                        }
                    }

                    var aliveCharacters = _model.PartyMembers.Where(c => c.Item.CharacterModel.Health != 0)
                                                             .ToDoubleIdCollection();

                    if (aliveCharacters.Count == 0) {
                        break;
                    }

                    var newTargetId = Random.Range(0, aliveCharacters.Count);
                    var newTarget = aliveCharacters.GetAtOrderId(newTargetId).StatusEffects.HasEffect(Effect.HarlowCover)
                        ? aliveCharacters.GetAtFixedId(0)
                        : aliveCharacters.GetAtOrderId(newTargetId);

                    newTarget.IsTargeted = true;

                    targets.Add(new(targets[i].EnemyFixedId, aliveCharacters.GetAtOrderIdWithMeta(newTargetId).FixedId));

                    targets.RemoveAt(i);
                }

                _view.Stats.UpdateContent();
                _view.Stats.UpdateTargets();

                if (AnyPartyMemberAlive()) {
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
                }
                else {
                    break;
                }

                yield return Routine.WaitForSeconds(0.75f);

                _view.NarrationTextTyper.Clear();

                yield return Routine.WaitForSeconds(0.15f);
            }
        }

        private int CalculateDamage(EncounterModel.CharacterModelWrapper characterModelWrapper, EnemyModel attackingEnemy) {
            var defense = characterModelWrapper.CharacterModel.GetTotalDefense();

            if (characterModelWrapper.IsDefending) {
                defense += Mathf.CeilToInt(Mathf.Min(1, characterModelWrapper.CharacterModel.Defense) * 1.3f);
            }

            if (characterModelWrapper.StatusEffects.HasEffect(Effect.DefenseUp)) {
                defense += Mathf.CeilToInt(Mathf.Min(1, characterModelWrapper.CharacterModel.Defense) * 1.3f);
            }

            if (characterModelWrapper.StatusEffects.HasEffect(Effect.DefenseDown)) {
                defense -= Mathf.CeilToInt(Mathf.Min(1, characterModelWrapper.CharacterModel.Defense) * 1.3f);
            }

            if (characterModelWrapper.CharacterModel.Level < attackingEnemy.Level) {
                defense = Mathf.RoundToInt(defense * 0.33f);
            }

            var isBlind = attackingEnemy.StatusEffects.HasEffect(Effect.Blind);
            var accuracy = isBlind
                ? Random.Range(0f, 0.7f)
                : 1f;

            var damage = Mathf.RoundToInt(Random.Range(attackingEnemy.MinAttack, attackingEnemy.MaxAttack + 1) * accuracy);

            return isBlind // If they're blinded - they might miss
                ? Mathf.Max(damage - defense, 0)
                : Mathf.Max(damage - defense, 1);
        }

        private IEnumerator<Routine> PeformProjectileAttack(List<EnemyIdCharacterIdPair> targets, CancellationToken cancellationToken) {
            var mostPrioritizedGroup = GetActiveEnemies().Where(e => e.Item.Attacks.HasAttacks)
                                                         .GroupBy(e => e.Item.Priority)
                                                         .OrderByDescending(g => g.First().Item.Priority)
                                                         .FirstOrDefault()
                                                         ?.ToArray();

            if (mostPrioritizedGroup == null) { // No active enemies that have attacks
                yield break; 
            }

            var enemyModel = mostPrioritizedGroup[UnityEngine.Random.Range(0, mostPrioritizedGroup.Length)].Item;
            var attack = enemyModel.Attacks.Pick();

            yield return Routine.WaitForSubroutine(_view.Textbox.TransformRoutine(attack.BoxPosition * 40f, attack.BoxSize * 40f, cancellationToken));

            _view.Textbox.Hide();

            var cts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);

            var onHit = new System.Action<Bullet, Vector2>((bullet, soulPosition) => {
                lastHitSoulPosition = soulPosition;

                for (int i = targets.Count - 1; i >= 0; i--) {
                    var characterModelWrapper = _model.PartyMembers.GetAtFixedId(targets[i].CharacterFixedId);
                    var enemy = _model.Enemies.GetAtFixedId(targets[i].EnemyFixedId);
                    var damage = characterModelWrapper.IsDefending
                        ? Mathf.Max(1, Mathf.RoundToInt(enemy.ProjectileDamage * 0.4f))
                        : enemy.ProjectileDamage;

                    characterModelWrapper.CharacterModel.Damage(damage);

                    if (characterModelWrapper.CharacterModel.Health == 0) {
                        _model.TensionPoints += TensionPointsForKilledPlayerPartyMember;
                        _view.TensionPointsBar.SetValue(_model.TensionPoints);

                        characterModelWrapper.IsTargeted = false;

                        characterModelWrapper.StatusEffects.Clear();

                        if (targets[i].CharacterFixedId == 0) { // if Harlow is down - remove Harlow Cover effect
                            foreach (var member in _model.PartyMembers) {
                                member.Item.StatusEffects.Remove(Effect.HarlowCover);
                            }
                        }

                        var aliveCharacters = _model.PartyMembers.Where(c => c.Item.CharacterModel.Health != 0)
                                                                 .ToDoubleIdCollection();

                        if (aliveCharacters.Count == 0) {
                            break;
                        }

                        var newTargetId = Random.Range(0, aliveCharacters.Count);
                        var newTarget = aliveCharacters.GetAtOrderId(newTargetId).StatusEffects.HasEffect(Effect.HarlowCover)
                            ? aliveCharacters.GetAtFixedId(0)
                            : aliveCharacters.GetAtOrderId(newTargetId);

                        newTarget.IsTargeted = true;

                        targets.Add(new(targets[i].EnemyFixedId, aliveCharacters.GetAtOrderIdWithMeta(newTargetId).FixedId));

                        targets.RemoveAt(i);
                    }
                }

                _view.Stats.UpdateContent();
                _view.Stats.UpdateTargets();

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

            yield return Routine.WaitForSubroutine(_saveManager.ReinitializeSession());
        }

        private List<DoubleIdCollectionItem<EnemyModel>> GetActiveEnemies() {
            return _model.Enemies.Where(e => !e.Item.StatusEffects.Any(s => s.Config.Effects.HasFlag(Effect.SkipTurn)))
                                 .ToList();
        }

        private void DeselectTargets() {
            foreach (var characterWrapperMeta in _model.PartyMembers) {
                characterWrapperMeta.Item.IsTargeted = false;
            }

            _view.Stats.UpdateTargets();
        }

        private bool AnyPartyMemberAlive() {
            return _sessionModel.PartyMembers.Any(c => c.Health != 0);
        }

        private readonly struct EnemyIdCharacterIdPair {
            public readonly int EnemyFixedId { get; }
            public readonly int CharacterFixedId { get; }

            public EnemyIdCharacterIdPair(int enemyId, int characterId) {
                EnemyFixedId = enemyId;
                CharacterFixedId = characterId;
            }
        }
    }
}
