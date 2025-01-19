using UnityEngine;
using System.Collections;
using Violoncello.Routines;
using System.Collections.Generic;

namespace Violoncello.Bluename {
    public class InputManager : MonoBehaviour {
        [SerializeField]
        private Player _player;

        [SerializeField]
        private TextBox _textBox;

        [SerializeField]
        private MusicPlayer _musicPlayer;

        [SerializeField]
        private Cover _cover;

        [SerializeField]
        private Dialogue _testDialogue;

        private void Awake() {
            _player.OnHitInteractableObject += OnPlayerHitInteraction;
        }

        private void OnDestroy() {
            _player.OnHitInteractableObject -= OnPlayerHitInteraction;
        }

        private void Start() {
            Routine.Run(StartRoutine);
        }

        private IEnumerator<Routine> StartRoutine() {
            yield return Routine.WaitForSeconds(0.2f);

            _cover.Hide(1.5f);

            _musicPlayer.SetVolume(0f);
            _musicPlayer.Play();

            yield return Routine.WaitForSeconds(0.5f);

            yield return Routine.WaitForSubroutine(_musicPlayer.EaseToDefaultVolumeRoutine());

            yield return Routine.WaitForSeconds(0.75f);

            Routine.Run(InteractionRoutine(_testDialogue));
        }

        private void OnPlayerHitInteraction(Player sender, InteractableObject interactableObject) {
            Routine.Run(InteractionRoutine(interactableObject.Dialogue));
        }

        private IEnumerator<Routine> InteractionRoutine(Dialogue dialogue) {
            _player.DisableInput();
            _musicPlayer.EaseToDialogueVolume();

            yield return Routine.WaitForSubroutine(_textBox.PlayDialogue(dialogue));

            _player.EnableInput();

            _musicPlayer.EaseToDefaultVolume();
        }
    }
}
