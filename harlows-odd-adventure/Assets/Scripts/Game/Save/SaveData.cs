using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

namespace Violoncello.Bluename.Saves {
    public class SaveData {
        [JsonProperty("gold")]
        public int Gold { get; set; }

        [JsonProperty("player-position-x")]
        public float PlayerPositionX { get; set; }

        [JsonProperty("player-position-y")]
        public float PlayerPositionY { get; set; }

        [JsonProperty("room-id")]
        public int RoomId { get; set; }

        [JsonProperty("playtime-minutes")]
        public int PlaytimeMinutes { get; set; }

        [JsonProperty("first-party-member")]
        public PartyMember FirstPartyMember { get; set; }

        [JsonProperty("second-party-member")]
        public PartyMember SecondPartyMember { get; set; }

        public class PartyMember {
            [JsonProperty("character-id")]
            public int CharacterId { get; set; }

            [JsonProperty("health")]
            public int Health { get; set; }

            [JsonProperty("experience")]
            public int Experience { get; set; }

            [JsonProperty("weapon-id")]
            public int WeaponId { get; set; }

            [JsonProperty("armor-id")]
            public int ArmorId { get; set; }

            [JsonProperty("shield-id")]
            public int ShieldId { get; set; }

            [JsonProperty("boost-id")]
            public int BoostId { get; set; }

        }
    }
}
