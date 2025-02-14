using System.Collections.Generic;
using UnityEngine;
using Violoncello.Bluename.Encounters;
using Violoncello.Routines;

namespace Violoncello.Bluename {
    public abstract class SkillStrategy : ScriptableObject {
        [field: SerializeField]
        public string Name { get; private set; }

        [field: SerializeField]
        public string ShortName { get; private set; }

        [field: SerializeField, TextArea]
        public string Description { get; private set; }

        [field: SerializeField]
        public string ShortDescription { get; private set; }

        protected EncounterView EncounterView { get; private set; }
        protected EncounterModel EncounterModel { get; private set; }
        protected CharacterModel[] PartyMembers { get; private set; }

        public void Initialize(EncounterView encounterView, EncounterModel encounterModel, CharacterModel[] partyMembers) {
            EncounterView = encounterView;
            EncounterModel = encounterModel;
            PartyMembers = partyMembers;
        }

        public abstract IEnumerator<Routine> SelectTargetRoutine(HeapContainer<bool> confirmedSelection);
        public abstract IEnumerator<Routine> PerformSkillRoutine();
    }
}
