using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Routines;
using Zenject;

namespace Violoncello.Harlow.Gameplay {
    public class CameraBoundsSwitchTrigger : PixelPerfectMonobehaviour {
        [SerializeField]
        private Room _room;

        [SerializeField]
        private int _boundsId;

        [SerializeField, Min(0f)]
        private float _cameraMoveToPlayerTimeSeconds;

        private CameraBehaviour _camera;
        private SessionModel _sessionModel;

        [Inject]
        private void Construct(SessionModel sessionModel, CameraBehaviour camera) {
            _camera = camera;
            _sessionModel = sessionModel;
        }

        public IEnumerator<Routine> PerformRoutine(CancellationToken cancellationToken = default) {
            if (_camera.Bounds == _room.Bounds[_boundsId]) {
                yield break;
            }

            _camera.Bounds = _room.Bounds[_boundsId];
            _sessionModel.CurrentRoomBoundsId = _boundsId;

            yield return Routine.WaitForSubroutine(_camera.MoveToPlayerPositionOverTimeRoutine(_cameraMoveToPlayerTimeSeconds, cancellationToken));
        }
    }
}
