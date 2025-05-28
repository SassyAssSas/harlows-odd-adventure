using System;
using UnityEngine;
using Violoncello.Extensions;

namespace Violoncello.Harlow.Gameplay {
    [RequireComponent(typeof(RectTransform))]
    public class EncounterInfoBarsView : MonoBehaviour {
        [SerializeField]
        private PositionSizePair[] _positionSizePairs = Array.Empty<PositionSizePair>();

        private RectTransform _rectTransformBuffer;
        private RectTransform RectTransform => this.GetComponentBuffer(ref _rectTransformBuffer);

        public void Initialize(int partyMembersAmount) {
            var pair = _positionSizePairs[partyMembersAmount - 1];

            RectTransform.sizeDelta = pair.Size;
            RectTransform.anchoredPosition = pair.Position;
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
