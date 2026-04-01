using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

namespace Violoncello.Harlow.Global.Saves {
    public class AchievementsFile {
        [JsonProperty("completed-main-story")]
        public bool CompletedMainStory { get; set; }

        [JsonProperty("completed-extra-stage")]
        public bool CompletedExtraStage { get; set; }

        // Omitting achievements that the player didn't get from the file.
        // It will make cheating just a little bit more complicated, but that should be more than enough to discourage most people.
        public bool ShouldSerializeCompletedMainStory() {
            return CompletedMainStory;
        }

        public bool ShouldSerializeCompletedExtraStage() {
            return CompletedExtraStage;
        }

        public int Count() {
            var count = 0;

            if (CompletedMainStory) {
                count++;
            }

            if (CompletedExtraStage) {
                count++;
            }

            return count;
        }
    }
}
