using System;
using System.Security.Cryptography;
using System.Text;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

namespace Violoncello.Harlow.Global.Saves {
    public class SaveFile {
        [JsonProperty("gold")]
        public int Gold { get; set; }

        [JsonProperty("kills")]
        public int Kills { get; set; }

        [JsonProperty("player-position-x")]
        public float PlayerPositionX { get; set; }

        [JsonProperty("player-position-y")]
        public float PlayerPositionY { get; set; }

        [JsonProperty("room-id")]
        public int RoomId { get; set; }

        [JsonProperty("room-bounds-id")]
        public int RoomBoundsId { get; set; }

        [JsonProperty("playtime-minutes")]
        public int PlaytimeMinutes { get; set; }

        [JsonProperty("playtime-seconds")]
        public int PlaytimeSeconds { get; set; }

        [JsonProperty("party-members")]
        public PartyMember[] PartyMembers { get; set; }

        [JsonProperty("food-items")]
        public ItemAmount[] FoodItems { get; set; } = Array.Empty<ItemAmount>();

        [JsonProperty("equipment-items")]
        public ItemAmount[] EquipmentItems { get; set; } = Array.Empty<ItemAmount>();

        [JsonProperty("key-items")]
        public ItemAmount[] KeyItems { get; set; } = Array.Empty<ItemAmount>();

        [JsonProperty("killed-stage-camera")]
        public bool KilledStageCamera { get; set; }

        [JsonProperty("killed-stage-traffic-cone")]
        public bool KilledStageTrafficCone { get; set; }


        [JsonProperty("killed-dining-room-camera")]
        public bool KilledDiningRoomCamera { get; set; }

        [JsonProperty("killed-dining-room-trashcan")]
        public bool KilledDiningRoomTrashcan { get; set; }


        [JsonProperty("killed-bone-zone-camera")]
        public bool KilledBoneZoneCamera { get; set; }

        [JsonProperty("interacted-bone-zone-sticky-note")]
        public bool InteractedBoneZoneStickyNote { get; set; }

        [JsonProperty("interacted-bone-zone-stage-steal")]
        public bool InteractedBoneZoneStageSteal { get; set; }


        [JsonProperty("killed-kitchen-camera")]
        public bool KilledKitchenCamera { get; set; }

        [JsonProperty("killed-kitchen-trashcan")]
        public bool KilledKitchenTrashcan { get; set; }


        [JsonProperty("killed-lobby-camera")]
        public bool KilledLobbyCamera { get; set; }

        [JsonProperty("killed-lobby-trashcan")]
        public bool KilledLobbyTrashcan { get; set; }


        [JsonProperty("killed-arcade-corner-camera")]
        public bool KilledArcadeCornerCamera { get; set; }

        [JsonProperty("killed-arcade-corner-trashcan")]
        public bool KilledArcadeCornerTrashcan { get; set; }


        [JsonProperty("killed-right-vent-camera")]
        public bool KilledRightVentCamera { get; set; }

        [JsonProperty("hit-right-vent-trigger")]
        public bool HitRightVentSusTrigger { get; set; }

        [JsonProperty("hit-right-vent-regret-trigger")]
        public bool HitRightVentRegretTrigger { get; set; }

        [JsonProperty("killed-left-hallway-camera")]
        public bool KilledLeftHallwayCamera { get; set; }

        [JsonProperty("killed-left-hallway-trashcan")]
        public bool KilledLeftHallwayTrashcan { get; set; }

        [JsonProperty("killed-men-restroom-camera")]
        public bool KilledMenRestroomCamera { get; set; }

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

        [JsonProperty("found-easter")]
        public bool FoundEaster { get; set; }

        [JsonProperty("hash")]
        public string Hash { get; set; }

        public void GenerateHash() {
            Hash = CreateHash();

            UnityEngine.Debug.Log(Hash);
        }

        public bool Checksum() {
            return Hash == CreateHash();
        }

        private string CreateHash() {
            var text = Gold.ToString();

            return GetHashString(text);
        }
        
        private static string GetHashString(string inputString) {
            var sb = new StringBuilder();

            foreach (byte b in GetHash(inputString)) {
                sb.Append(b.ToString("X2"));
            }

            return sb.ToString();
        }

        private static byte[] GetHash(string inputString) {
            using var algorithm = SHA256.Create();

            return algorithm.ComputeHash(Encoding.UTF8.GetBytes(inputString));
        }

        public SaveFile() {
            PartyMembers = Array.Empty<PartyMember>();
        }

        public class ItemAmount {
            [JsonProperty("id")]
            public int ItemId { get; set; }

            [JsonProperty("amount")]
            public int Amount { get; set; }

            public ItemAmount(int id, int amount) {
                ItemId = id;
                Amount = amount;
            }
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
