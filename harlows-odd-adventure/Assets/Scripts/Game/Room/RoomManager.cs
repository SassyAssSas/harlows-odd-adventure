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
        private RoomNameView _roomNameView;

        [Inject]
        private void Construct(SessionModel sessionModel, MapView mapView, RoomNameView roomNameView) {
            _sessionModel = sessionModel;
            _mapView = mapView;
            _roomNameView = roomNameView;
        }

        public IEnumerator<Routine> SetActiveRoomRoutine(Room room, bool showRoomName) {
            if (activeRoom != null && SceneManager.GetSceneByName(activeRoom.SceneName).isLoaded) {
                yield return Routine.WaitForAsyncOperation(SceneManager.UnloadSceneAsync(activeRoom.SceneName));
            }

            yield return Routine.WaitForAsyncOperation(SceneManager.LoadSceneAsync(room.SceneName, LoadSceneMode.Additive));

            _sessionModel.CurrentRoom = room;
            _mapView.SetActiveRoom(room);

            if (showRoomName) {
                Routine.Run(_roomNameView.ShowRoomRoutine(room.Name));
            }
            

            activeRoom = room;
        }
    }
}
