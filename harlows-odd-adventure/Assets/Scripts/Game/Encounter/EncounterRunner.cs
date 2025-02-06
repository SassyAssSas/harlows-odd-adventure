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
        private Textbox _textbox;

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

        [Header("Prefabs")]
        [SerializeField]
        private EnemyView _enemyPrefab;

        [SerializeField]
        private DamageDisplay _damageViewPrefab;

        [Header("Sounds")]
        [SerializeField]
        private SoundConfig _textSfx;

        [SerializeField]
        private SoundConfig _enemyDamageSfx;

        [SerializeField]
        private SoundConfig _slashSfx;

        [SerializeField]
        private SoundConfig _dustingSfx;

        private DamageDisplay[] damageDisplays;
        private EnemyView[] spawnedEnemies;
        private EnemyData[] enemiesData;

        private AudioPlayer _audioPlayer;
        private SessionModel _sessionModel;

        [Inject]
        private void Construct(AudioPlayer audioPlayer, SessionModel sessionModel) {
            _audioPlayer = audioPlayer;
            _sessionModel = sessionModel;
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

            foreach (var enemy in spawnedEnemies) {
                if (enemy != null) {
                    Destroy(enemy.gameObject);
                }
            }

            _camera.enabled = false;
        }

        private IEnumerator<Routine> PerformFightActionRoutine(CharacterAction[] actions, CancellationToken cancellationToken) {
            foreach (var action in actions) {
                spawnedEnemies[action.SpecificId].PlaySlashAnimation();
            }

            yield return Routine.WaitForSubroutine(_audioPlayer.PlayOneShotRoutine(_slashSfx.Name));

            var awaiters = new List<RoutineAwaiter>() {
                Routine.Run(_audioPlayer.PlayOneShotRoutine(_enemyDamageSfx.Name))
            };

            var grouped = actions.GroupBy(a => a.SpecificId);

            foreach (var action in grouped) {
                var startFilling = (float)enemiesData[action.Key].Health / enemiesData[action.Key].MaxHealth;
                var targetFilling = ((float)enemiesData[action.Key].Health - 5) / enemiesData[action.Key].MaxHealth;
                var damage = 5;

                awaiters.Add(Routine.Run(damageDisplays[action.Key].DisplayDamageRoutine(damage, startFilling, targetFilling, cancellationToken)));
            }

            yield return Routine.WaitForAll(awaiters);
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
            _fightButtonSelector.SetButtonsContent(enemiesData.Length, (id, button) => ((EncounterEnemyButton)button).Initialize(enemiesData[id].Name, enemiesData[id].Health / enemiesData[id].MaxHealth));
            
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
            damageDisplays = new DamageDisplay[encounter.Enemies.Length];
            spawnedEnemies = new EnemyView[encounter.Enemies.Length];
            enemiesData = new EnemyData[encounter.Enemies.Length];

            for (int i = 0; i < encounter.Enemies.Length; i++) {
                spawnedEnemies[i] = Instantiate(_enemyPrefab, transform.position + encounter.Enemies[i].Position3D, new Quaternion());
                spawnedEnemies[i].Sprite = encounter.Enemies[i].Enemy.Sprite;

                damageDisplays[i] = Instantiate(_damageViewPrefab, transform.position + encounter.Enemies[i].Position3D, new Quaternion(), _canvas.transform);
                damageDisplays[i].gameObject.SetActive(false);

                enemiesData[i] = new EnemyData(encounter.Enemies[i].Enemy);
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
