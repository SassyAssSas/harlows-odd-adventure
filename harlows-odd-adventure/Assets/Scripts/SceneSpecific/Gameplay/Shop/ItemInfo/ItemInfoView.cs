using System;
using UnityEngine;

namespace Violoncello.Harlow.Gameplay {
    public class ItemInfoView : MonoBehaviour {
        [SerializeField]
        private ItemInfoCharacterStatsDeltaView[] _charactersStatsDeltaViews;

        private void OnValidate() {
            _charactersStatsDeltaViews ??= new ItemInfoCharacterStatsDeltaView[3];
            
            if (_charactersStatsDeltaViews.Length != 3) {
                Debug.LogWarning("There must be exactly 3 character stats delta views.");

                Array.Resize(ref _charactersStatsDeltaViews, 3);
            }
        }
    }
}
