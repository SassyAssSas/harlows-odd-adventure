using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Windows;
using Violoncello.Extensions;
using Violoncello.Routines;
using static System.Net.Mime.MediaTypeNames;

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

        [Header("Textbox Buttons")]
        [SerializeField]
        private TextboxButtons _textBoxButtons;

        [Header("Prefabs")]
        [SerializeField]
        private Enemy _enemyPrefab;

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

            yield return Routine.WaitForSubroutine(RunEncounterRoutine(cts.Token));
        }

        private IEnumerator<Routine> RunEncounterRoutine(CancellationToken cancellationToken) {
            IsRunningEncounter = true;
            _camera.enabled = true;

            _cover.Hide(0.5f);

            _audioPlayer.Play("music", "encounter-alpha");

            var enemiesAmount = Random.Range(1, 4);
            var enemies = new List<Enemy>();

            var leftEnemyPosition = transform.position + new Vector3(-(enemiesAmount - 1) * 2, 2.875f);

            for (int i = 0; i < enemiesAmount; i++) {
                var position = leftEnemyPosition + new Vector3(i * 4f, 0f);

                enemies.Add(Instantiate(_enemyPrefab, position, new Quaternion()));
            }

            var selectedActionButtonIdContainer = new HeapContainer<int>();

            while (!cancellationToken.IsCancellationRequested) {
                yield return Routine.WaitForSubroutine(_actionButtons.SelectButtonRoutine(selectedActionButtonIdContainer, cancellationToken));

                var confirmedTextboxButtonSelection = new HeapContainer<bool>();
                var selectedTextboxButton = new HeapContainer<Vector2Int>();

                var pages = new TextboxPage[] {
                    new(
                        "[TEXT]", "[TEXT]",
                        "[TEXT]", "[TEXT]",
                        "[TEXT]", "[TEXT]"
                    ),
                    new(
                        "[TEXT]", "[TEXT]",
                        "[TEXT]", null,
                        null, null
                    ),
                };

                yield return Routine.WaitForSubroutine(_textBoxButtons.SelectButtonRoutine(confirmedTextboxButtonSelection, selectedTextboxButton, cancellationToken, pages));

                switch (selectedActionButtonIdContainer) {
                    case 0: // Fight
                        
                        break;

                    case 1: // Skill

                        break;

                    case 2: // Item

                        break;

                    case 3: // Defend

                        break;

                    case 4: // Flee

                        break;
                }

                
                
                // Restarting if action was cancelled
                if (!confirmedTextboxButtonSelection.Value) {
                    continue;
                }

                yield return Routine.NextFrame();
            }

            _audioPlayer.Stop("music", "encounter-alpha");

            _cover.Show(0f);

            _camera.enabled = false;
            IsRunningEncounter = false;
        }

        /*
        private IEnumerator<Routine> SelectMainButtonRoutine(HeapContainer<int> id, CancellationToken cancellationToken) {
            var mainButtonSoulOffset = new Vector2(-39.01f, 0f);

            var previousButtonId = id.Value;

            _soul.anchoredPosition = mainButtons[id.Value].RectTransform.anchoredPosition + mainButtonSoulOffset;
            mainButtons[id.Value].SetSelected(true);

            while (!cancellationToken.IsCancellationRequested) {
                // Select
                if (input.Player.Z.WasPressedThisFrame()) {
                    id.Value = id.Value;

                    _audioPlayer.PlayOneShot("sfx", "menu-select");
                    yield break;
                }

                // Move
                if (input.Player.MoveRight.WasPressedThisFrame()) {
                    id.Value = GetNextButtonId(id.Value, mainButtons.Length, true);
                }

                if (input.Player.MoveLeft.WasPressedThisFrame()) {
                    id.Value = GetPreviousButtonId(id.Value, mainButtons.Length, true);
                }

                // If player pressed both buttons - nothing will happen
                if (id.Value != previousButtonId) {
                    mainButtons[previousButtonId].SetSelected(false);
                    mainButtons[id.Value].SetSelected(true);

                    _soul.anchoredPosition = mainButtons[id.Value].RectTransform.anchoredPosition + mainButtonSoulOffset;

                    _audioPlayer.PlayOneShot("sfx", "menu-move");
                }

                previousButtonId = id.Value;

                yield return Routine.NextFrame();
            }
        }
        */
        private int GetNextButtonId(int id, int arrayLength, bool circulate) {
            if (id + 1 >= arrayLength) {
                return circulate 
                    ? 0
                    : arrayLength - 1;
            }

            return id + 1;
        }

        private int GetPreviousButtonId(int id, int arrayLength, bool circulate) {
            if (id - 1 < 0) {
                return circulate
                    ? arrayLength - 1
                    : 0;
            }

            return id - 1;
        }
    }
}
