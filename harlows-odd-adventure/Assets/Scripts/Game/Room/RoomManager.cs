using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using Violoncello.Routines;

namespace Violoncello.Bluename {
    public class RoomManager : MonoBehaviour {
        private Room activeRoom;

        public IEnumerator<Routine> SetActiveRoomRoutine(Room room) {
            if (activeRoom != null) {
                yield return Routine.WaitForAsyncOperation(SceneManager.UnloadSceneAsync(activeRoom.Scene.name));
            }

            yield return Routine.WaitForAsyncOperation(SceneManager.LoadSceneAsync(room.Scene.name, LoadSceneMode.Additive));

            activeRoom = room;
        }
    }
}
