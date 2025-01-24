using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Routines;

namespace Violoncello.Bluename {
    public class EncounterManager : MonoBehaviour {
        [SerializeField]
        private Camera _camera;

        [SerializeField]
        private Cover _cover;

        [SerializeField]
        private AudioPlayer _audioPlayer;

        [SerializeField]
        private RectTransform _soul;

        [Header("Main Buttons")]
        [SerializeField]
        private ActionButtons _actionButtons;

        [Header("Textbox")]
        [SerializeField]
        private Textbox _textbox;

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

        public bool IsRunningEncounter { get; private set; }

        private CancellationTokenSource cts;

        private void OnDestroy() {
            cts?.Cancel();
            cts?.Dispose();
        }

        public IEnumerator<Routine> StartEncounterRoutine(Difficulty difficulty) {
            if (IsRunningEncounter) {
                throw new System.Exception("There is already an encounter running.");
            }

            cts?.Cancel();
            cts?.Dispose();

            cts = new();

            yield return Routine.WaitForSubroutine(RunEncounterRoutine(difficulty, cts.Token));
        }

        private IEnumerator<Routine> RunEncounterRoutine(Difficulty difficutly, CancellationToken cancellationToken) {
            var enemyPrefab = difficutly switch {
                Difficulty.Ruins => _ruinsEnemyPrefab,
                Difficulty.Snowdin => _snowdinEnemyPrefab,
                Difficulty.Waterfall => _waterfallEnemyPrefab,
                Difficulty.Hotland => _hotlandEnemyPrefab,
                Difficulty.Core => _coreEnemyPrefab,
                _ => throw new System.NotImplementedException()
            };
            
            IsRunningEncounter = true;
            _camera.enabled = true;

            _cover.Hide(0.5f);

            _audioPlayer.Play("mus-battle-alpha-cone");

            var finishEncounter = false;

            var enemiesAmount = Random.Range(1, 4);
            var enemies = new List<Enemy>();

            var horizontalDistance = enemiesAmount < 4 ? 4f : 2f;

            var leftEnemyPosition = transform.position + new Vector3(-(enemiesAmount - 1) * horizontalDistance / 2, 2.875f);

            for (int i = 0; i < enemiesAmount; i++) {
                var position = leftEnemyPosition + new Vector3(i * horizontalDistance, 0f);

                enemies.Add(Instantiate(enemyPrefab, position, new Quaternion()));
            }

            var selectedActionButtonIdContainer = new HeapContainer<int>();

            while (!cancellationToken.IsCancellationRequested && !finishEncounter) {
                var c = new CancellationTokenSource();

                Routine.Run(_textbox.DisplayLineRoutine(new DialogueLine("* Traffic Cone ALPHA appeared!", 25, SoundMode.Repeat, _textSfx), false, c.Token));

                yield return Routine.WaitForSubroutine(_actionButtons.SelectButtonRoutine(selectedActionButtonIdContainer, cancellationToken));

                c.Cancel();
                c.Dispose();

                var confirmedTextboxButtonSelection = new HeapContainer<bool>();
                var selectedTextboxButton = new HeapContainer<Vector2Int>();

                switch (selectedActionButtonIdContainer) {
                    case 0: {
                        var pagesAmount = Mathf.CeilToInt(enemiesAmount / 3f);
                        var pages = new TextboxPage[pagesAmount];

                        for (int i = 0; i < enemiesAmount; i++) {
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
            IsRunningEncounter = false;
        }
    }
}
