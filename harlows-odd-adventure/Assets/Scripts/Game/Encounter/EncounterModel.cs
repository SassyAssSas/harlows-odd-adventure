using System.Collections.Generic;
using Violoncello.Bluename.Encounters;

namespace Violoncello.Bluename {
    public class EncounterModel {
        public Dictionary<int, EnemyModel> Enemies { get; set; }

        public EncounterModel() {
            Enemies = new();
        }

        public void Clear() {
            Enemies.Clear();
        }
    }
}
