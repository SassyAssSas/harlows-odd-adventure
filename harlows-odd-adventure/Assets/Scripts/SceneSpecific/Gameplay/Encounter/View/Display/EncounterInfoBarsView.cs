using System;
using UnityEngine;

namespace Violoncello.Harlow.Gameplay {
    [RequireComponent(typeof(RectTransform))]
    public class EncounterInfoBarsView : MonoBehaviour {
        [SerializeField, GetComponent]
        private RectTransform _rectTransform;

        [SerializeField]
        private PositionSizePair[] _positionSizePairs = Array.Empty<PositionSizePair>();

        public void Initialize(int partyMembersAmount) {
            var pair = _positionSizePairs[partyMembersAmount - 1];

            _rectTransform.sizeDelta = pair.Size;
            _rectTransform.anchoredPosition = pair.Position;
        }

        [Serializable]
        private class PositionSizePair {
            [field: SerializeField]
            public Vector2 Position { get; set; }

            [field: SerializeField]
            public Vector2 Size { get; set; }
        }
    }
}
