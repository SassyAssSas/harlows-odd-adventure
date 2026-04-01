using System;
using UnityEngine;

namespace Violoncello.Harlow.Gameplay {
    [Serializable]
    public class EquipmentSlot {
        [field: SerializeField]
        public EquipmentType Type { get; private set; }

        [field: SerializeField]
        public Equipment Equipment { get; protected set; }

        public EquipmentSlot(EquipmentType type) {
            Type = type;
        }

        public bool TryGetEquipment(out Equipment equipment) {
            equipment = Equipment;

            return equipment != null;
        }

        public bool TryGetEquipment<T>(out T equipment) where T : Equipment {
            equipment = Equipment as T;

            return equipment != null;
        }

        public bool TrySetEquipment(Equipment equipment) {
            if (equipment.Type != Type) {
                Debug.LogWarning($"Tried putting {equipment.Name} {equipment.Type} in a slot that only takes {Type}");
                return false;
            }

            Equipment = equipment;
            return true;
        }

        public bool ContainsItem() {
            return Equipment != null;
        }

        public void Clear() {
            Equipment = null;
        }
    }
    /*
    [Serializable]
    public class EquipmentSlot<T> : EquipmentSlot where T : Equipment {
        [field: SerializeField]
        public T TEquipment { get; private set; }

        public EquipmentSlot(EquipmentType type) : base(type) {
            
        }

        public bool TryGetEquipment(out T equipment) {
            equipment = TEquipment;

            return equipment != null;
        }

        public bool TrySetEquipment(T equipment) {
            if (equipment.Type != Type) {
                return false;
            }

            base.Equipment = equipment;
            TEquipment = equipment;
            return true;
        }
    }*/
}
