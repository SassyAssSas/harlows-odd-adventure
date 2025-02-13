using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Violoncello.Bluename.Saves;
using Violoncello.Routines;
using Zenject;

namespace Violoncello.Bluename.Encounters {
    public class EncounterRunner : MonoBehaviour {
        [SerializeField]
        private EncounterTextbox _textbox;

        [SerializeField]
        private Camera _camera;

        [SerializeField]
        private Cover _cover;

        [SerializeField]
        private Image _background;

        [SerializeField]
        private DodgeBox _dodgebox;

        [SerializeField]
        private RectTransform _soul;

        [SerializeField]
        private SoulExplosionView _soulExplosionView;

        [SerializeField]
        private GameOver _gameOver;

        [Header("Button Selectors")]
        [SerializeField]
        private ButtonSelector _actionButtonSelector;

        [SerializeField]
        private ButtonSelector _fightButtonSelector;

        [SerializeField]
        private EncounterInfoDisplay _infoDisplay;

        [SerializeField]
        private TextMeshProUGUI _bottomDescription;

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

        private List<Enemy> enemies;

        private EnemyView.Pool _enemyViewPool;
        private SlashView.Pool _slashViewPool;
        private DamageView.Pool _damageViewPool;

        private AudioPlayer _audioPlayer;
        private SessionModel _sessionModel;
        private SaveManager _saveManager;

        [Inject]
        private void Construct(AudioPlayer audioPlayer, SessionModel sessionModel, SaveManager saveManager, EnemyView.Pool enemyViewPool, SlashView.Pool slashViewPool, DamageView.Pool damageViewPool) {
            _audioPlayer = audioPlayer;
            _sessionModel = sessionModel;
            _enemyViewPool = enemyViewPool;
            _slashViewPool = slashViewPool;
            _damageViewPool = damageViewPool;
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

            _background.sprite = encounter.Background;
            _infoDisplay.UpdateContent();

            _cover.Hide(0.5f);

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
                        _infoDisplay.UpdateContent();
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

                    yield return Routine.WaitForSubroutine(_textbox.DisplayLineRoutine(line, cancellationToken, false, true, false));

                    yield return Routine.WaitForSubroutine(_cover.ShowRoutine(0.5f));
                    yield return Routine.WaitForSeconds(0.2f);
                    break;
                case BattleResult.Died:
                    _cover.Show(0f);

                    yield return Routine.WaitForSubroutine(_soulExplosionView.ShowRoutine());

                    yield return Routine.WaitForSubroutine(_gameOver.ShowRoutine(cancellationToken));

                    yield return Routine.WaitForSubroutine(_saveManager.ReinitializeSession());

                    break;
                case BattleResult.Fled:
                    yield return Routine.WaitForSubroutine(_cover.ShowRoutine(0.5f));
                    yield return Routine.WaitForSeconds(0.2f);
                    break;
            }

            foreach (var enemy in enemies) {
                if (enemy != null) {
                    _enemyViewPool.Despawn(enemy.EnemyView);
                }
            }

            Camera.SetupCurrent(previousCamera);
            _camera.enabled = false;
        }

