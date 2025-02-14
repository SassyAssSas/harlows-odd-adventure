using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using UnityEngine;
using Violoncello.Bluename.Saves;
using Violoncello.Routines;
using Zenject;
using static UnityEngine.EventSystems.EventTrigger;

namespace Violoncello.Bluename.Encounters {
    public class EncounterPresenter : MonoBehaviour {
        [SerializeField]
        private Camera _camera;
        
        [SerializeField]
        private DodgeBox _dodgebox;

        [SerializeField]
        private GameOver _gameOver;

        [Header("Button Selectors")]
        [SerializeField]
        private ListButtonSelector _actionButtonSelector;        

        [Header("Sounds")]
        [SerializeField]
        private SoundConfig _textSfx;

        [SerializeField]
        private SoundConfig _enemyDamageSfx;

        [SerializeField]
        private SoundConfig _enemyHitSfx;

        [SerializeField]
        private SoundConfig _slashSfx;

        [SerializeField]
        private SoundConfig _levelUpSfx;

        [SerializeField]
        private SoundConfig _hitBlockedSfx;

        [SerializeField]
        private SoundConfig[] _deathScreams;

        private InputService input;

        private AudioPlayer _audioPlayer;
        private SessionModel _sessionModel;
        private SaveManager _saveManager;

        private EncounterView _view;
        private EncounterModel _model;

        [Inject]
        private void Construct(EncounterView view, EncounterModel model, AudioPlayer audioPlayer, SessionModel sessionModel, SaveManager saveManager) {
            _view = view;
            _model = model;

            _audioPlayer = audioPlayer;
            _sessionModel = sessionModel;
            _saveManager = saveManager;
        }

        private void Awake() {
            input = new();
        }

        private void OnDestroy() {
            input.Disable();
            input.Dispose();
        }

        public IEnumerator<Routine> RunEncounterRoutine(Encounter encounter, CancellationToken cancellationToken) {
            var previousCamera = Camera.current;
            _camera.enabled = true;
            Camera.SetupCurrent(_camera);

            _view.Background.sprite = encounter.Background;
            _view.Stats.UpdateContent();

            _view.Cover.Hide(0.5f);

            _audioPlayer.Play(encounter.Music.Name);

            var battleResult = new HeapContainer<BattleResult>()
;
            yield return Routine.WaitForSubroutine(BattleRoutine(encounter, battleResult, cancellationToken));

            _audioPlayer.Stop(encounter.Music.Name);

            switch (battleResult.Value) {
                case BattleResult.Won:
                    var experience = 0;
                    var gold = 0;

                    foreach (var enemy in encounter.Enemies) {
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
                        _audioPlayer.PlayOneShot(_levelUpSfx.Name);
                    }

                    var line = new DialogueLine(
                        text: $"* YOU WON!\n" +
                              $"* You earned {experience} EXP and {gold} gold.\n" +
                              (leveledUp ? "* Your party has leveled up!" : string.Empty),
                        charactersPerSecond: 25,
                        soundMode: SoundMode.Repeat,
                        sound: _textSfx
                    );

                    yield return Routine.WaitForSubroutine(_view.Textbox.DisplayLineRoutine(line, cancellationToken, false, true, false));

                    yield return Routine.WaitForSubroutine(_view.Cover.ShowRoutine(0.5f));
                    yield return Routine.WaitForSeconds(0.2f);

                    _view.DespawnAllEnemies();
                    break;
                case BattleResult.Died:
                    _view.Cover.Show(0f);

                    yield return Routine.WaitForSubroutine(_view.SoulExplosion.ShowRoutine());

                    yield return Routine.WaitForSubroutine(_gameOver.ShowRoutine(cancellationToken));

                    _view.DespawnAllEnemies();

                    yield return Routine.WaitForSubroutine(_saveManager.ReinitializeSession());
                    break;
                case BattleResult.Fled:
                    yield return Routine.WaitForSubroutine(_view.Cover.ShowRoutine(0.5f));
                    yield return Routine.WaitForSeconds(0.2f);

                    _view.DespawnAllEnemies();
                    break;
            }

            Camera.SetupCurrent(previousCamera);
            _camera.enabled = false;
        }

