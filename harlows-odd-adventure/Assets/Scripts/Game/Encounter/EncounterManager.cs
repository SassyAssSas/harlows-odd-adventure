using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Windows;
using Violoncello.Extensions;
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
        private ActionButton _fightButton;

        [SerializeField]
        private ActionButton _skillButton;

        [SerializeField]
        private ActionButton _itemButton;

        [SerializeField]
        private ActionButton _defendButton;

        [SerializeField]
        private ActionButton _fleeButton;

        [Header("Secondary Buttons")]
        [SerializeField]
        private SecondaryButton _topLeftSecondaryButton;

        [SerializeField]
        private SecondaryButton _topRightSecondaryButton;

        [SerializeField]
        private SecondaryButton _bottomLeftSecondaryButton;

        [SerializeField]
        private SecondaryButton _bottomRightSecondaryButton;

        [Header("Prefabs")]
        [SerializeField]
        private Enemy _enemyPrefab;

        public bool IsRunningEncounter { get; private set; }

        private CancellationTokenSource cts;

        private ActionButton[] mainButtons;
        private SecondaryButton[,] secondaryButtons;

        private InputService input;

        private void Awake() {
            input = new();

            mainButtons = new ActionButton[] {
                _fightButton,
                _skillButton,
                _itemButton,
                _defendButton,
                _fleeButton
            };

            secondaryButtons = new SecondaryButton[,] {
                { _bottomLeftSecondaryButton, _topLeftSecondaryButton },
                { _bottomRightSecondaryButton, _topRightSecondaryButton }
            };
        }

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

            _fightButton.SetSelected(true);

            _audioPlayer.Play("music", "encounter-alpha");

            var enemiesAmount = Random.Range(3, 4);
            var enemies = new List<Enemy>();

            var leftEnemyPosition = transform.position + new Vector3(-(enemiesAmount - 1) * 2, 2.875f);

            for (int i = 0; i < enemiesAmount; i++) {
                var position = leftEnemyPosition + new Vector3(i * 4f, 0f);

                enemies.Add(Instantiate(_enemyPrefab, position, new Quaternion()));
            }

            input.Enable();

            var selectedMainButtonIdContainer = new HeapContainer<int>();

            while (!cancellationToken.IsCancellationRequested) {
                yield return Routine.WaitForSubroutine(SelectMainButtonRoutine(selectedMainButtonIdContainer, cancellationToken));

                mainButtons[selectedMainButtonIdContainer.Value].SetSelected(false);

                var selectedSecondaryButtonIdContainer = new HeapContainer<Vector2Int>();
                var selectSecondaryButtonSuccess = new HeapContainer<bool>();

                yield return Routine.NextFrame();

                yield return Routine.WaitForSubroutine(SelectSecondaryButtonRoutine(selectedSecondaryButtonIdContainer, selectSecondaryButtonSuccess, cancellationToken));

                secondaryButtons[selectedSecondaryButtonIdContainer.Value.x, selectedSecondaryButtonIdContainer.Value.y].SetSelected(false);

                // Restarting if action was cancelled
                if (!selectSecondaryButtonSuccess.Value) {
                    continue;
                }



                yield return Routine.NextFrame();
            }

            input.Disable();

            _audioPlayer.Stop("music", "encounter-alpha");

            _cover.Show(0f);

            _camera.enabled = false;
            IsRunningEncounter = false;
        }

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

        private IEnumerator<Routine> SelectSecondaryButtonRoutine(HeapContainer<Vector2Int> id, HeapContainer<bool> selected, CancellationToken cancellationToken) {
            id.Value = new Vector2Int(0, 1);
            var previousId = new Vector2Int(0, 1);

            var verticalLength = secondaryButtons.GetLength(0);
            var horizontalLength = secondaryButtons.GetLength(1);

            var soulOffset = new Vector2(-117f, -80f);

            // <Temporary>
            _topRightSecondaryButton.gameObject.SetActive(true);
            _topLeftSecondaryButton.gameObject.SetActive(true);
            _bottomRightSecondaryButton.gameObject.SetActive(true);
            _bottomLeftSecondaryButton.gameObject.SetActive(true);

            _topRightSecondaryButton.SetText("[TEST]");
            _topLeftSecondaryButton.SetText("[TEST]");
            _bottomRightSecondaryButton.SetText("[TEST]");
            _bottomLeftSecondaryButton.SetText("[TEST]");
            // <\Temporary>

            _topLeftSecondaryButton.SetSelected(true);
            _soul.anchoredPosition = _topLeftSecondaryButton.RectTransform.anchoredPosition + soulOffset;

            while (!cancellationToken.IsCancellationRequested) {
                // Select
                if (input.Player.Z.WasPressedThisFrame()) {
                    selected.Value = true;
                    id.Value = id.Value;

                    _audioPlayer.PlayOneShot("sfx", "menu-select");
                    yield break;
                }

                // Cancel
                if (input.Player.X.WasPressedThisFrame()) {
                    selected.Value = false;

                    _audioPlayer.PlayOneShot("sfx", "menu-move");
                    yield break;
                }

                // Move
                if (input.Player.MoveRight.WasPressedThisFrame()) {
                    id.Value = id.Value.But(x: GetNextButtonId(id.Value.x, horizontalLength, false));
                }

                if (input.Player.MoveLeft.WasPressedThisFrame()) {
                    id.Value = id.Value.But(x: GetPreviousButtonId(id.Value.x, horizontalLength, false));
                }

                if (input.Player.MoveUp.WasPressedThisFrame()) {
                    id.Value = id.Value.But(y: GetNextButtonId(id.Value.y, verticalLength, false));
                }

                if (input.Player.MoveDown.WasPressedThisFrame()) {
                    id.Value = id.Value.But(y: GetPreviousButtonId(id.Value.y, verticalLength, false));
                }

                if (id.Value != previousId) {
                    secondaryButtons[previousId.x, previousId.y].SetSelected(false);
                    secondaryButtons[id.Value.x, id.Value.y].SetSelected(true);

                    _soul.anchoredPosition = secondaryButtons[id.Value.x, id.Value.y].RectTransform.anchoredPosition + soulOffset;

                    _audioPlayer.PlayOneShot("sfx", "menu-move");
                }

                previousId = id.Value;

                yield return Routine.NextFrame();
            }
        }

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
