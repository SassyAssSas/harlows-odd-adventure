using System.Collections.Generic;
using UnityEngine;
using Violoncello.Bluename.Encounters;
using Violoncello.Routines;

namespace Violoncello.Bluename {
    [CreateAssetMenu(fileName = "empty-skill-strategy", menuName = "Project/Skills/Empty")]
    public class EmptySkillStrategy : EnemyTargetSkillStragegy {
        private int selectedEnemyIndex;
        public override int SelectedEnemyOrderId => selectedEnemyIndex;

        public override IEnumerator<Routine> SelectTargetRoutine(HeapContainer<bool> confirmedSelection) {
            View.Textbox.EnemyButtonSelector.SetButtonsContent(Model.Enemies.Count, (id, button)
                => ((EncounterEnemyButton)button).Text = Model.Enemies.GetAtOrderId(id).Name);

            var selectedId = new HeapContainer<int>();

            yield return Routine.WaitForSubroutine(View.Textbox.EnemyButtonSelector.SelectButtonRoutine(confirmedSelection, selectedId, hideSelfAfterSelection: true));

            if (!confirmedSelection) {
                yield break;
            }

            selectedEnemyIndex = selectedId.Value;
        }

        public override IEnumerator<Routine> PerformSkillAnimationRoutine() {
            yield break;
        }
    }
}
