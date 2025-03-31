using UnityEngine;
using System.Collections.Generic;
using System;

namespace Violoncello.Harlow.Gameplay {
    public class SessionModel : MonoBehaviour {
        public Observable<int> Gold { get; private set; } = new();

        private Room _currentRoom;
        public Room CurrentRoom {
            get => _currentRoom;
            set => _currentRoom = value;
        }

        [field: SerializeField] 
        public ItemList<FoodItem> FoodItems { get; private set; }

        [field: SerializeField]
        public ItemList<Equipment> EquipmentItems { get; private set; }

        [field: SerializeField]
        public ItemList<KeyItem> KeyItems { get; private set; }

        public Dictionary<Character, Skill> Skills { get; private set; }

        [field: SerializeField]
        public List<CharacterModel> PartyMembers { get; private set; }

        public DateTime SessionStartDateTime { get; set; }

        public int PreSessionPlaytimeMinutes { get; set; }
        public int PreSessionPlaytimeSeconds { get; set; }

        public bool KilledStageTrafficCone { get; set; }
        public bool KilledStageCamera { get; set; }

        public bool KilledDiningRoomCamera { get; set; }
        public bool KilledDiningRoomTrashcan { get; set; }

        public bool KilledBoneZoneCamera { get; set; }
        public bool InteractedBoneZoneStickyNote { get; set; }
        public bool InteractedBoneZoneStageSteal { get; set; }

        public bool KilledKitchenCamera { get; set; }
        public bool KilledKitchenTrashcan { get; set; }

        public bool KilledLobbyCamera { get; set; }
        public bool KilledLobbyTrashcan { get; set; }

        public bool KilledArcadeCornerCamera { get; set; }
        public bool KilledArcadeCornerTrashcan { get; set; }

        public bool KilledRightVentCamera { get; set; }
        public bool HitRightVentSusTrigger { get; set; }
        public bool HitRightVentRegretTrigger { get; set; }

        public bool KilledLeftHallwayCamera { get; set; }
        public bool KilledLeftHallwayTrashcan { get; set; }

        public bool KilledMenRestroomCamera { get; set; }

        public bool TalkedToChara { get; set; }
        public bool TalkedToAsriel { get; set; }

        public bool WasToySpearBoxOpened { get; set; }
        public bool WasJamburgersBoxOpened { get; set; }
        public bool WasKnifeBoxOpened { get; set; }

        private void Awake() {
            FoodItems ??= new();
            EquipmentItems ??= new();
            KeyItems ??= new();
            PartyMembers ??= new();
        }

        public void Reset() {
            Gold.Value = 0;
            CurrentRoom = null;
            FoodItems.Clear();
            EquipmentItems.Clear();
            KeyItems.Clear();
            PartyMembers.Clear();
            SessionStartDateTime = default;
            PreSessionPlaytimeMinutes = 0;
            PreSessionPlaytimeSeconds = 0;

            KilledStageTrafficCone = false;
            KilledDiningRoomTrashcan = false;

            TalkedToChara = false;
            TalkedToAsriel = false;

            WasKnifeBoxOpened = false;
        }
    }
}
