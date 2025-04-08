using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Harlow.Gameplay.Encounters;
using Violoncello.Harlow.Global.UI;
using Violoncello.Routines;

namespace Violoncello.Harlow.Gameplay {
    [CreateAssetMenu(fileName = "rage-bait-harlow-skill", menuName = "Project/Skills/Harlow/Rage Bait")]
    public class RageBaitSkill : Skill {
        [field: SerializeField]
        public SoundConfig EffectSound { get; private set; }

        [field: SerializeField]
        public Sprite Icon { get; private set; }

        [field: SerializeField]
        public DialogueLine Insult { get; private set; }

        public override SkillStrategy CreateStrategy(EncounterView view, EncounterModel model, SessionModel sessionModel, CharacterModel characterModel, AudioPlayer audioPlayer, EncounterAudioConfig audioConfig) {
            return new Strategy(view, model, sessionModel, characterModel, audioPlayer, audioConfig, this);
        }

        private class Strategy : SkillStrategy<RageBaitSkill> {
            public Strategy(EncounterView view, EncounterModel model, SessionModel sessionModel, CharacterModel characterModel, AudioPlayer audioPlayer, EncounterAudioConfig audioConfig, RageBaitSkill skill) 
                : base(view, model, sessionModel, characterModel, audioPlayer, audioConfig, skill) {
                
            }

            public override IEnumerator<Routine> PerformSkillRoutine(CancellationToken cancellationToken) {
                yield return Routine.WaitForSubroutine(View.Textbox.Text.TypeDialogueLineRoutine(Skill.Insult, true, cancellationToken));


            }

            public override IEnumerator<Routine> SelectTargetRoutine(HeapContainer<bool> confirmedSelection, CancellationToken cancellationToken) {
                confirmedSelection.Value = true;

                yield break;
            }
        }
    }
}
