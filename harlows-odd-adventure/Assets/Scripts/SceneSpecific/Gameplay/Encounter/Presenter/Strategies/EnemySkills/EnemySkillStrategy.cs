using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using UnityEngine.Assertions;
using Violoncello.Routines;

namespace Violoncello.Harlow.Gameplay.Encounters {
    public abstract class EnemySkillStrategy {
        protected EncounterView View { get; private set; }
        protected EncounterModel Model { get; private set; }
        protected SessionModel SessionModel { get; private set; }
        protected EnemyModel EnemyModel { get; private set; }
        protected AudioPlayer AudioPlayer { get; private set; }

        public bool IsInitialized { get; private set; }

        public void Initialize(EncounterView view, EncounterModel model, SessionModel sessionModel, EnemyModel enemyModel, AudioPlayer audioPlayer) {
            Assert.IsNotNull(view, $"Provided {nameof(EncounterView)} was null.");
            Assert.IsNotNull(model, $"Provided {nameof(EncounterModel)} was null.");
            Assert.IsNotNull(sessionModel, $"Provided {nameof(SessionModel)} was null.");
            Assert.IsNotNull(enemyModel, $"Provided {nameof(EnemyModel)} was null.");
            Assert.IsNotNull(audioPlayer, $"Provided {nameof(AudioPlayer)} was null.");

            IsInitialized = true;
            
            View = view;
            Model = model;
            SessionModel = sessionModel;
            EnemyModel = enemyModel;
            AudioPlayer = audioPlayer;
        }

        public IEnumerator<Routine> PerformRoutine(CancellationToken cancellationToken) {
            if (!IsInitialized) {
                Debug.LogError($"EnemySkillStrategy wasn't initialized.");
                yield break;
            }

            SelectTargets();

            View.Textbox.Text.SetNarrationText(GetUsageText(), true);

            yield return Routine.WaitForSubroutine(OnPerformRoutine(cancellationToken));

            yield return Routine.WaitForSeconds(0.1f);

            View.Textbox.Text.Clear();
        }
        
       
        protected abstract void SelectTargets();
        protected abstract IEnumerator<Routine> OnPerformRoutine(CancellationToken cancellationToken);
        protected abstract string GetUsageText();
    }
}
