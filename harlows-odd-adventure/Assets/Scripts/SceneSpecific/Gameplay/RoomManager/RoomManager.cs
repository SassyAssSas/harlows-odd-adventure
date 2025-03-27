using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;
using Violoncello.Routines;
using Zenject;

namespace Violoncello.Harlow.Gameplay {
    public class RoomManager : MonoBehaviour {
        private Room activeRoom;

        private string awaitingRoomName;

        private SessionModel _sessionModel;
        private MapView _mapView;
        private RoomNameView _roomNameView;
        private DifficultyView _difficultyView;

        [Inject]
        private void Construct(SessionModel sessionModel, MapView mapView, RoomNameView roomNameView, DifficultyView difficultyView) {
            _sessionModel = sessionModel;
            _mapView = mapView;
            _roomNameView = roomNameView;
            _difficultyView = difficultyView;
        }

        private void Awake() {
            SceneManager.sceneLoaded += InitializeRoom;
        }

        private void OnDestroy() {
            SceneManager.sceneLoaded -= InitializeRoom;
        }

        public IEnumerator<Routine> SetActiveRoomRoutine(Room room, bool showRoomName) {
            if (activeRoom != null && SceneManager.GetSceneByName(activeRoom.SceneName).isLoaded) {
                yield return Routine.WaitForAsyncOperation(SceneManager.UnloadSceneAsync(activeRoom.SceneName));
            }

            awaitingRoomName = room.SceneName;

            yield return Routine.WaitForAsyncOperation(SceneManager.LoadSceneAsync(room.SceneName, LoadSceneMode.Additive));

            _difficultyView.Difficulty = room.Difficulty;
            _sessionModel.CurrentRoom = room;
            _mapView.SetActiveRoom(room);

            if (showRoomName) {
                Routine.Run(_roomNameView.ShowRoomRoutine(room.Name));
            }

            activeRoom = room;
        }

        private void InitializeRoom(Scene scene, LoadSceneMode mode) {
            if (scene.name != awaitingRoomName) {
                return;
            }

            scene.GetRootGameObjects()
                 .FirstOrDefault(g => g.CompareTag("Room"))
                 .GetComponent<RoomRoot>()
                 .Initialize();
        }
    }
}
