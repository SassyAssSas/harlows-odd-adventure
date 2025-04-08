using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Harlow.Gameplay.Encounters;
using Violoncello.Routines;

namespace Violoncello.Harlow.Gameplay {
    [CreateAssetMenu(fileName = "heal-prayer-asriel-skill", menuName = "Project/Skills/Asriel/Heal")]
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
            return new Strategy(view, model, sessionModel, characterModel, audioPlayer, audioConfig, this);
        }

        public class Strategy : SkillStrategy<HealSkill> {
            private int selectedPartyMemberId;

            public Strategy(EncounterView view, EncounterModel model, SessionModel sessionModel, CharacterModel characterModel, AudioPlayer audioPlayer, EncounterAudioConfig audioConfig, HealSkill skill) : base(view, model, sessionModel, characterModel, audioPlayer, audioConfig, skill) {
                
            }

            public override IEnumerator<Routine> PerformSkillRoutine(CancellationToken cancellationToken) {
                var characterModel = SessionModel.PartyMembers[selectedPartyMemberId];

                var healAmount = Mathf.RoundToInt(characterModel.MaxHealth * Skill.HealPercentage);

                characterModel.Health = Mathf.Clamp(characterModel.Health + healAmount, 0, characterModel.MaxHealth);
                View.Stats.UpdateContent();

                AudioPlayer.PlayOneShot(Skill.HealSound.Name);

                yield return Routine.WaitForSeconds(1f);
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