        private IEnumerator<Routine> BattleRoutine(Encounter encounter, HeapContainer<BattleResult> battleResult, CancellationToken cancellationToken) {
            SpawnEnemies(encounter);

            var didFlee = new HeapContainer<bool>();
            var didPartyDie = new HeapContainer<bool>();

            while (!cancellationToken.IsCancellationRequested) {
                yield return Routine.WaitForSubroutine(PlayerTurnRoutine(didFlee, encounter, cancellationToken));            

                if (didFlee) {
                    battleResult.Value = BattleResult.Fled;
                    yield break;
                }

                if (enemies.Count == 0) {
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
            var selectedCharacters = new Dictionary<CharacterModel, List<Enemy>>();
            var aliveCharacters = _sessionModel.PartyMembers.Where(c => c.Health > 0).ToList();

            foreach (var enemy in enemies) {
                var id = UnityEngine.Random.Range(0, aliveCharacters.Count);
                var character = aliveCharacters[id];

                if (selectedCharacters.TryGetValue(character, out List<Enemy> list)) {
                    list.Add(enemy);
                }
                else {
                    selectedCharacters.Add(character, new() { enemy });
                }
            }
            
            foreach (var pair in selectedCharacters) {
                var character = pair.Key;
                var attackers = pair.Value;

                foreach (var enemy in attackers) {
                    var damage = UnityEngine.Random.Range(enemy.EnemyModel.MinAttack, enemy.EnemyModel.MaxAttack + 1);

                    damage = Mathf.Max(damage - character.GetTotalDefense(), 1);

                    character.Health = Mathf.Max(character.Health - damage, 0);
                }
            }

            _infoDisplay.UpdateContent();
            _audioPlayer.PlayOneShot(_enemyHitSfx.Name);

            if (!aliveCharacters.Any(c => c.Health != 0)) {
                didPartyDie.Value = true;
                yield break;
            }

            var attackStrategyId = UnityEngine.Random.Range(0, enemies[0].EnemyModel.Config.Attacks.Length);
            var attackStrategy = enemies[0].EnemyModel.Config.Attacks[attackStrategyId];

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

                _infoDisplay.SetSelectedCharacter(charactersSelectedAction);

                displayLineCts ??= CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);

                Routine.Run(_textbox.DisplayLineRoutine(new DialogueLine(encounter.IntroText, 25, SoundMode.Repeat, _textSfx), displayLineCts.Token, false, false));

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
                        yield return Routine.WaitForSubroutine(SelectSkillActionRoutine(specificActionConfirmedSelection, speficicActionSelectedId, cancellationToken));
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

            _infoDisplay.SetSelectedCharacter(0);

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
            yield return Routine.WaitForSubroutine(_textbox.ChangeSizeRoutine(attack.BoxSize * 40f, cancellationToken));

            _textbox.Hide();

            var onHit = new Action<Bullet>((bullet) => {
                
            });

            yield return Routine.WaitForSubroutine(_dodgebox.PerformProjectileAttack(attack, onHit, cancellationToken));

            _textbox.Show();

            yield return Routine.WaitForSubroutine(_textbox.ChangeSizeRoutine(new Vector2(578f, 140f), cancellationToken));
        }

        private IEnumerator<Routine> PerformFightActionRoutine(CharacterAction[] actions, CancellationToken cancellationToken) {
            _textbox.EncounterTarget.Show();
            _textbox.EncounterTarget.ResetBackground();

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

                awaiters[i] = Routine.Run(HitEnemyRoutine(actions[i].CharacterModel, actions[i].SpecificId, reticleType, reticleSize, spawnSide, actions[i].CharacterModel.AssociatedColor, cancellationToken));

                yield return Routine.WaitForSeconds(UnityEngine.Random.Range(0.25f, 0.5f));
            }

            yield return Routine.WaitForAll(awaiters);

            yield return Routine.WaitForSeconds(0.5f);

            var enemiesToRemove = new List<Enemy>();

            foreach (var enemy in enemies) {
                if (enemy.EnemyModel.Health <= 0) {
                    enemiesToRemove.Add(enemy);

                    Routine.Run(enemy.EnemyView.DisappearRoutine());
                }
            }

            if (enemiesToRemove.Count != 0 && _deathScreams.Length != 0) {
                var screamId = UnityEngine.Random.Range(0, _deathScreams.Length);

                _audioPlayer.PlayOneShot(_deathScreams[screamId].Name);
            }

            yield return Routine.WaitForSeconds(0.75f);

            foreach (var enemy in enemies) {
                enemy.DamageView.ResetValues();
                enemy.DamageView.Hide();
            }

            foreach (var enemy in enemiesToRemove) {
                _damageViewPool.Despawn(enemy.DamageView);
                _enemyViewPool.Despawn(enemy.EnemyView);
                enemies.Remove(enemy);
            }

            yield return Routine.WaitForSubroutine(_textbox.EncounterTarget.ShirnkBackgroundRoutine(cancellationToken));

            _textbox.EncounterTarget.Hide();
        }

        private IEnumerator<Routine> HitEnemyRoutine(CharacterModel characterModel, int enemyId, ReticleType reticleType, ReticleSize reticleSize, ReticleSpawnSide spawnSide, Color reticleColor, CancellationToken cancellationToken) {
            var accuracy = new HeapContainer<float>();
            
            yield return Routine.WaitForSubroutine(_textbox.EncounterTarget.HitRoutine(accuracy, reticleType, reticleSize, spawnSide, reticleColor, cancellationToken));

            var slashView = _slashViewPool.Spawn();
            slashView.Color = characterModel.AssociatedColor;
            slashView.RectTransform.anchoredPosition = enemies[enemyId].EnemyView.RectTransform.anchoredPosition;

            _audioPlayer.PlayOneShot(_slashSfx.Name);

            yield return Routine.WaitForSubroutine(slashView.PlaySlashAnimationRoutine());

            const int damageBonus = 10;
            var damage = Mathf.RoundToInt(((characterModel.GetTotalAttack() + damageBonus) * accuracy.Value) - enemies[enemyId].EnemyModel.Defense);
            if (damage < 0) {
                damage = 0;
            }

            enemies[enemyId].EnemyModel.Health = Mathf.Max(enemies[enemyId].EnemyModel.Health - damage, 0);

            var targetFilling = (float)enemies[enemyId].EnemyModel.Health / enemies[enemyId].EnemyModel.MaxHealth;

            enemies[enemyId].DamageView.Show();

            if (accuracy.Value == 0) {
                enemies[enemyId].DamageView.StackMissValue(characterModel.AssociatedColor, targetFilling);
            }
            else if (damage == 0) {
                _audioPlayer.PlayOneShot(_hitBlockedSfx.Name);
                enemies[enemyId].DamageView.StackBlockedValue(characterModel.AssociatedColor, targetFilling);
            }
            else {
                _audioPlayer.PlayOneShot(_enemyDamageSfx.Name);
                enemies[enemyId].DamageView.StackDamageValue(damage, characterModel.AssociatedColor, targetFilling);
            }

            _slashViewPool.Despawn(slashView);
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
            _fightButtonSelector.SetButtonsContent(enemies.Count, (id, button) =>
                 ((EncounterEnemyButton)button).Initialize(enemies[id].EnemyModel.Name, (float)enemies[id].EnemyModel.Health / enemies[id].EnemyModel.MaxHealth));
            
            _fightButtonSelector.gameObject.SetActive(true);
            
            yield return Routine.WaitForSubroutine(_fightButtonSelector.SelectButtonRoutine(confirmed, selectedContentId, cancellationToken));

            _fightButtonSelector.gameObject.SetActive(false);
        }