        private IEnumerator<Routine> BattleRoutine(Encounter encounter, HeapContainer<BattleResult> battleResult, CancellationToken cancellationToken) {
            _model.Clear();

            for (int i = 0; i < encounter.Enemies.Length; i++) {
                var enemy = encounter.Enemies[i];

                _view.SpawnEnemy(i, enemy.Position, enemy.EnemyConfig.Sprite);
                _model.Enemies.Add(i, new(enemy.EnemyConfig));
            }

            var didFlee = new HeapContainer<bool>();
            var didPartyDie = new HeapContainer<bool>();

            while (!cancellationToken.IsCancellationRequested) {
                yield return Routine.WaitForSubroutine(PlayerTurnRoutine(didFlee, encounter, cancellationToken));            

                if (didFlee) {
                    battleResult.Value = BattleResult.Fled;
                    yield break;
                }

                if (_model.Enemies.Count == 0) {
                    battleResult.Value = BattleResult.Won;
                    yield break;
                }

                yield return Routine.WaitForSubroutine(EnemyTurnRoutine(didPartyDie, encounter, cancellationToken));

                if (didPartyDie) {
                    battleResult.Value = BattleResult.Died;
                    yield break;
                }

                yield return Routine.NextFrame();
            }
        }

        private IEnumerator<Routine> EnemyTurnRoutine(HeapContainer<bool> didPartyDie, Encounter encounter, CancellationToken cancellationToken) {
            var selectedCharacters = new Dictionary<CharacterModel, List<int>>();
            var aliveCharacters = _sessionModel.PartyMembers.Where(c => c.Health > 0).ToList();

            foreach (var pair in _model.Enemies) {
                var characterId = UnityEngine.Random.Range(0, aliveCharacters.Count);
                var character = aliveCharacters[characterId];

                if (selectedCharacters.TryGetValue(character, out List<int> list)) {
                    list.Add(pair.FixedId);
                }
                else {
                    selectedCharacters.Add(character, new() { pair.FixedId });
                }
            }

            foreach (var pair in selectedCharacters) {
                var character = pair.Key;
                var attackers = pair.Value;

                foreach (var enemyFixedId in attackers) {
                    var enemyModel = _model.Enemies.GetAtFixedId(enemyFixedId);

                    var damage = UnityEngine.Random.Range(enemyModel.MinAttack, enemyModel.MaxAttack + 1);

                    damage = Mathf.Max(damage - character.GetTotalDefense(), 1);

                    character.Health = Mathf.Max(character.Health - damage, 0);
                }
            }

            _view.Stats.UpdateContent();
            _audioPlayer.PlayOneShot(_enemyHitSfx.Name);

            if (!aliveCharacters.Any(c => c.Health != 0)) {
                didPartyDie.Value = true;
                yield break;
            }

            var firstEnemy = _model.Enemies.GetAtOrderId(0); // TEMP

            var attackStrategyId = UnityEngine.Random.Range(0, firstEnemy.Config.Attacks.Length);
            var attackStrategy = firstEnemy.Config.Attacks[attackStrategyId];

            yield return Routine.WaitForSubroutine(PeformProjectileAttack(attackStrategy, cancellationToken));
        }

