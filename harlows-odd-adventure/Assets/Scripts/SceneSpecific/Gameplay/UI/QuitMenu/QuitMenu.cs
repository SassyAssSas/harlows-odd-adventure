using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Harlow.Global.UI;
using Violoncello.Routines;
using Zenject;

namespace Violoncello.Harlow.Gameplay {
    [RequireComponent(typeof(CanvasGroup))]
    public class QuitMenu : PixelPerfectRectTransform {
        [SerializeField, GetComponent]
        private CanvasGroup _canvasGroup;

        [SerializeField]
        private ListButtonSelector _buttonSelector;

        [SerializeField]
        private RectTransform _soul;

        [SerializeField]
        private Vector2 _soulDefaultPosition;

        [SerializeField]
        private SoundConfig _menuMoveSound;

        private AudioPlayer _audioPlayer;

        private InputService input;

        [Inject]
        private void Construct(AudioPlayer audioPlayer) {
            _audioPlayer = audioPlayer;
        }

        protected override void Awake() {
            base.Awake();

            input = new();
        }

        private void Start() {
            _buttonSelector.SetButtonsContent(2, (id, button) => {
                ((TextButton)button).Text = id == 0
                    ? "Yes"
                    : "No";
            });
        }

        private void OnEnable() {
            input.Enable();
        }

        private void OnDisable() {
            input.Disable();
        }

        private void OnDestroy() {
            input.Disable();
            input.Dispose();
        }

        public IEnumerator<Routine> TryBrowseRoutine(HeapContainer<bool> wantsToQuit, CancellationToken cancellationToken = default) {
            if (!input.Player.ESC.inProgress) {
                yield break;
            }

            _audioPlayer.PlayOneShot(_menuMoveSound.Name);
            _soul.anchoredPosition = _soulDefaultPosition;
            _soul.gameObject.SetActive(true);

            _canvasGroup.alpha = 1f;

            var confirmedSelection = new HeapContainer<bool>();
            var selectedId = new HeapContainer<int>();

            yield return Routine.WaitForSubroutine(SelectFirstButtonId(confirmedSelection, selectedId, cancellationToken));

            if (confirmedSelection) {
                yield return Routine.WaitForSubroutine(_buttonSelector.SelectButtonRoutine(confirmedSelection, selectedId, cancellationToken));
            }

            if (confirmedSelection) {
                wantsToQuit.Value = selectedId.Value == 0;
            }
            
            _canvasGroup.alpha = 0f;
        }

        private IEnumerator<Routine> SelectFirstButtonId(HeapContainer<bool> confirmedSelection, HeapContainer<int> selectedId, CancellationToken cancellationToken) {
            while (!cancellationToken.IsCancellationRequested) {
                if (input.Player.X.inProgress || input.Player.C.inProgress) {
                    confirmedSelection.Value = false;
                    break;
                }

                if (input.Player.MoveLeft.inProgress) {
                    _audioPlayer.PlayOneShot(_menuMoveSound.Name);

                    confirmedSelection.Value = true;
                    selectedId.Value = 0;
                    break;
                }

                if (input.Player.MoveRight.inProgress) {
                    _audioPlayer.PlayOneShot(_menuMoveSound.Name);

                    confirmedSelection.Value = true;
                    selectedId.Value = 1;
                    break;
                }

                yield return Routine.NextFrame();
            }
        }
    }
}
