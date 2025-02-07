using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using UnityEngine;
using UnityEngine.UI;
using Violoncello.Routines;
using Zenject;

namespace Violoncello.Bluename {
    public class EncounterRunner : MonoBehaviour {
        [SerializeField]
        private EncounterTextbox _textbox;

        [SerializeField]
        private Camera _camera;

        [SerializeField]
        private Cover _cover;

        [SerializeField]
        private Canvas _canvas;

        [SerializeField]
        private RectTransform _soul;

        [Header("Button Selectors")]
        [SerializeField]
        private ButtonSelector _actionButtonSelector;

        [SerializeField]
        private ButtonSelector _fightButtonSelector;

        [SerializeField]
        private EncounterInfoDisplay _infoDisplay;

        [Header("Sounds")]
        [SerializeField]
        private SoundConfig _textSfx;

        [SerializeField]
        private SoundConfig _enemyDamageSfx;

        [SerializeField]
        private SoundConfig _slashSfx;

        [SerializeField]
        private SoundConfig _dustingSfx;

        private List<Enemy> enemies;

        private EnemyView.Pool _enemyViewPool;
        private SlashView.Pool _slashViewPool;
        private DamageView.Pool _damageViewPool;

        private AudioPlayer _audioPlayer;
        private SessionModel _sessionModel;

        [Inject]
        private void Construct(AudioPlayer audioPlayer, SessionModel sessionModel, EnemyView.Pool enemyViewPool, SlashView.Pool slashViewPool, DamageView.Pool damageViewPool) {
            _audioPlayer = audioPlayer;
            _sessionModel = sessionModel;
            _enemyViewPool = enemyViewPool;
            _slashViewPool = slashViewPool;
            _damageViewPool = damageViewPool;
        }

        public IEnumerator<Routine> RunEncounterRoutine(Encounter encounter, CancellationToken cancellationToken) {
            _camera.enabled = true;

            _cover.Hide(0.5f);

            _audioPlayer.Play(encounter.Music.Name);

            SpawnEnemies(encounter);

            _infoDisplay.UpdateContent();

            var finishEncounter = false;

            while (!cancellationToken.IsCancellationRequested && !finishEncounter) {
                var charactersSelectedAction = 0;

                var actionButtonConfirmedSelection = new HeapContainer<bool>();
                var actionButtonSelectedId = new HeapContainer<int>();

                CancellationTokenSource displayLineCts = null;

                var selectedCharacterActions = new CharacterAction[3];

                while (!cancellationToken.IsCancellationRequested && charactersSelectedAction < _sessionModel.PartyMembers.Count) {
                    _infoDisplay.SetSelectedCharacter(charactersSelectedAction);

                    displayLineCts ??= CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);

                    Routine.Run(_textbox.DisplayLineRoutine(new DialogueLine(encounter.IntroText, 25, SoundMode.Repeat, _textSfx), displayLineCts.Token, false, false));

                    yield return Routine.WaitForSubroutine(_actionButtonSelector.SelectButtonRoutine(actionButtonConfirmedSelection, actionButtonSelectedId, cancellationToken, canBeCancelled: charactersSelectedAction != 0));

                    if (!actionButtonConfirmedSelection) {
                        charactersSelectedAction--;
                        continue;
                    }

                    displayLineCts.Cancel();
                    displayLineCts.Dispose();
                    displayLineCts = null;

                    var speficicActionSelectedId = new HeapContainer<int>();
                    var specificActionConfirmedSelection = new HeapContainer<bool>();
                    
                    yield return actionButtonSelectedId.Value switch {
                        0 => Routine.WaitForSubroutine(SelectFightActionRoutine(specificActionConfirmedSelection, speficicActionSelectedId, cancellationToken)),
                        1 => Routine.WaitForSubroutine(SelectSkillActionRoutine(specificActionConfirmedSelection, speficicActionSelectedId, cancellationToken)),
                        2 => Routine.WaitForSubroutine(SelectItemActionRoutine(specificActionConfirmedSelection, speficicActionSelectedId, cancellationToken)),
                        3 => Routine.WaitForSubroutine(SelectDefendActionRoutine(specificActionConfirmedSelection, speficicActionSelectedId, cancellationToken)),
                        4 => Routine.WaitForSubroutine(SelectFleeActionRoutine(specificActionConfirmedSelection, speficicActionSelectedId, cancellationToken)),
                        _ => throw new NotImplementedException($"Unhandled action button id: {actionButtonSelectedId.Value}")
                    };

                    if (!specificActionConfirmedSelection) {
                        continue;
                    }

                    if (actionButtonSelectedId.Value == 4) { // Ugly ass mfer
                        finishEncounter = true;
                        break;
                    }

                    selectedCharacterActions[charactersSelectedAction] = new(_sessionModel.PartyMembers[charactersSelectedAction], actionButtonSelectedId.Value, speficicActionSelectedId.Value);

                    charactersSelectedAction++;

                    yield return Routine.NextFrame();
                }

                if (finishEncounter) {
                    break;
                }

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

                yield return Routine.NextFrame();
            }

