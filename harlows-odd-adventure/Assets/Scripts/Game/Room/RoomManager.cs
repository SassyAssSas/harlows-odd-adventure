using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using Violoncello.Routines;

namespace Violoncello.Bluename {
    public class RoomManager : MonoBehaviour {
        private Room activeRoom;

        public IEnumerator<Routine> SetActiveRoomRoutine(Room room) {
            if (activeRoom != null && SceneManager.GetSceneByName(activeRoom.SceneName).isLoaded) {
                yield return Routine.WaitForAsyncOperation(SceneManager.UnloadSceneAsync(activeRoom.SceneName));
            }

            yield return Routine.WaitForAsyncOperation(SceneManager.LoadSceneAsync(room.SceneName, LoadSceneMode.Additive));

            activeRoom = room;
        }
    }
}
