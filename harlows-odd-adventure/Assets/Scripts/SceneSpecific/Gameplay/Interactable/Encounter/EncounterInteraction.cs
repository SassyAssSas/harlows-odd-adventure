using System;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Harlow.Global.UI;
using Violoncello.Harlow.Gameplay.Encounters;
using Violoncello.Routines;
using Zenject;

namespace Violoncello.Harlow.Gameplay {
    public abstract class EncounterInteraction<TDerived> : PixelPerfectMonobehaviour, IInteractable where TDerived : EncounterInteraction<TDerived> {
        [SerializeField]
        private bool _canFlee;

        [SerializeField]
        private bool _requireConfirmation;

        [SerializeField]
        private DialogueLine _confirmation;

        [SerializeField]
        private EncounterStrategy _encounter;

        private Textbox _textbox;
        protected Textbox Textbox => _textbox;

        private EncounterStarter _encounterStarter;

        public event Action<TDerived> OnVictory;

        [Inject]
        private void Construct(Textbox textbox, EncounterStarter encounterStarter) {
            _textbox = textbox;
            _encounterStarter = encounterStarter;
        }

        protected abstract IEnumerator<Routine> OnEncounterFinished(EncounterResult result, CancellationToken cancellationToken);

        public IEnumerator<Routine> PerformInteractionRoutine(Player player, CancellationToken cancellationToken = default) {
            _textbox.Show();

            yield return Routine.WaitForSubroutine(_textbox.DisplayLineRoutine(_confirmation, cancellationToken));

            var customSounds = new Func<int, CustomSound>((id) => id == 0 ? CustomSound.NoSound : CustomSound.DefaultSound);
            
            var question = new DialogueQuestion(string.Empty, 1, "Yes", "No");
            var selectedId = new HeapContainer<int>();

            yield return Routine.NextFrame();

            yield return Routine.WaitForSubroutine(_textbox.DisplayQuestionRoutine(question, selectedId, cancellationToken, customSounds));

            _textbox.Hide();

            if (selectedId.Value == 1) {
                yield break;
            }

            var result = new HeapContainer<EncounterResult>();

            yield return Routine.WaitForSubroutine(_encounterStarter.ForceStartEncounterRoutine(_encounter, result, canFlee: _canFlee, cancellationToken: cancellationToken));

            if (result.Value == EncounterResult.Victory) {
                OnVictory?.Invoke(this as TDerived);
            }

            yield return Routine.WaitForSubroutine(OnEncounterFinished(result, cancellationToken));
        }
    }
}
