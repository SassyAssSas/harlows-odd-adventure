using System;
using UnityEngine;
using Violoncello.Harlow.Global.UI;

namespace Violoncello.Harlow.Gameplay {
    [CreateAssetMenu(fileName = "New Shop", menuName = "Project/Shop")]
    public class ShopConfig : GameData.IdentifiableScriptableObject {
        [field: SerializeField]
        public Sprite Background { get; private set; }

        [field: SerializeField]
        public FoodItem[] FoodItems { get; private set; }

        [field: SerializeField]
        public Equipment[] EquipmentItems { get; private set; }

        [field: SerializeField]
        public Skill[] Skills { get; private set; }

        [field: SerializeField]
        public TextLine BrattyGreetingTextLine { get; private set; }

        [field: SerializeField]
        public TextLine CattyGreetingTextLine { get; private set; }

        public void OnValidate() {
            FoodItems ??= Array.Empty<FoodItem>();
            EquipmentItems ??= Array.Empty<Equipment>();
            Skills ??= Array.Empty<Skill>();
        }
    }
}
