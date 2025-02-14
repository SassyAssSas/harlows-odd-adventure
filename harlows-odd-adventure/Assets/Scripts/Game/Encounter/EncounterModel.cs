namespace Violoncello.Bluename.Encounters {
    public class EncounterModel {
        public DoubleIdCollection<EnemyModel> Enemies { get; set; }

        public EncounterModel() {
            Enemies = new();
        }

        public void Clear() {
            Enemies.Clear();
        }
    }
}
