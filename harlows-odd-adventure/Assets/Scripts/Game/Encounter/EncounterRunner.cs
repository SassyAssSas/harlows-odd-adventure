using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Routines;
using Zenject;

namespace Violoncello.Bluename {
    public class EncounterRunner : MonoBehaviour {
        [Inject]
        private AudioPlayer _audioPlayer;

        [SerializeField]
        private PlayerData _playerData;

        [SerializeField]
        private Textbox _textbox;

        [SerializeField]
        private Camera _camera;

        [SerializeField]
        private Cover _cover;

        [SerializeField]
        private RectTransform _soul;

        [Header("Main Buttons")]
        [SerializeField]
        private ButtonSelector _actionButtons;

        [SerializeField]
        private EncounterInfoDisplay _infoDisplay;

        [Header("Prefabs")]
        [SerializeField]
        private Enemy _ruinsEnemyPrefab;

        [SerializeField]
        private Enemy _snowdinEnemyPrefab;

        [SerializeField]
        private Enemy _waterfallEnemyPrefab;

        [SerializeField]
        private Enemy _hotlandEnemyPrefab;

        [SerializeField]
        private Enemy _coreEnemyPrefab;

        [Header("Sounds")]
        [SerializeField]
        private SoundConfig _textSfx;
        
        public IEnumerator<Routine> RunEncounterRoutine(Difficulty difficutly, CancellationToken cancellationToken) {
            _camera.enabled = true;

            _cover.Hide(0.5f);

            _audioPlayer.Play("mus-battle-alpha-cone");

            var finishEncounter = false;

            var enemies = SpawnEnemies(difficutly);

            _infoDisplay.UpdateContent();

            while (!cancellationToken.IsCancellationRequested && !finishEncounter) {
                var charactersSelectedAction = 0;

                var actionButtonConfirmedSelection = new HeapContainer<bool>();
                var actionButtonSelectedId = new HeapContainer<int>();

                CancellationTokenSource displayLineCts = null;

                while (!cancellationToken.IsCancellationRequested && charactersSelectedAction < _playerData.PartyMembers.Count) {
                    _infoDisplay.SetSelectedCharacter(charactersSelectedAction);

                    displayLineCts ??= CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);

                    Routine.Run(_textbox.DisplayLineRoutine(new DialogueLine("* Traffic Cone ALPHA appeared!", 25, SoundMode.Repeat, _textSfx), false, displayLineCts.Token));

                    yield return Routine.WaitForSubroutine(_actionButtons.SelectButtonRoutine(actionButtonConfirmedSelection, actionButtonSelectedId, cancellationToken, canBeCancelled: charactersSelectedAction != 0));

                    if (!actionButtonConfirmedSelection) {
                        charactersSelectedAction--;
                        continue;
                    }

                    displayLineCts.Cancel();
                    displayLineCts.Dispose();
                    displayLineCts = null;

                    var confirmedTextboxButtonSelection = new HeapContainer<bool>();
                    var selectedTextboxButton = new HeapContainer<Vector2Int>();

                    switch (actionButtonSelectedId) {
                        case 0: {
                            var pagesAmount = Mathf.CeilToInt(enemies.Count / 3f);
                            var pages = new TextboxPage[pagesAmount];

                            for (int i = 0; i < enemies.Count; i++) {
                                var pageId = Mathf.FloorToInt(i / 3f);
                                var buttonY = i % 3;

                                var suffix = (char)('A' + i);

                                pages[pageId] ??= new();
                                pages[pageId][0, buttonY] = $"Traffic Cone ALPHA {suffix}";
                            }

                            yield return Routine.WaitForSubroutine(_textbox.SelectButtonRoutine(confirmedTextboxButtonSelection, selectedTextboxButton, PageMode.Vertical, cancellationToken, pages));

                            break;
                        }

                        case 1: // Skill

                            break;

                        case 2: { // Item
                            var page = new TextboxPage(
                                "TL", "TR",
                                "ML", "MR",
                                "BL", "BR"
                            );

                            yield return Routine.WaitForSubroutine(_textbox.SelectButtonRoutine(confirmedTextboxButtonSelection, selectedTextboxButton, PageMode.Horizontal, cancellationToken, page, page, page));

                            break;
                        }

                        case 3: // Defend

                            break;

                        case 4: {
                            // Flee
                            var page = new TextboxPage(
                                "Flee"
                            );

                            yield return Routine.WaitForSubroutine(_textbox.SelectButtonRoutine(confirmedTextboxButtonSelection, selectedTextboxButton, PageMode.Horizontal, cancellationToken, page));

                            if (confirmedTextboxButtonSelection.Value) {
                                finishEncounter = true;
                            }

                            break;
                        }
                    }

                    if (!confirmedTextboxButtonSelection) {
                        continue;
                    }

                    charactersSelectedAction++;

                    yield return Routine.NextFrame();
                }

                yield return Routine.NextFrame();
            }

            _audioPlayer.Stop("mus-battle-alpha-cone");

            yield return Routine.WaitForSubroutine(_cover.ShowRoutine(0.5f));
            yield return Routine.WaitForSeconds(0.2f);

            foreach (var enemy in enemies) {
                if (enemy != null) {
                    Destroy(enemy.gameObject);
                }
            }

            _camera.enabled = false;
        }

        private List<Enemy> SpawnEnemies(Difficulty difficulty) {
            var enemyPrefab = difficulty switch {
                Difficulty.Ruins => _ruinsEnemyPrefab,
                Difficulty.Snowdin => _snowdinEnemyPrefab,
                Difficulty.Waterfall => _waterfallEnemyPrefab,
                Difficulty.Hotland => _hotlandEnemyPrefab,
                Difficulty.Core => _coreEnemyPrefab,
                _ => throw new System.NotImplementedException()
            };

            var enemiesAmount = Random.Range(1, 4);
            var enemies = new List<Enemy>();

            var horizontalDistance = enemiesAmount < 4 ? 4f : 2f;

            var leftEnemyPosition = transform.position + new Vector3(-(enemiesAmount - 1) * horizontalDistance / 2, 2.875f);

            for (int i = 0; i < enemiesAmount; i++) {
                var position = leftEnemyPosition + new Vector3(i * horizontalDistance, 0f);

                enemies.Add(Instantiate(enemyPrefab, position, new Quaternion()));
            }

            return enemies;
        }
    }
}
