using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Harlow.Gameplay.Encounters;
using Violoncello.Routines;

namespace Violoncello.Harlow.Gameplay {
    [CreateAssetMenu(fileName = "attack-up", menuName = "Project/Skills/Asriel/Attack UP")]
    public class AttackUpSkill : Skill {
        [SerializeField]
        private SoundConfig _sound;

        [SerializeField]
        private StatusEffectConfig _statusEffect;

        public override SkillStrategy CreateStrategy(EncounterView view, EncounterModel model, SessionModel sessionModel, CharacterModel characterModel, AudioPlayer audioPlayer, EncounterAudioConfig audioConfig) {
            return new Strategy(view, model, sessionModel, characterModel, audioPlayer, audioConfig, this);
        }

        public class Strategy : SkillStrategy<AttackUpSkill> {
            private int targetId;

            public Strategy(EncounterView view, EncounterModel model, SessionModel sessionModel, CharacterModel characterModel, AudioPlayer audioPlayer, EncounterAudioConfig audioConfig, AttackUpSkill skill)
                : base(view, model, sessionModel, characterModel, audioPlayer, audioConfig, skill) {
            }

            public override IEnumerator<Routine> PerformSkillRoutine(CancellationToken cancellationToken) {
                var target = Model.PartyMembers.GetAtOrderId(targetId);
                target.StatusEffects.Add(Skill._statusEffect);

                AudioPlayer.PlayOneShot(Skill._sound.Name);

                View.Stats.UpdateContent();

                yield return Routine.WaitForSeconds(1f);
            }

            public override IEnumerator<Routine> SelectTargetRoutine(HeapContainer<bool> confirmedSelection, CancellationToken cancellationToken) {
                var selectedId = new HeapContainer<int>();

                yield return Routine.WaitForSubroutine(SelectPartyMemberRoutine(confirmedSelection, selectedId, cancellationToken));

                targetId = selectedId;
            }

            public override string GetUsageText() {
                var targetCharacterModel = Model.PartyMembers.GetAtOrderId(targetId).CharacterModel;

                var name = targetCharacterModel.Config == CharacterModel.Config
                    ? "himself"
                    : targetCharacterModel.Name;

                var text = Skill.UsageText.Replace("{target}", name);

                return text;
            }
        }
    }
}
