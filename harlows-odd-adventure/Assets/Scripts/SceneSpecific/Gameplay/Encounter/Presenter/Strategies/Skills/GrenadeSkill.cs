using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Harlow.Gameplay.Encounters;
using Violoncello.Routines;

namespace Violoncello.Harlow.Gameplay {
    [CreateAssetMenu(fileName = "grenade-chara-skill", menuName = "Project/Skills/Chara/Grenade")]
    public class GrenadeSkill : Skill {
        [field: Header("Enemy targeted")]
        [field: SerializeField]
        public SoundConfig EffectSound { get; private set; }

        [field: SerializeField]
        public float MinDamage { get; private set; }

        [field: SerializeField]
        public float MaxDamage { get; private set; }

        public override SkillStrategy CreateStrategy(EncounterView view, EncounterModel model, SessionModel sessionModel, CharacterModel characterModel, AudioPlayer audioPlayer, EncounterAudioConfig audioConfig) {
            return new Strategy(view, model, sessionModel, characterModel, audioPlayer, audioConfig, this);
        }

        public class Strategy : SkillStrategy<GrenadeSkill> {
            public Strategy(EncounterView view, EncounterModel model, SessionModel sessionModel, CharacterModel characterModel, AudioPlayer audioPlayer, EncounterAudioConfig audioConfig, GrenadeSkill skill) 
                : base(view, model, sessionModel, characterModel, audioPlayer, audioConfig, skill) {
                
            }

            public override IEnumerator<Routine> PerformSkillRoutine(CancellationToken cancellationToken) {
                var awaiters = new List<RoutineAwaiter>();

                foreach (var enemy in Model.Enemies) {
                    AudioPlayer.PlayOneShot(Skill.EffectSound.Name);

                    awaiters.Add(Routine.Run(View.SkillAnimateAndDespawnOnEnemyOrderIdRoutine(0, enemy.OrderId, "grenade", cancellationToken)));

                    var damage = CharacterModel.GetTotalAttack() + 10;

                    DamageEnemy(enemy.OrderId, damage, CharacterModel, cancellationToken: cancellationToken);

                    yield return Routine.WaitForSeconds(0.3f);
                }

                yield return Routine.WaitForAll(awaiters);

                yield return Routine.WaitForSeconds(0.5f);

                yield return Routine.WaitForSubroutine(DisappearDeadEnemiesRoutine());

                Routine.Run(View.AnimateAndDespawnAllDamageDisplaysRoutine());
                Routine.Run(View.AnimateAndDespawnAllEffectPopups());
            }

            public override IEnumerator<Routine> SelectTargetRoutine(HeapContainer<bool> confirmedSelection, CancellationToken cancellationToken) {
                confirmedSelection.Value = true;

                yield break;
            }
        }
    }
}
