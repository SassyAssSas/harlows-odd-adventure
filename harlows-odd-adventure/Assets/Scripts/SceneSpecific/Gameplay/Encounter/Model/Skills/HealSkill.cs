using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Harlow.Gameplay.Encounters;
using Violoncello.Routines;

namespace Violoncello.Harlow.Gameplay {
    [CreateAssetMenu(fileName = "heal-skill", menuName = "Project/Skills/Heal")]
    public class HealSkill : Skill {
        [field: SerializeField]
        public float HealPercentage { get; set; }

        [field: SerializeField]
        public SoundConfig HealSound;

        protected override void OnValidate() {
            base.OnValidate();

            HealPercentage = Mathf.Clamp01(HealPercentage);
        }

        public override SkillStrategy CreateStrategy(EncounterView view, EncounterModel model, SessionModel sessionModel,CharacterModel characterModel, AudioPlayer audioPlayer, EncounterAudioConfig audioConfig) {
            throw new System.NotImplementedException();
        }

        public class Strategy : SkillStrategy<HealSkill> {
            private int selectedPartyMemberId;

            public Strategy(EncounterView view, EncounterModel model, SessionModel sessionModel, CharacterModel characterModel, AudioPlayer audioPlayer, EncounterAudioConfig audioConfig, HealSkill skill) : base(view, model, sessionModel, characterModel, audioPlayer, audioConfig, skill) {
                
            }

            public override IEnumerator<Routine> PerformSkillRoutine(CancellationToken cancellationToken) {
                var characterModel = SessionModel.PartyMembers[selectedPartyMemberId];

                var healAmount = Mathf.RoundToInt(characterModel.MaxHealth * Skill.HealPercentage);

                characterModel.Health = Mathf.Clamp(characterModel.Health + healAmount, 0, characterModel.MaxHealth);

                AudioPlayer.PlayOneShot(Skill.HealSound.Name);

                yield break;
            }

            public override IEnumerator<Routine> SelectTargetRoutine(HeapContainer<bool> confirmedSelection, CancellationToken cancellationToken) {
                var selectedId = new HeapContainer<int>();

                yield return Routine.WaitForSubroutine(SelectPartyMemberRoutine(confirmedSelection, selectedId, cancellationToken));

                if (!confirmedSelection) {
                    yield break;
                }

                selectedPartyMemberId = selectedId.Value;
            }
        }
    }
}
