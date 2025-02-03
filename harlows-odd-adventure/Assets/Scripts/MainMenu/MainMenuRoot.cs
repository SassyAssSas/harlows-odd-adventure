using System.Threading;
using UnityEngine;
using Violoncello.Routines;

namespace Violoncello.Bluename {
    public class MainMenuRoot : MonoBehaviour {
        [SerializeField]
        private MainMenu _mainMenu;

        private CancellationTokenSource cts;

        private void Awake() {
            cts = new();
        }

        private void OnDestroy() {
            cts.Cancel();
            cts.Dispose();
        }

        private void Start() {
            Routine.Run(_mainMenu.BrowseRoutine(cts.Token));
        }
    }
}
