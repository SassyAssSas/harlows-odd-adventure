using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;
using Violoncello.Routines;
using Zenject;

namespace Violoncello.Harlow.Gameplay {
    public class RoomManager : MonoBehaviour {
        [SerializeField]
        private GameObject _cameraStatic;
        
        private Room activeRoom;
        public Room ActiveRoom => activeRoom;

        private string awaitingRoomName;

        private SessionModel _sessionModel;
        private MapView _mapView;
        private RoomNameView _roomNameView;
        private DifficultyView _difficultyView;
        private AudioPlayer _audioPlayer;

        [Inject]
        private void Construct(
            SessionModel sessionModel,
            MapView mapView,
            RoomNameView roomNameView,
            DifficultyView difficultyView,
            AudioPlayer audioPlayer
        ) {
            _sessionModel = sessionModel;
            _mapView = mapView;
            _roomNameView = roomNameView;
            _difficultyView = difficultyView;
            _audioPlayer = audioPlayer;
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

            _cameraStatic.SetActive(room.EnableCameraStaticOverlay);

            if (room.EnableMinimapOverlay) {
                _mapView.gameObject.SetActive(true);
                _mapView.SetActiveRoom(room);
            }
            else {
                _mapView.gameObject.SetActive(false);
            }

            if (activeRoom != null && activeRoom.Music != room.Music || activeRoom == null) {
                _audioPlayer.StopBackgroundMusic();
                _audioPlayer.SetBackgroundMusic(room.Music.Name);
                _audioPlayer.PlayBackgroundMusic();
            }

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
