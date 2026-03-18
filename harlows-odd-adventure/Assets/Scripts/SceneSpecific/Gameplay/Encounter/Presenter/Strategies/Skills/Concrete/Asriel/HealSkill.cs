using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Harlow.Gameplay.Encounters;
using Violoncello.Routines;

namespace Violoncello.Harlow.Gameplay {
    [CreateAssetMenu(fileName = "heal-prayer-asriel-skill", menuName = "Project/Skills/Asriel/Heal")]
    public class HealSkill : Skill {
        [SerializeField]
        private float _healPercentage;

        [SerializeField]
        private SoundConfig _healSound;

        protected override void OnValidate() {
            base.OnValidate();

            _healPercentage = Mathf.Clamp01(_healPercentage);
        }

        public override SkillStrategy CreateStrategy(EncounterView view, EncounterModel model, SessionModel sessionModel,CharacterModel characterModel, AudioPlayer audioPlayer, EncounterAudioConfig audioConfig) {
            return new Strategy(view, model, sessionModel, characterModel, audioPlayer, audioConfig, this);
        }

        public class Strategy : SkillStrategy<HealSkill> {
            public Strategy(EncounterView view, EncounterModel model, SessionModel sessionModel, CharacterModel characterModel, AudioPlayer audioPlayer, EncounterAudioConfig audioConfig, HealSkill skill) : base(view, model, sessionModel, characterModel, audioPlayer, audioConfig, skill) {
                
            }

            public override IEnumerator<Routine> PerformSkillRoutine(CancellationToken cancellationToken) {
                foreach (var characterModel in SessionModel.PartyMembers) {
                    if (characterModel.Health == 0) {
                        continue;
                    }

                    var healAmount = Mathf.RoundToInt(characterModel.MaxHealth * Skill._healPercentage);

                    characterModel.Health = Mathf.Clamp(characterModel.Health + healAmount, 0, characterModel.MaxHealth);
                }    
                
                View.BottomInfoPanel.UpdateContent();

                AudioPlayer.PlayOneShot(Skill._healSound.Name);

                yield return Routine.WaitForSeconds(1f);
            }

            public override IEnumerator<Routine> SelectTargetRoutine(HeapContainer<bool> confirmedSelection, CancellationToken cancellationToken) {
                confirmedSelection.Value = true;

                yield break;
            }
        }
    }
}
