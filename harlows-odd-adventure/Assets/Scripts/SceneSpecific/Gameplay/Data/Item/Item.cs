using UnityEngine;
using Violoncello.Harlow.Global.UI;

namespace Violoncello.Harlow.Gameplay {
    public abstract class Item : GameData.IdentifiableScriptableObject {
        [field: SerializeField]
        public string Name { get; private set; }

        [field: SerializeField]
        public string ShortName { get; private set; }

        [field: SerializeField]
        public string ShortestName { get; private set; }

        [field: SerializeField, Min(0)]
        public int BuyPrice { get; private set; }

        [field: SerializeField, Min(0)]
        public int SellPrice { get; private set; }

        [SerializeField]
        private bool _autoSellPrice;

        [field: SerializeField]
        public DialogueLine Description { get; private set; }

        [field: SerializeField, TextArea]
        public string ShopDescription { get; private set; }

        [field: SerializeField]
        public TextLine CattyDescription { get; private set; }

        private void OnValidate() {
            if (_autoSellPrice) {
                SellPrice = BuyPrice / 2;
            }
        }
    }
}
