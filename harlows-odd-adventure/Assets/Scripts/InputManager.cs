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
        private Dialogue _testDialogue;

        private void Awake() {
            _player.OnHitInteractableObject += OnPlayerHitInteraction;
        }

        private void OnDestroy() {
            _player.OnHitInteractableObject -= OnPlayerHitInteraction;
        }

        private IEnumerator Start() {
            _musicPlayer.Play();

            yield return new WaitForSeconds(1f);

            Routine.Run(InteractionRoutine(_testDialogue));
        }

        private void OnPlayerHitInteraction(Player sender, InteractableObject interactableObject) {
            Routine.Run(InteractionRoutine(interactableObject.Dialogue));
        }

        private IEnumerator<Routine> InteractionRoutine(Dialogue dialogue) {
            _player.DisableInput();
            _musicPlayer.EaseToDialogueVolume();

            yield return new Routine(_textBox.PlayDialogue(dialogue));

            _player.EnableInput();
            _musicPlayer.EaseToDefaultVolume();
        }
    }
}
