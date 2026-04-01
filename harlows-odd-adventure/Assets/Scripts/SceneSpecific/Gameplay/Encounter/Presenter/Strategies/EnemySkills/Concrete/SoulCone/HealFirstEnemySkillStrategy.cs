using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Routines;

namespace Violoncello.Harlow.Gameplay.Encounters {
    [CreateAssetMenu(fileName = "heal-first-enemy", menuName = "Project/Skills/Enemy/Soul Cone/Heal First Enemy")]
    public class HealFirstEnemySkillStrategy : EnemySkill {
        [SerializeField]
        private Sprite _maxIcon;

        [SerializeField]
        private SoundConfig _sound;

        public override EnemySkillStrategy CreateEnemySkillStrategy() {
            return new Strategy(this);
        }

        public class Strategy : EnemySkillStrategy {
            private HealFirstEnemySkillStrategy _skill;

            public Strategy(HealFirstEnemySkillStrategy skill) {
                _skill = skill;
            }

            protected override string GetUsageText() {
                return _skill.UsageText.Replace("{user}", EnemyModel.Name)
                                       .Replace("{target}", Model.Enemies.GetAtOrderId(0).Name);
            }

            protected override IEnumerator<Routine> OnPerformRoutine(CancellationToken cancellationToken) {
                AudioPlayer.PlayOneShot(_skill._sound.Name);

                Model.Enemies.GetAtOrderId(0).Heal();

                var popup = View.SpawnEffectPopupOnEnemyOrderId(0, 0);

                yield return Routine.WaitForSubroutine(popup.StackEffectRoutine(_skill._maxIcon, cancellationToken));

                yield return Routine.WaitForSeconds(1f, cancellationToken);

                Routine.Run(View.AnimateAndDespawnAllEffectPopupsRoutine());
            }

            protected override void SelectTargets() {
                // Target id is always 0
            }
        }
    }
}