            _audioPlayer.Stop("mus-battle-alpha-cone");

            yield return Routine.WaitForSubroutine(_cover.ShowRoutine(0.5f));
            yield return Routine.WaitForSeconds(0.2f);

            foreach (var enemy in enemies) {
                if (enemy != null) {
                    Destroy(enemy.EnemyView.gameObject);
                }
            }

            _camera.enabled = false;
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

            var damage = Mathf.RoundToInt((characterModel.GetTotalAttack() + 10) * accuracy.Value);

            enemies[enemyId].EnemyModel.Health = Mathf.Max(enemies[enemyId].EnemyModel.Health - damage, 0);

            var targetFilling = (float)enemies[enemyId].EnemyModel.Health / enemies[enemyId].EnemyModel.MaxHealth;

            enemies[enemyId].DamageView.Show();

            enemies[enemyId].DamageView.StackDamageValue(damage, characterModel.AssociatedColor, targetFilling);

            _slashViewPool.Despawn(slashView);
        }

        private IEnumerator<Routine> PerformSkillActionRoutine(CharacterAction[] actions, CancellationToken cancellationToken) {
            yield return Routine.NextFrame();
        }

        private IEnumerator<Routine> PerformItemActionRoutine(CharacterAction[] actions, CancellationToken cancellationToken) {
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

        private IEnumerator<Routine> SelectItemActionRoutine(HeapContainer<bool> confirmed, HeapContainer<int> selectedContentId, CancellationToken cancellationToken) {
            var selectedId = new HeapContainer<Vector2Int>();

            var page = new TextboxPage(tl: "Button");

            yield return Routine.WaitForSubroutine(_textbox.SelectButtonRoutine(confirmed, selectedId, PageMode.Horizontal, cancellationToken, true, page));
        }

        private IEnumerator<Routine> SelectDefendActionRoutine(HeapContainer<bool> confirmed, HeapContainer<int> selectedContentId, CancellationToken cancellationToken) {
            var selectedId = new HeapContainer<Vector2Int>();

            var page = new TextboxPage();

            for (int i = 0; i < _sessionModel.PartyMembers.Count; i++) {
                page[0, i] = _sessionModel.PartyMembers[i].Name;
            }

            yield return Routine.WaitForSubroutine(_textbox.SelectButtonRoutine(confirmed, selectedId, PageMode.Horizontal, cancellationToken, true, page));
        }

        private IEnumerator<Routine> SelectFleeActionRoutine(HeapContainer<bool> confirmed, HeapContainer<int> selectedContentId, CancellationToken cancellationToken) {
            var selectedId = new HeapContainer<Vector2Int>();

            var page = new TextboxPage(tl: "Flee");

            yield return Routine.WaitForSubroutine(_textbox.SelectButtonRoutine(confirmed, selectedId, PageMode.Horizontal, cancellationToken, true, page));
        }

        private void SpawnEnemies(Encounter encounter) {
            enemies = new List<Enemy>(encounter.Enemies.Length);

            for (int i = 0; i < encounter.Enemies.Length; i++) {
                var enemyModel = new EnemyModel(encounter.Enemies[i].Enemy);

                var enemyView = _enemyViewPool.Spawn();
                enemyView.RectTransform.anchoredPosition = encounter.Enemies[i].Position3D;
                enemyView.Sprite = encounter.Enemies[i].Enemy.Sprite;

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
    }
}