        private IEnumerator<Routine> PlayerTurnRoutine(HeapContainer<bool> didFlee, Encounter encounter, CancellationToken cancellationToken) {
            var charactersSelectedAction = 0;

            var actionButtonBlockSelectionCondition = new Func<int, bool>((id) => {
                if (id == 2) { // ITEM
                    return _sessionModel.FoodItems.Count == 0;
                }

                return false;
            });

            var actionButtonConfirmedSelection = new HeapContainer<bool>();
            var actionButtonSelectedId = new HeapContainer<int>();

            CancellationTokenSource displayLineCts = null;

            var selectedCharacterActions = new CharacterAction[_sessionModel.PartyMembers.Count];

            while (!cancellationToken.IsCancellationRequested && charactersSelectedAction < _sessionModel.PartyMembers.Count) {
                selectedCharacterActions[charactersSelectedAction] = null;

                _view.Stats.SetSelectedCharacter(charactersSelectedAction);

                displayLineCts ??= CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);

                Routine.Run(_view.Textbox.DisplayLineRoutine(new DialogueLine(encounter.IntroText, 25, SoundMode.Repeat, _textSfx), displayLineCts.Token, false, false));

                yield return Routine.WaitForSubroutine(_actionButtonSelector.SelectButtonRoutine(actionButtonConfirmedSelection, actionButtonSelectedId, cancellationToken, blockSelectionCondition: actionButtonBlockSelectionCondition, canBeCancelled: charactersSelectedAction != 0));

                displayLineCts.Cancel();
                displayLineCts.Dispose();
                displayLineCts = null;

                if (!actionButtonConfirmedSelection) {
                    charactersSelectedAction--;
                    continue;
                }

                var speficicActionSelectedId = new HeapContainer<int>();
                var specificActionConfirmedSelection = new HeapContainer<bool>();
                
                switch (actionButtonSelectedId.Value) {
                    case 0:
                        yield return Routine.WaitForSubroutine(SelectFightActionRoutine(specificActionConfirmedSelection, speficicActionSelectedId, cancellationToken));
                        break;
                    case 1:
                        var character = _sessionModel.PartyMembers[charactersSelectedAction];

                        yield return Routine.WaitForSubroutine(SelectSkillActionRoutine(specificActionConfirmedSelection, speficicActionSelectedId, character, cancellationToken));
                        break;
                    case 2:
                        var itemsActions = selectedCharacterActions.Where(a => a != null && a.MainId == 2)
                                                           .Select(a => a.SpecificId)
                                                           .ToList();

                        yield return Routine.WaitForSubroutine(SelectItemActionRoutine(specificActionConfirmedSelection, speficicActionSelectedId, itemsActions, cancellationToken));
                        break;
                    case 3:
                        yield return Routine.WaitForSubroutine(SelectDefendActionRoutine(specificActionConfirmedSelection, speficicActionSelectedId, cancellationToken));
                        break;
                    case 4:
                        yield return Routine.WaitForSubroutine(SelectFleeActionRoutine(specificActionConfirmedSelection, speficicActionSelectedId, cancellationToken));

                        if (specificActionConfirmedSelection) {
                            didFlee.Value = true;
                            yield break;
                        }

                        break;
                    default:
                        throw new NotImplementedException($"Unhandled action button id: {actionButtonSelectedId.Value}");
                }

                if (!specificActionConfirmedSelection) {
                    continue;
                }

                selectedCharacterActions[charactersSelectedAction] = new(_sessionModel.PartyMembers[charactersSelectedAction], actionButtonSelectedId.Value, speficicActionSelectedId.Value);

                charactersSelectedAction++;

                yield return Routine.NextFrame();
            }

            _view.Stats.SetSelectedCharacter(0);

            var grouped = selectedCharacterActions.GroupBy(a => a.MainId);

            var awaiters = new List<RoutineAwaiter>();

            foreach (var group in grouped) {
                var awaiter = group.Key switch {
                    0 => Routine.Run(PerformFightActionRoutine(group.ToArray(), cancellationToken)),
                    1 => Routine.Run(PerformSkillActionRoutine(group.ToArray(), cancellationToken)),
                    2 => Routine.Run(PerformItemActionRoutine(group.ToArray(), cancellationToken)),
                    3 => Routine.Run(PerformDefendActionRoutine(group.ToArray(), cancellationToken)),
                    4 => Routine.Run(PerformFleeActionRoutine(group.ToArray(), cancellationToken)),
                    _ => throw new NotImplementedException($"Unhandled action button id: {actionButtonSelectedId.Value}")
                };

                awaiters.Add(awaiter);
            }

            yield return Routine.WaitForAll(awaiters.ToArray());
        }

        private IEnumerator<Routine> PeformProjectileAttack(AttackStrategy attack, CancellationToken cancellationToken) {
            yield return Routine.WaitForSubroutine(_view.Textbox.ChangeSizeRoutine(attack.BoxSize * 40f, cancellationToken));

            _view.Textbox.Hide();

            var onHit = new Action<Bullet>((bullet) => {
                
            });

            yield return Routine.WaitForSubroutine(_dodgebox.PerformProjectileAttack(attack, onHit, cancellationToken));

            _view.Textbox.Show();

            yield return Routine.WaitForSubroutine(_view.Textbox.ChangeSizeRoutine(new Vector2(578f, 140f), cancellationToken));
        }

