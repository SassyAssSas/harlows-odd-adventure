using System;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using Violoncello.Extensions;
using Zenject;

namespace Violoncello.Bluename {
    [RequireComponent(typeof(RectTransform))]
    public class MapView : MonoBehaviour {
        [SerializeField]
        private Vector2 _topPosition;

        [SerializeField]
        private Vector2 _bottomPosition;

        [SerializeField]
        private Image _outlineDisplay;

        [SerializeField]
        private Image _fillingDisplay;

        [SerializeField]
        private RoomSpritePair[] _fillings;

        private RectTransform _rectTransformBuffer;
        private RectTransform RectTransform => this.GetComponentBuffer(ref _rectTransformBuffer);

        private Player _player;
        private CameraBehaviour _camera;

        [Inject]
        private void Construct(Player player, CameraBehaviour camera) {
            _player = player;
            _camera = camera;
        }

        public void UpdatePosition() {
            var position = _player.RoundPosition.y > _camera.RoundPosition.y - 1.5f
                ? _bottomPosition
                : _topPosition;

            RectTransform.anchoredPosition = position;
        }

        public void SetActiveRoom(Room room) {
            var pair = _fillings.FirstOrDefault(p => p.Room == room);

            if (pair == null) {
                Debug.LogWarning($"Couldn't find filling for a room: {room.SceneName}");
                return;
            }

            _fillingDisplay.sprite = pair.Sprite;
        }

        [Serializable]
        private class RoomSpritePair {
            [field: SerializeField]
            public Room Room { get; set; }

            [field: SerializeField]
            public Sprite Sprite { get; set; }
        }
    }
}
