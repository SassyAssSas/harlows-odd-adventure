using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using Violoncello.Routines;
using Zenject;

namespace Violoncello.Bluename {
    public class RoomManager : MonoBehaviour {
        private Room activeRoom;

        private SessionModel _sessionModel;
        private MapView _mapView;

        [Inject]
        private void Construct(SessionModel sessionModel, MapView mapView) {
            _sessionModel = sessionModel;
            _mapView = mapView;
        }

        public IEnumerator<Routine> SetActiveRoomRoutine(Room room) {
            if (activeRoom != null && SceneManager.GetSceneByName(activeRoom.SceneName).isLoaded) {
                yield return Routine.WaitForAsyncOperation(SceneManager.UnloadSceneAsync(activeRoom.SceneName));
            }

            yield return Routine.WaitForAsyncOperation(SceneManager.LoadSceneAsync(room.SceneName, LoadSceneMode.Additive));

            _sessionModel.CurrentRoom = room;
            _mapView.SetActiveRoom(room);

            activeRoom = room;
        }
    }
}
