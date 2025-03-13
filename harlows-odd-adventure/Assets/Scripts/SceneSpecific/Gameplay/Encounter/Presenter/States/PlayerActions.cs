using System.Collections.Generic;
using System.Collections;

namespace Violoncello.Harlow.Gameplay.Encounters {
    public class PlayerActions {
        public bool AttemptedFleeing { get; set; }

        private readonly List<FightPlayerAction> _fightActions = new();
        public IReadOnlyList<FightPlayerAction> FightActions => _fightActions;

        private readonly List<SkillPlayerAction> _skillActions = new();
        public IReadOnlyList<SkillPlayerAction> SkillActions => _skillActions;

        private readonly List<ItemPlayerAction> _itemActions = new();
        public IReadOnlyList<ItemPlayerAction> ItemActions => _itemActions;

        private readonly List<DefendPlayerAction> _defendActions = new();
        public IReadOnlyList<DefendPlayerAction> DefendActions => _defendActions;

        private Queue<IList> _addedActions = new();

        public void Add(FightPlayerAction action) {
            _fightActions.Add(action);
            _addedActions.Enqueue(_fightActions);
        }

        public void Add(SkillPlayerAction action) {
            _skillActions.Add(action);
            _addedActions.Enqueue(_skillActions);
        }

        public void Add(ItemPlayerAction action) {
            _itemActions.Add(action);
            _addedActions.Enqueue(_itemActions);
        }

        public void Add(DefendPlayerAction action) {
            _defendActions.Add(action);
            _addedActions.Enqueue(_defendActions);
        }

        public void RemoveLastAddedAction() {
            if (_addedActions.TryDequeue(out IList list)) {
                list.RemoveAt(list.Count - 1);
            }
        }

        public void Clear() {
            _fightActions.Clear();
            _skillActions.Clear();
            _itemActions.Clear();
            _defendActions.Clear();
            _addedActions.Clear();
        }
    }
}