        private IEnumerator<Routine> PerformFightActionRoutine(CharacterAction[] actions, CancellationToken cancellationToken) {
            _view.Textbox.EncounterTarget.Show();
            _view.Textbox.EncounterTarget.ResetBackground();

            var awaiters = new RoutineAwaiter[actions.Length];

            var shuffledIds = CreateShuffledIdsArray(actions.Length);

            for (int i = 0; i < actions.Length; i++) {
                var id = shuffledIds[i];

                (ReticleType reticleType, ReticleSize reticleSize) = actions.Length switch {
                    1 => (ReticleType.Middle, ReticleSize.Full),
                    2 => (id == 0 ? ReticleType.Top : ReticleType.Bottom, ReticleSize.Half),
                    3 => ((ReticleType)id, ReticleSize.Third),
                    _ => throw new NotImplementedException($"Unhandled case: {actions.Length}")
                };

                var spawnSide = UnityEngine.Random.Range(0, 2) == 0
                    ? ReticleSpawnSide.Left
                    : ReticleSpawnSide.Right;

                awaiters[i] = Routine.Run(HitEnemyRoutine(id, actions[id].CharacterModel, actions[id].SpecificId, reticleType, reticleSize, spawnSide, actions[id].CharacterModel.AssociatedColor, cancellationToken));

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

            if (enemiesToRemoveFixedIds.Count != 0 && _deathScreams.Length != 0) {
                var screamId = UnityEngine.Random.Range(0, _deathScreams.Length);

                _audioPlayer.PlayOneShot(_deathScreams[screamId].Name);
            }

            yield return Routine.WaitForSeconds(0.75f);

            _view.DespawnAllDamageDisplays();

            yield return Routine.WaitForSubroutine(_view.Textbox.EncounterTarget.ShirnkBackgroundRoutine(cancellationToken));

            _view.Textbox.EncounterTarget.Hide();
        }

        private IEnumerator<Routine> HitEnemyRoutine(int actionId, CharacterModel characterModel, int enemyOrderId, ReticleType reticleType, ReticleSize reticleSize, ReticleSpawnSide spawnSide, Color reticleColor, CancellationToken cancellationToken) {
            var accuracy = new HeapContainer<float>();

            yield return Routine.WaitForSubroutine(_view.Textbox.EncounterTarget.HitRoutine(accuracy, reticleType, reticleSize, spawnSide, reticleColor, cancellationToken));

            _view.SpawnSlashOnEnemyOrderId(actionId, enemyOrderId, characterModel.AssociatedColor);

            _audioPlayer.PlayOneShot(_slashSfx.Name);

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
                _audioPlayer.PlayOneShot(_hitBlockedSfx.Name);
                _view.DamageViews.GetAtFixedId(enemyOrderId).StackBlockedValue(characterModel.AssociatedColor, targetFilling);
            }
            else {
                _audioPlayer.PlayOneShot(_enemyDamageSfx.Name);
                _view.DamageViews.GetAtFixedId(enemyOrderId).StackDamageValue(damage, characterModel.AssociatedColor, targetFilling);
            }
        }

        private IEnumerator<Routine> PerformSkillActionRoutine(CharacterAction[] actions, CancellationToken cancellationToken) {
            yield return Routine.NextFrame();
        }

        private IEnumerator<Routine> PerformItemActionRoutine(CharacterAction[] actions, CancellationToken cancellationToken) {
            foreach (var action in actions) {
                var itemId = action.SpecificId;
                var item = _sessionModel.FoodItems[itemId].Item;

                

                _sessionModel.FoodItems.RemoveAt(itemId, 1);
            }

            yield return Routine.NextFrame();
        }

        private IEnumerator<Routine> PerformDefendActionRoutine(CharacterAction[] actions, CancellationToken cancellationToken) {
            yield return Routine.NextFrame();
        }

        private IEnumerator<Routine> PerformFleeActionRoutine(CharacterAction[] actions, CancellationToken cancellationToken) {
            yield return Routine.NextFrame();
        }

