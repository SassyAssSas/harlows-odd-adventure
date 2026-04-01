using UnityEngine;
using System.Collections.Generic;
using System;

namespace Violoncello.Harlow.Gameplay {
    public class SessionModel : MonoBehaviour {
        [field: SerializeField]
        public Observable<int> Gold { get; private set; } = new((value) => Mathf.Clamp(value, 0, 999999));

        [field: SerializeField]
        public Observable<int> Kills { get; private set; } = new((value) => Mathf.Max(0, value));

        private Room _currentRoom;
        public Room CurrentRoom {
            get => _currentRoom;
            set => _currentRoom = value;
        }
        public int CurrentRoomBoundsId { get; set; }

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

        [field: Header("Stage")]
        [field: SerializeField]
        public bool KilledStageTrafficCone { get; set; }

        [field: SerializeField]
        public bool KilledStageCamera { get; set; }

        [field: Header("Dining Room")]
        [field: SerializeField]
        public bool KilledDiningRoomCamera { get; set; }

        [field: SerializeField]
        public bool KilledDiningRoomTrashcan { get; set; }

        [field: Header("Bone Zone Room")]
        [field: SerializeField]
        public bool KilledBoneZoneCamera { get; set; }

        [field: SerializeField]
        public bool InteractedBoneZoneStickyNote { get; set; }

        [field: SerializeField]
        public bool InteractedBoneZoneStageSteal { get; set; }

        [field: Header("Kitchen Room")]
        [field: SerializeField]
        public bool KilledKitchenCamera { get; set; }

        [field: SerializeField]
        public bool KilledKitchenTrashcan { get; set; }

        [field: Header("Lobby")]
        [field: SerializeField]
        public bool KilledLobbyCamera { get; set; }

        [field: SerializeField]
        public bool KilledLobbyTrashcan { get; set; }

        [field: Header("Arcade Corner")]
        [field: SerializeField]
        public bool KilledArcadeCornerCamera { get; set; }

        [field: SerializeField]
        public bool KilledArcadeCornerTrashcan { get; set; }

        [field: Header("Right Vent")]
        [field: SerializeField]
        public bool KilledRightVentCamera { get; set; }

        [field: SerializeField]
        public bool HitRightVentSusTrigger { get; set; }

        [field: SerializeField]
        public bool HitRightVentRegretTrigger { get; set; }

        [field: Header("Left Hallway")]
        [field: SerializeField]
        public bool KilledLeftHallwayCamera { get; set; }

        [field: SerializeField]
        public bool KilledLeftHallwayTrashcan { get; set; }

        [field: Header("Men Restroom")]
        [field: SerializeField]
        public bool KilledMenRestroomCamera { get; set; }

        [field: Header("Party")]
        [field: SerializeField]
        public bool TalkedToChara { get; set; }

        [field: SerializeField]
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

        public bool AreAllCamerasDead() {
            return KilledDiningRoomCamera &&
                   KilledBoneZoneCamera &&
                   KilledKitchenCamera &&
                   KilledLobbyCamera &&
                   KilledMenRestroomCamera &&
                   KilledArcadeCornerCamera &&
                   KilledLeftHallwayCamera &&
                   KilledRightVentCamera;
        }

        public void AddItem(Item item, int amount) {
            switch (item) {
                case FoodItem foodItem:
                    FoodItems.Add(foodItem, amount);
                    break;
                case Equipment equipment:
                    EquipmentItems.Add(equipment, amount);
                    break;
                case KeyItem keyItem:
                    KeyItems.Add(keyItem, amount);
                    break;
                default:
                    throw new NotImplementedException($"Unhandled item type {item.GetType()}");
            }
        }
    }
}
