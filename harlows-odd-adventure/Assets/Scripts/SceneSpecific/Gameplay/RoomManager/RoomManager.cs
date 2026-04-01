using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;
using Violoncello.Harlow.Gameplay.Encounters;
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
        private EncounterStarter _encounterStarter;

        [Inject]
        private void Construct(
            SessionModel sessionModel,
            MapView mapView,
            RoomNameView roomNameView,
            DifficultyView difficultyView,
            AudioPlayer audioPlayer,
            EncounterStarter encounterStarter
        ) {
            _sessionModel = sessionModel;
            _mapView = mapView;
            _roomNameView = roomNameView;
            _difficultyView = difficultyView;
            _audioPlayer = audioPlayer;
            _encounterStarter = encounterStarter;
        }

        private void Awake() {
            SceneManager.sceneLoaded += InitializeRoom;
        }

        private void OnDestroy() {
            SceneManager.sceneLoaded -= InitializeRoom;
        }

        public IEnumerator<Routine> SetActiveRoomRoutine(Room room, bool showRoomName, bool fadeInBackgroundMusic = false, bool changeBackgroundMusic = true) {
            if (activeRoom != null && SceneManager.GetSceneByName(activeRoom.SceneName).isLoaded) {
                yield return Routine.WaitForAsyncOperation(SceneManager.UnloadSceneAsync(activeRoom.SceneName));
            }

            awaitingRoomName = room.SceneName;

            _difficultyView.Difficulty = room.Difficulty;
            _sessionModel.CurrentRoom = room;

            _encounterStarter.ResetWalkedDistanceCounter();
            _encounterStarter.RegenerateDistanceThreshold();

            yield return Routine.WaitForAsyncOperation(SceneManager.LoadSceneAsync(room.SceneName, LoadSceneMode.Additive));
            
            _cameraStatic.SetActive(room.EnableCameraStaticOverlay);

            if (room.EnableMinimapOverlay) {
                _mapView.gameObject.SetActive(true);
                _mapView.SetActiveRoom(room);
            }
            else {
                _mapView.gameObject.SetActive(false);
            }

            if (changeBackgroundMusic && (activeRoom != null && activeRoom.Music != room.Music || activeRoom == null)) {
                _audioPlayer.StopBackgroundMusic();
                _audioPlayer.SetBackgroundMusic(room.Music.Name);

                if (fadeInBackgroundMusic) {
                    _audioPlayer.SoftPlayBackgroundMusic();
                }
                else {
                    _audioPlayer.PlayBackgroundMusic();
                }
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

            var rootGameObject = scene.GetRootGameObjects()
                                      .FirstOrDefault(g => g.CompareTag("Room"));

            if (rootGameObject == null) {
                Debug.LogError("Room is missing a \"Room\" tagged object.");
            }
            
            if (rootGameObject.TryGetComponent(out RoomRoot rootComponent)) {
                rootComponent.Initialize();
            }
            else {
                Debug.LogError($"Room root object is missing the {nameof(RoomRoot)} component.");
            }  
        }
    }
}
