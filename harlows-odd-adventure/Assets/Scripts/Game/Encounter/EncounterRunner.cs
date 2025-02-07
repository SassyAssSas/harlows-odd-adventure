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

        private EnemyModel[] enemyModels;
        private EnemyView[] enemyViews;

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

            foreach (var enemy in enemyViews) {
                if (enemy != null) {
                    Destroy(enemy.gameObject);
                }
            }

            _camera.enabled = false;
        }

        private IEnumerator<Routine> PerformFightActionRoutine(CharacterAction[] actions, CancellationToken cancellationToken) {
            var accuracyResults = new HeapContainer<float>[actions.Length];
            Array.Fill(accuracyResults, new());

            _textbox.EncounterTarget.Show();
            _textbox.EncounterTarget.ResetBackground();

            var awaiters = new RoutineAwaiter[actions.Length];

            var shuffledIds = CreateShuffledIdsArray(actions.Length);

            for (int i = 0; i < accuracyResults.Length; i++) {
                var id = shuffledIds[i];

                (ReticleType reticleType, ReticleSize reticleSize) = accuracyResults.Length switch {
                    1 => (ReticleType.Middle, ReticleSize.Full),
                    2 => (id == 0 ? ReticleType.Top : ReticleType.Bottom, ReticleSize.Half),
                    3 => ((ReticleType)id, ReticleSize.Third),
                    _ => throw new NotImplementedException($"Unhandled case: {accuracyResults.Length}")
                };

                var spawnSide = UnityEngine.Random.Range(0, 2) == 0
                    ? ReticleSpawnSide.Left
                    : ReticleSpawnSide.Right;

                awaiters[id] = Routine.Run(_textbox.EncounterTarget.HitRoutine(accuracyResults[id], reticleType, reticleSize, spawnSide, actions[id].CharacterModel.AssociatedColor, cancellationToken));

                yield return Routine.WaitForSeconds(UnityEngine.Random.Range(0.25f, 0.5f));
            }

            yield return Routine.WaitForAll(awaiters);

            yield return Routine.WaitForSubroutine(_textbox.EncounterTarget.ShirnkBackgroundRoutine(cancellationToken));

            _textbox.EncounterTarget.Hide();



            /*
            var routies = new List<IEnumerator<Routine>>() {
                _audioPlayer.PlayOneShotRoutine(_enemyDamageSfx.Name)
            };

            var grouped = actions.GroupBy(a => a.SpecificId);

            foreach (var group in grouped) {
                var accuracy = new HeapContainer<int>();
                _textbox.RunTargetHitRoutine(accuracy, r);

                var damage = 0;

                foreach (var action in group) {
                    damage += action.CharacterModel.GetTotalAttack() + 10;
                }

                var startFilling = (float)enemiesData[group.Key].Health / enemiesData[group.Key].MaxHealth;
                var targetFilling = ((float)enemiesData[group.Key].Health - damage) / enemiesData[group.Key].MaxHealth;

                routies.Add(damageDisplays[group.Key].DisplayDamageRoutine(damage, startFilling, targetFilling, cancellationToken));
            }

            yield return Routine.WaitForAll(routies.Select(r => Routine.Run(r)));
            
            foreach (var action in grouped) {
                if (action.Key) 
            }*/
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
            _fightButtonSelector.SetButtonsContent(enemyModels.Length, (id, button) => ((EncounterEnemyButton)button).Initialize(enemyModels[id].Name, enemyModels[id].Health / enemyModels[id].MaxHealth));
            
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
            enemyModels = new EnemyModel[encounter.Enemies.Length];

            enemyViews = new EnemyView[encounter.Enemies.Length];
            
            for (int i = 0; i < encounter.Enemies.Length; i++) {
                enemyViews[i] = _enemyViewPool.Spawn();
                enemyViews[i].RectTransform.anchoredPosition = encounter.Enemies[i].Position3D;
                enemyViews[i].Sprite = encounter.Enemies[i].Enemy.Sprite;

                enemyModels[i] = new EnemyModel(encounter.Enemies[i].Enemy);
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
