using System.Collections.Generic;
using System.Linq;
using System.Threading;
using UnityEngine;
using Violoncello.Harlow.Global.UI;
using Violoncello.Routines;

namespace Violoncello.Harlow.Gameplay.Encounters {
    public abstract class SkillStrategy {
        protected EncounterView View { get; private set; }
        protected EncounterModel Model { get; private set; }
        protected SessionModel SessionModel { get; private set; }
        protected CharacterModel CharacterModel { get; private set; }
        protected AudioPlayer AudioPlayer { get; private set; }
        protected EncounterAudioConfig AudioConfig { get; private set; }

        public SkillStrategy(EncounterView view, EncounterModel model, SessionModel sessionModel, CharacterModel characterModel, AudioPlayer audioPlayer, EncounterAudioConfig audioConfig) {
            View = view;
            Model = model;
            SessionModel = sessionModel;
            CharacterModel = characterModel;
            AudioPlayer = audioPlayer;
            AudioConfig = audioConfig;
        }

        public abstract Skill GetSkill();

        public abstract IEnumerator<Routine> SelectTargetRoutine(HeapContainer<bool> confirmedSelection, CancellationToken cancellationToken);
        public abstract IEnumerator<Routine> PerformSkillRoutine(CancellationToken cancellationToken);
        
        public abstract string GetActionText();
       // public abstract string GetResultText();

        public abstract bool AppendResultText { get; }
        
        protected IEnumerator<Routine> SelectPartyMemberRoutine(HeapContainer<bool> confirmedSelection, HeapContainer<int> selectedId, CancellationToken cancellationToken, bool canSelectFallen = false) {
            View.Textbox.PartyMemberButtonSelector.SetButtonsContent(SessionModel.PartyMembers.Count, (id, button) => {
                ((TextButton)button).Text = SessionModel.PartyMembers[id].Name;
            });

            var blockCondition = new System.Func<int, bool>((id) => {
                if (canSelectFallen) {
                    return false;
                }

                return Model.PartyMembers[id].CharacterModel.Health == 0;
            });

            yield return Routine.WaitForSubroutine(View.Textbox.PartyMemberButtonSelector.SelectButtonRoutine(
                confirmedSelection: confirmedSelection,
                selectedContentId: selectedId,
                cancellationToken: cancellationToken,
                hideSelfAfterSelection: true,
                blockSelectionCondition: blockCondition
            ));
        }

        protected IEnumerator<Routine> SelectPartyMemberRoutine(HeapContainer<bool> confirmedSelection, HeapContainer<int> selectedId, CharacterModel exclusion, CancellationToken cancellationToken, bool canSelectFallen = false) {
            var filteredMembers = new DoubleIdCollection<CharacterModel>();

            for (int i = 0; i < SessionModel.PartyMembers.Count; i++) {
                if (SessionModel.PartyMembers[i].Config == exclusion.Config) {
                    continue;
                }

                filteredMembers.Add(i, SessionModel.PartyMembers[i]);
            }   
        
            View.Textbox.PartyMemberButtonSelector.SetButtonsContent(filteredMembers.Count, (id, button) => {
                ((TextButton)button).Text = filteredMembers.GetAtOrderId(id).Name;
            });

            var blockCondition = new System.Func<int, bool>((id) => {
                if (canSelectFallen) {
                    return false;
                }

                return filteredMembers.GetAtOrderId(id).Health == 0;
            });

            yield return Routine.WaitForSubroutine(View.Textbox.PartyMemberButtonSelector.SelectButtonRoutine(
                confirmedSelection: confirmedSelection,
                selectedContentId: selectedId,
                cancellationToken: cancellationToken,
                hideSelfAfterSelection: true,
                blockSelectionCondition: blockCondition
            ));

            if (confirmedSelection) {
                selectedId.Value = filteredMembers.GetAtOrderIdWithMeta(selectedId).FixedId;
            }
        }

