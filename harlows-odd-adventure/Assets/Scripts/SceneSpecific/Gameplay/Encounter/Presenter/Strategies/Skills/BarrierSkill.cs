using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Harlow.Gameplay.Encounters;
using Violoncello.Routines;

namespace Violoncello.Harlow.Gameplay {
    [CreateAssetMenu(fileName = "barrier-asriel-skill", menuName = "Project/Skills/Asriel/Barrier")]
    public class BarrierSkill : Skill {
        [SerializeField]
        private SoundConfig _sound;

        public override SkillStrategy CreateStrategy(EncounterView view, EncounterModel model, SessionModel sessionModel, CharacterModel characterModel, AudioPlayer audioPlayer, EncounterAudioConfig audioConfig) {
            return new Strategy(view, model, sessionModel, characterModel, audioPlayer, audioConfig, this);
        }

        public class Strategy : SkillStrategy<BarrierSkill> {
            private int selectedPartyMemberId;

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
                var target = Model.PartyMembers.GetAtOrderId(selectedPartyMemberId);
                target.StatusEffects.Add(Skill.StatusEffect);

                AudioPlayer.PlayOneShot(Skill._sound.Name);

                View.Stats.UpdateContent();

                yield return Routine.WaitForSeconds(1f);
            }

            public override IEnumerator<Routine> SelectTargetRoutine(HeapContainer<bool> confirmedSelection, CancellationToken cancellationToken) {
                var selectedId = new HeapContainer<int>();

                yield return Routine.WaitForSubroutine(SelectPartyMemberRoutine(confirmedSelection, selectedId, cancellationToken));

                selectedPartyMemberId = selectedId;
            }

            public override string GetUsageText() {
                var name = Model.PartyMembers.GetAtOrderId(selectedPartyMemberId).CharacterModel.Name;
                var text = Skill.UsageText.Replace("{target}", name);

                return text;
            }
        }
    }
}