        private IEnumerator<Routine> SelectSkillActionRoutine(HeapContainer<bool> confirmed, HeapContainer<int> selectedContentId, CancellationToken cancellationToken) {
            var selectedId = new HeapContainer<Vector2Int>();

            var page = new TextboxPage(tl: "Button");

            yield return Routine.WaitForSubroutine(_textbox.SelectButtonRoutine(confirmed, selectedId, PageMode.Horizontal, cancellationToken, true, page));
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
                
                _bottomDescription.text = $"Restores {string.Join(" and ", textItems)}.";
            });

            onSelectionSwitch.Invoke(0, 0);

            _textbox.GridButtons.SetButtonsContent(items.Count, GridButtonSelector.Navigation.Horizontal, (id, button) => {
                var itemName = items[id].Item.ShortestName;
                var itemAmount = items[id].Amount > 1 ? $"(x{items[id].Amount})" : string.Empty;

                ((TextButton)button).Text = string.Join(' ', itemName, itemAmount);
            });

            _bottomDescription.gameObject.SetActive(true);

            yield return Routine.WaitForSubroutine(_textbox.SelectGridButtonRoutine(confirmed, selectedContentId, cancellationToken, onSelectionSwitch));

            _bottomDescription.gameObject.SetActive(false);
        }

        private IEnumerator<Routine> SelectDefendActionRoutine(HeapContainer<bool> confirmed, HeapContainer<int> selectedContentId, CancellationToken cancellationToken) {
            _textbox.GridButtons.SetButtonsContent(_sessionModel.PartyMembers.Count, GridButtonSelector.Navigation.Vertical, (id, button) => {
                ((TextButton)button).Text = _sessionModel.PartyMembers[id].Name;
            });

            yield return Routine.WaitForSubroutine(_textbox.SelectGridButtonRoutine(confirmed, selectedContentId, cancellationToken));
        }

        private IEnumerator<Routine> SelectFleeActionRoutine(HeapContainer<bool> confirmed, HeapContainer<int> selectedContentId, CancellationToken cancellationToken) {
            _textbox.GridButtons.SetButtonsContent(1, GridButtonSelector.Navigation.Horizontal, (id, button) => {
                ((TextButton)button).Text = "Flee";
            });

            yield return Routine.WaitForSubroutine(_textbox.SelectGridButtonRoutine(confirmed, selectedContentId, cancellationToken));
        }

        private void SpawnEnemies(Encounter encounter) {
            enemies = new List<Enemy>(encounter.Enemies.Length);

            for (int i = 0; i < encounter.Enemies.Length; i++) {
                var enemyModel = new EnemyModel(encounter.Enemies[i].EnemyConfig);

                var enemyView = _enemyViewPool.Spawn();
                enemyView.RectTransform.anchoredPosition = encounter.Enemies[i].Position3D;
                enemyView.Sprite = encounter.Enemies[i].EnemyConfig.Sprite;

                var damageView = _damageViewPool.Spawn();
                damageView.RectTransform.anchoredPosition = encounter.Enemies[i].Position3D;

                enemies.Add(new(enemyModel, enemyView, damageView));
            }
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

        private class Enemy {
            public EnemyModel EnemyModel { get; set; }
            public EnemyView EnemyView { get; set; }
            public DamageView DamageView { get; set; }

            public Enemy(EnemyModel enemyModel, EnemyView enemyView, DamageView damageView) {
                EnemyModel = enemyModel;
                EnemyView = enemyView;
                DamageView = damageView;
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