        protected IEnumerator<Routine> SelectEnemyFixedIdRoutine(HeapContainer<bool> confirmedSelection, HeapContainer<int> selectedFixedId, CancellationToken cancellationToken) {
            var fixedIds = Model.Enemies.Select(p => p.FixedId);

            View.Textbox.EnemyButtonSelector.SetButtonsContent(Model.Enemies.Count, (id, button) => {
                var enemyModel = Model.Enemies.GetAtOrderId(id);

                var name = enemyModel.Name.Length > 18
                    ? enemyModel.ShortName
                    : enemyModel.Name;

                ((EncounterEnemyButton)button).Initialize(name, (float)enemyModel.Health / enemyModel.MaxHealth, enemyModel.Level, enemyModel.Level > CharacterModel.Level);
            });

            var selectedButtonId = new HeapContainer<int>();

            yield return Routine.WaitForSubroutine(View.Textbox.EnemyButtonSelector.SelectButtonRoutine(
                confirmedSelection: confirmedSelection,
                selectedContentId: selectedButtonId,
                cancellationToken: cancellationToken,
                hideSelfAfterSelection: true
            ));

            selectedFixedId.Value = fixedIds.ElementAt(selectedButtonId);
        }

        protected void DamageEnemyAtFixedId(int enemyFixedId, int damage, CharacterModel attacker, bool accountEnemyDefense = true, CancellationToken cancellationToken = default) {
            var enemyModel = Model.Enemies.GetAtFixedId(enemyFixedId);

            if (accountEnemyDefense) {
                damage -= enemyModel.Defense;

                if (attacker.Level >= enemyModel.Level) {
                    damage = Mathf.CeilToInt(damage * Mathf.Clamp01(1f - 0.75f * (enemyModel.Level - attacker.Level)));
                }
            }
            
            if (damage < 0) {
                damage = 0;
            }

            var startFilling = (float)enemyModel.Health / enemyModel.MaxHealth;

            enemyModel.Health = Mathf.Max(enemyModel.Health - damage, 0);

            var targetFilling = (float)enemyModel.Health / enemyModel.MaxHealth;

            if (!View.DamageViews.ContainsFixedId(enemyFixedId)) {
                View.SpawnDamageDisplayOnEnemyFixedId(enemyFixedId, startFilling, enemyFixedId);
            }

            if (damage == 0) {
                View.DamageViews.GetAtFixedId(enemyFixedId).StackBlockedValue(attacker.AssociatedColor, targetFilling);
            }
            else {
                View.DamageViews.GetAtFixedId(enemyFixedId).StackDamageValue(damage, attacker.AssociatedColor, targetFilling);
            }
        }

        protected IEnumerator<Routine> DisappearDeadEnemiesRoutine() {
            var enemiesToRemoveFixedIds = new List<int>();

            foreach (var element in Model.Enemies) {
                if (element.Item.Health <= 0) {
                    enemiesToRemoveFixedIds.Add(element.FixedId);
                }
            }

            var awaiters = new List<RoutineAwaiter>();

            foreach (var enemyFixedId in enemiesToRemoveFixedIds) {
                Model.Enemies.RemoveAtFixedId(enemyFixedId);
                awaiters.Add(Routine.Run(View.DespawnEnemyAnimatedRoutine(enemyFixedId)));
                View.DespawnEffectIconGroup(enemyFixedId);
            }

            if (enemiesToRemoveFixedIds.Count != 0 && AudioConfig.DeathScreams.Length != 0) {
                var screamId = Random.Range(0, AudioConfig.DeathScreams.Length);

                AudioPlayer.PlayOneShot(AudioConfig.DeathScreams[screamId].Name);
            }

            yield return Routine.WaitForAll(awaiters);
        }
    }
    
    public abstract class SkillStrategy<T> : SkillStrategy where T : Skill {
        protected T Skill { get; private set; }

        public override bool AppendResultText => Skill.AppendResultText;

        public SkillStrategy(
            EncounterView view,
            EncounterModel model,
            SessionModel sessionModel,
            CharacterModel characterModel,
            AudioPlayer audioPlayer,
            EncounterAudioConfig audioConfig,
            T skill
        ) : base(view, model, sessionModel, characterModel, audioPlayer, audioConfig) {
            Skill = skill;
        }

        public override Skill GetSkill() {
            return Skill;
        }

        public override string GetActionText() {
            return Skill.ActionText;
        }
    }
}
