using System.Collections.Generic;
using UnityEngine;
using Violoncello.Bluename.Encounters;
using Violoncello.Routines;

namespace Violoncello.Bluename {
    [CreateAssetMenu(fileName = "empty-skill-strategy", menuName = "Project/Empty Skill Strategy")]
    public class EmptySkillStrategy : EnemyTargetSkillStragegy {
        private int selectedEnemyIndex;

        public override IEnumerator<Routine> SelectTargetRoutine(HeapContainer<bool> confirmedSelection) {
           // EncounterView.Textbox.EnemyButtonSelector.SetButtonsContent(EncounterModel.Enemies.Count, (id, button) => ((EncounterEnemyButton)button).Text = Enemies[id].Name);

            yield break;

          //  yield return Routine.WaitForSubroutine(EncounterTextbox.EnemyButtonSelector.SelectButtonRoutine(confirmedSelection, ));
        }

        public override IEnumerator<Routine> PerformSkillRoutine() {
            yield break;
        }
    }
}
