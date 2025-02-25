using UnityEngine;
using System.Collections.Generic;
using System;

namespace Violoncello.Harlow.Gameplay {
    public class SessionModel : MonoBehaviour {
        [SerializeField]
        private int _gold;
        public int Gold {
            get => _gold;
            set => Mathf.Clamp(_gold + value, 0, 999999);
        }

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

        [field: SerializeField]
        public List<CharacterModel> PartyMembers { get; private set; }

        public DateTime SessionStartDateTime { get; set; }

        public int PreSessionPlaytimeMinutes { get; set; }
        public int PreSessionPlaytimeSeconds { get; set; }

        public bool KilledStageTrafficCone { get; set; }

        public bool KilledDiningRoomTrashcan { get; set; }

        public bool TalkedToChara { get; set; }
        public bool TalkedToAsriel { get; set; }
        
        private void Awake() {
            FoodItems ??= new();
            EquipmentItems ??= new();
            KeyItems ??= new();
            PartyMembers ??= new();
        }

        public void Reset() {
            Gold = 0;
            CurrentRoom = null;
         //   FoodItems.Clear();
         //   EquipmentItems.Clear();
         //   KeyItems.Clear();
            PartyMembers.Clear();
            SessionStartDateTime = default;
            PreSessionPlaytimeMinutes = 0;
            PreSessionPlaytimeSeconds = 0;
        }
    }
}
