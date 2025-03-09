namespace Violoncello.Harlow.Gameplay.Encounters {
    public readonly struct EncounterTurnResult {
        public static EncounterTurnResult Victory => new(true, EncounterResult.Victory);
        public static EncounterTurnResult Defeat => new(true, EncounterResult.Defeat);
        public static EncounterTurnResult Interrupted => new(true, EncounterResult.Interrupted);
        public static EncounterTurnResult InProgress => new(false, default);

        public readonly bool FinishedEncounter { get; }
        public readonly EncounterResult EncounterResult { get; }

        private EncounterTurnResult(bool finishedEncounter, EncounterResult result) {
            FinishedEncounter = finishedEncounter;
            EncounterResult = result;
        }
    }
}
