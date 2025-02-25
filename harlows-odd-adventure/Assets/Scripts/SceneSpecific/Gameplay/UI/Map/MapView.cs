using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using UnityEngine;
using UnityEngine.UI;
using Violoncello.Extensions;
using Violoncello.Routines;
using Zenject;

namespace Violoncello.Harlow.Gameplay {
    [RequireComponent(typeof(RectTransform), typeof(CanvasGroup))]
    public class MapView : MonoBehaviour {
        [SerializeField, Min(0.01f)]
        private float _changeAlphaFullCycleTimeSeconds;

        [SerializeField, Range(0f, 1f)]
        private float _maxAlpha;

        [SerializeField, Range(0f, 1f)]
        private float _minAlpha;

        [SerializeField, Min(0)]
        private float _playerCameraHorizontalDistanceThreshold;

        [SerializeField, Min(0)]
        private float _playerCameraVerticalDistanceThreshold;

        [SerializeField]
        private Image _outlineDisplay;

        [SerializeField]
        private Image _fillingDisplay;

        [SerializeField]
        private RoomSpritePair[] _fillings;

        private RectTransform _rectTransformBuffer;
        private RectTransform RectTransform => this.GetComponentBuffer(ref _rectTransformBuffer);

        private CanvasGroup _canvasGroupBuffer;
        private CanvasGroup CanvasGroup => this.GetComponentBuffer(ref _canvasGroupBuffer);

        private Player _player;
        private CameraBehaviour _camera;

        private CancellationTokenSource cts;

        private bool isPlayerCloseLastCheck;

        [Inject]
        private void Construct(Player player, CameraBehaviour camera) {
            _player = player;
            _camera = camera;
        }

        public IEnumerator<Routine> UpdateOpacityRoutine(CancellationToken cancellationToken = default) {
            var playerClose = _player.RoundPosition.x > _camera.RoundPosition.x + _playerCameraHorizontalDistanceThreshold &&
                              _player.RoundPosition.y > _camera.RoundPosition.y + _playerCameraVerticalDistanceThreshold;

            if (playerClose != isPlayerCloseLastCheck ) {
                cts?.Cancel();
                cts?.Dispose();
                cts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);

                var targetAlpha = playerClose
                    ? _minAlpha
                    : _maxAlpha;

                yield return Routine.WaitForSubroutine(ChangeOpacityInternalRoutine(targetAlpha, cts.Token));

                isPlayerCloseLastCheck = playerClose;
            }
        }

        private IEnumerator<Routine> ChangeOpacityInternalRoutine(float target, CancellationToken cancellationToken = default) {
            var direction = CanvasGroup.alpha < target ? 1f : -1f;

            while (CanvasGroup.alpha != target && !cancellationToken.IsCancellationRequested) {
                var value = _changeAlphaFullCycleTimeSeconds > 0
                    ? CanvasGroup.alpha + direction * Time.deltaTime / _changeAlphaFullCycleTimeSeconds
                    : target;

                if ((direction == 1f && value > target) || (direction == -1f && value < target)) {
                    value = target;
                }

                CanvasGroup.alpha = value;

                yield return Routine.NextFrame();
            }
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
