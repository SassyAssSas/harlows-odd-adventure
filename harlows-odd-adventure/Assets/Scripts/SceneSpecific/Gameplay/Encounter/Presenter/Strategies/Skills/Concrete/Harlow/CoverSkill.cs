using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Harlow.Gameplay.Encounters;
using Violoncello.Routines;

namespace Violoncello.Harlow.Gameplay {
    [CreateAssetMenu(fileName = "cover", menuName = "Project/Skills/Harlow/Cover")]
    public class CoverSkill : Skill {
        [SerializeField]
        private StatusEffectConfig _statusEffect;

        public override SkillStrategy CreateStrategy(EncounterView view, EncounterModel model, SessionModel sessionModel, CharacterModel characterModel, AudioPlayer audioPlayer, EncounterAudioConfig audioConfig) {
            return new Strategy(view, model, sessionModel, characterModel, audioPlayer, audioConfig, this);
        }

        public override bool BlockSelection(SessionModel sessionModel, EncounterModel encounterModel) {
            return encounterModel.PartyMembers.Count == 1;
        }

        public class Strategy : SkillStrategy<CoverSkill> {
            private int targetId;

            public Strategy(EncounterView view, EncounterModel model, SessionModel sessionModel, CharacterModel characterModel, AudioPlayer audioPlayer, EncounterAudioConfig audioConfig, CoverSkill skill) 
                : base(view, model, sessionModel, characterModel, audioPlayer, audioConfig, skill
            ) {
                
            }

            public override IEnumerator<Routine> PerformSkillRoutine(CancellationToken cancellationToken) {
                foreach (var partyMember in Model.PartyMembers) {
                    partyMember.StatusEffects.Remove(Effect.HarlowCover);
                }

                var target = Model.PartyMembers[targetId];
                target.StatusEffects.Add(Skill._statusEffect);

                View.BottomInfoPanel.UpdateContent();

                yield return Routine.WaitForSeconds(1f);
            }

            public override IEnumerator<Routine> SelectTargetRoutine(HeapContainer<bool> confirmedSelection, CancellationToken cancellationToken) {
                var selectedId = new HeapContainer<int>();

                yield return Routine.WaitForSubroutine(SelectPartyMemberRoutine(confirmedSelection, selectedId, CharacterModel, cancellationToken, canSelectFallen: true));

                targetId = selectedId;
            }

            public override string GetActionText() {
                var targetCharacterModel = Model.PartyMembers[targetId].CharacterModel;

                var name = targetCharacterModel.Config == CharacterModel.Config
                    ? "himself"
                    : targetCharacterModel.Name;

                var text = Skill.ActionText.Replace("{target}", name);

                return text;
            }
        }
    }
}
