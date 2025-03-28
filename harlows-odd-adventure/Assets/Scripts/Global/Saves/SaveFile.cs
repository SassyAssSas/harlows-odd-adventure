using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using System;

namespace Violoncello.Harlow.Global.Saves {
    public class SaveFile {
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

        [JsonProperty("playtime-seconds")]
        public int PlaytimeSeconds { get; set; }

        [JsonProperty("party-members")]
        public PartyMember[] PartyMembers { get; set; }

        [JsonProperty("killed-stage-traffic-cone")]
        public bool KilledStageTrafficCone { get; set; }

        [JsonProperty("killed-dining-room-trashcan")]
        public bool KilledDiningRoomTrashcan { get; set; }

        [JsonProperty("talked-to-chara")]
        public bool TalkedToChara { get; set; }

        [JsonProperty("talked-to-asriel")]
        public bool TalkedToAsriel { get; set; }

        [JsonProperty("knife-box-opened")]
        public bool WasKnifeBoxOpened { get; set; }

        [JsonProperty("toyspear-box-opened")]
        public bool WasToySpearBoxOpened { get; set; }

        [JsonProperty("jamburgers-box-opened")]
        public bool WasJamburgersBoxOpened { get; set; }

        public SaveFile() {
            PartyMembers = Array.Empty<PartyMember>();
        }

        public class PartyMember {
            [JsonProperty("character-id")]
            public int CharacterId { get; set; }

            [JsonProperty("health")]
            public int Health { get; set; }

            [JsonProperty("mana")]
            public int Mana { get; set; }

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
