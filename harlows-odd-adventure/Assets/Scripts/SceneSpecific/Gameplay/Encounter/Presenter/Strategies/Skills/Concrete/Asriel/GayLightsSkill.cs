using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Routines;

namespace Violoncello.Harlow.Gameplay.Encounters {
    [CreateAssetMenu(fileName = "gay-lights", menuName = "Project/Skills/Asriel/Gay Lights")]
    public class GayLightsSkill : Skill {
        [Header("Effect")]
        [SerializeField]
        private StatusEffectConfig _statusEffect;

        [SerializeField]
        private float _statusEffectChance;

        [SerializeField]
        private GayLightsSkillView _skillView;

        [SerializeField]
        private Sprite _effectPopup;

        [Header("Sounds")]
        [SerializeField]
        private SoundConfig _sound;

        public override SkillStrategy CreateStrategy(EncounterView view, EncounterModel model, SessionModel sessionModel, CharacterModel characterModel, AudioPlayer audioPlayer, EncounterAudioConfig audioConfig) {
            return new Strategy(view, model, sessionModel, characterModel, audioPlayer, audioConfig, this);
        }

        public class Strategy : SkillStrategy<GayLightsSkill> {
            private int targetEnemyFixedId = 0;

            public Strategy(EncounterView view, EncounterModel model, SessionModel sessionModel, CharacterModel characterModel, AudioPlayer audioPlayer, EncounterAudioConfig audioConfig, GayLightsSkill skill) : base(view, model, sessionModel, characterModel, audioPlayer, audioConfig, skill) {

            }

            public override IEnumerator<Routine> PerformSkillRoutine(CancellationToken cancellationToken) {
                AudioPlayer.PlayOneShot(Skill._sound.Name);

                yield return Routine.WaitForSubroutine(View.SkillViewInstantiateAnimateAndDestroyOnEnemyFixedIdRoutine(Skill._skillView, targetEnemyFixedId, cancellationToken));

                var popup = View.SpawnEffectPopupOnEnemyFixedId(0, targetEnemyFixedId);
                var enemyModel = Model.Enemies.GetAtFixedId(targetEnemyFixedId);

                if (enemyModel.Level > CharacterModel.Level) {
                    yield return Routine.WaitForSubroutine(popup.StackDeflectedRoutine(cancellationToken));
                }
                else {
                    if (enemyModel.Level > CharacterModel.Level) {
                        yield return Routine.WaitForSubroutine(popup.StackDeflectedRoutine(cancellationToken));
                    }
                    else {
                        if (RandomEx.Roll(Skill._statusEffectChance)) {
                            enemyModel.StatusEffects.Add(Skill._statusEffect);
                            View.EffectIconViews.GetAtFixedId(targetEnemyFixedId).Reinitialize(enemyModel.StatusEffects);

                            yield return Routine.WaitForSubroutine(popup.StackEffectRoutine(Skill._effectPopup, cancellationToken));
                        }
                        else {
                            yield return Routine.WaitForSubroutine(popup.StackNoEffectRoutine(cancellationToken));
                        }
                    }
                }

                yield return Routine.WaitForSeconds(1f, cancellationToken);

                Routine.Run(View.AnimateAndDespawnAllEffectPopupsRoutine());
            }

            public override IEnumerator<Routine> SelectTargetRoutine(HeapContainer<bool> confirmedSelection, CancellationToken cancellationToken) {
                var selectedId = new HeapContainer<int>();

                yield return Routine.WaitForSubroutine(SelectEnemyFixedIdRoutine(confirmedSelection, selectedId, cancellationToken));

                if (confirmedSelection) {
                    targetEnemyFixedId = selectedId.Value;
                }
            }
        }
    }
}