        private IEnumerator<Routine> SelectFightActionRoutine(HeapContainer<bool> confirmed, HeapContainer<int> selectedContentId, CancellationToken cancellationToken) {
            _view.Textbox.EnemyButtonSelector.SetButtonsContent(_model.Enemies.Count, (id, button) => {
                var enemyModel = _model.Enemies.GetAtOrderId(id);

                ((EncounterEnemyButton)button).Initialize(enemyModel.Name, (float)enemyModel.Health / enemyModel.MaxHealth);
            });
                 

            _view.Textbox.EnemyButtonSelector.gameObject.SetActive(true);
            
            yield return Routine.WaitForSubroutine(_view.Textbox.EnemyButtonSelector.SelectButtonRoutine(confirmed, selectedContentId, cancellationToken));

            _view.Textbox.EnemyButtonSelector.gameObject.SetActive(false);
        }

        private IEnumerator<Routine> SelectSkillActionRoutine(HeapContainer<bool> confirmed, HeapContainer<int> selectedContentId, CharacterModel character, CancellationToken cancellationToken) {
            var onSelectionSwitch = new Action<int, int>((previousId, currentId) => _view.Textbox.BottomDescription.text = character.Skills[currentId].ShortDescription);

            onSelectionSwitch.Invoke(0, 0);

            _view.Textbox.GridButtons.SetNavigation(GridButtonSelector.Navigation.Horizontal);
            _view.Textbox.GridButtons.SetButtonsContent(character.Skills.Length, (id, button) => ((TextButton)button).Text = character.Skills[id].Name);

            var skillConfirmedSelection = new HeapContainer<bool>();

            while (!cancellationToken.IsCancellationRequested) {
                yield return Routine.WaitForSubroutine(_view.Textbox.SelectGridButtonRoutine(skillConfirmedSelection, selectedContentId, cancellationToken, onSelectionSwitch));

                if (!skillConfirmedSelection) {
                    confirmed.Value = false;
                    break;
                }

                var skillTargetConfirmedSelection = new HeapContainer<bool>();

                yield return Routine.WaitForSubroutine(character.Skills[selectedContentId.Value].SelectTargetRoutine(skillTargetConfirmedSelection));

                if (skillTargetConfirmedSelection) {
                    confirmed.Value = true;
                    break;
                }

                yield return Routine.NextFrame();
            }
        }

        private IEnumerator<Routine> SelectItemActionRoutine(HeapContainer<bool> confirmed, HeapContainer<int> selectedContentId, List<int> takenItems, CancellationToken cancellationToken) {
            var items = _sessionModel.FoodItems.Clone();

            foreach (var actionId in takenItems) {
                items.RemoveAt(actionId, 1);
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

            yield return Routine.WaitForSubroutine(_view.Textbox.SelectGridButtonRoutine(confirmed, selectedContentId, cancellationToken, onSelectionSwitch));

            _view.Textbox.BottomDescription.gameObject.SetActive(false);
        }

        private IEnumerator<Routine> SelectDefendActionRoutine(HeapContainer<bool> confirmed, HeapContainer<int> selectedContentId, CancellationToken cancellationToken) {
            _view.Textbox.GridButtons.SetNavigation(GridButtonSelector.Navigation.Vertical);

            _view.Textbox.GridButtons.SetButtonsContent(_sessionModel.PartyMembers.Count, (id, button) => {
                ((TextButton)button).Text = _sessionModel.PartyMembers[id].Name;
            });

            yield return Routine.WaitForSubroutine(_view.Textbox.SelectGridButtonRoutine(confirmed, selectedContentId, cancellationToken));
        }

        private IEnumerator<Routine> SelectFleeActionRoutine(HeapContainer<bool> confirmed, HeapContainer<int> selectedContentId, CancellationToken cancellationToken) {
            _view.Textbox.GridButtons.SetNavigation(GridButtonSelector.Navigation.Horizontal);

            _view.Textbox.GridButtons.SetButtonsContent(1, (id, button) => {
                ((TextButton)button).Text = "Flee";
            });

            yield return Routine.WaitForSubroutine(_view.Textbox.SelectGridButtonRoutine(confirmed, selectedContentId, cancellationToken));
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

        private class CharacterAction {
            public CharacterModel CharacterModel { get; set; }
            public int MainId { get; set; }
            public int SpecificId { get; set; }

            public CharacterAction(CharacterModel characterModel, int mainId, int specificId) {
                CharacterModel = characterModel;
                MainId = mainId;
                SpecificId = specificId;
            }
        }

        private enum BattleResult {
            Won = 0,
            Died,
            Fled
        }
    }
}
