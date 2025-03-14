using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Routines;
using Violoncello.Harlow.Global.UI;
using Zenject;

namespace Violoncello.Harlow.Gameplay {
    public class PartyMemberInteraction : PixelPerfectMonobehaviour, IInteractable {
        [SerializeField]
        private SoundConfig _partyEnterSound;

        [SerializeField]
        private Character _character;

        private AudioPlayer _audioPlayer;
        private Textbox _textbox;
        private PartyManager _partyManager;
        private SessionModel _sessionModel;

        [Inject]
        private void Construct(Textbox textbox, PartyManager party, AudioPlayer audioPlayer, SessionModel sessionModel) {
            _textbox = textbox;
            _partyManager = party;
            _audioPlayer = audioPlayer;
            _sessionModel = sessionModel;
        }

        [SerializeField]
        private Dialogue _dialogue;

        public IEnumerator<Routine> PerformInteractionRoutine(CancellationToken cancellationToken = default) {
            if (_sessionModel.PartyMembers.Count == 3) {
                yield break;
            }

            _textbox.Show();

            yield return Routine.WaitForSubroutine(_textbox.PlayDialogue(_dialogue, cancellationToken));

            var line = new DialogueLine(new TextLine($"* {_character.Name} joined the party!", 3));

            _audioPlayer.PauseBackgroundMusic();

            var audioRoutineAwaiter = Routine.Run(_audioPlayer.PlayOneShotRoutine(_partyEnterSound.Name)); ;

            yield return Routine.WaitForSubroutine(_textbox.DisplayLineRoutine(line, cancellationToken, false, false));

            _sessionModel.PartyMembers.Add(new(_character) { Health = 20, Mana = 100 });
            _partyManager.AddFollower(_character);

            yield return Routine.WaitUntil(() => audioRoutineAwaiter.IsComplete);

            _textbox.Hide();

            _audioPlayer.SoftResumeBackgroundMusic();
        }
    }
}
