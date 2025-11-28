using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Harlow.Gameplay.Encounters;
using Violoncello.Routines;

namespace Violoncello.Harlow.Gameplay {
    public class BarrierSkill : Skill {
        public override SkillStrategy CreateStrategy(EncounterView view, EncounterModel model, SessionModel sessionModel, CharacterModel characterModel, AudioPlayer audioPlayer, EncounterAudioConfig audioConfig) {
            return new Strategy(view, model, sessionModel, characterModel, audioPlayer, audioConfig, this);
        }

        public class Strategy : SkillStrategy<BarrierSkill> {
            public Strategy(
                EncounterView view,
                EncounterModel model,
                SessionModel sessionModel, 
                CharacterModel characterModel, 
                AudioPlayer audioPlayer, 
                EncounterAudioConfig audioConfig, 
                BarrierSkill skill
                ) : base(view, model, sessionModel, characterModel, audioPlayer, audioConfig, skill)
            {
                
            }

            public override IEnumerator<Routine> PerformSkillRoutine(CancellationToken cancellationToken) {
                yield break;
            }

            public override IEnumerator<Routine> SelectTargetRoutine(HeapContainer<bool> confirmedSelection, CancellationToken cancellationToken) {
                yield break;
            }
        }
    }
}
