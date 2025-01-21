using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Routines;

namespace Violoncello.Bluename {
    public class EncounterManager : MonoBehaviour {
        [SerializeField]
        private Camera _camera;

        [SerializeField]
        private Cover _cover;

        [SerializeField]
        private AudioPlayer _audioPlayer;

        [Header("UI")]
        [SerializeField]
        private GameObject _fightButton;

        [SerializeField]
        private GameObject _skillButton;

        [SerializeField]
        private GameObject _itemButton;

        [SerializeField]
        private GameObject _defendButton;

        [SerializeField]
        private GameObject _fleeButton;

        public bool IsRunningEncounter { get; private set; }

        private CancellationTokenSource cts;

        private void OnDestroy() {
            cts?.Cancel();
            cts?.Dispose();
        }

        public IEnumerator<Routine> StartEncounterRoutine(Difficulty difficulty) {
            if (IsRunningEncounter) {
                throw new System.Exception("There is already an encounter running.");
            }

            cts?.Cancel();
            cts?.Dispose();

            cts = new();

            yield return Routine.WaitForSubroutine(RunEncounterRoutine(cts.Token));
        }

        private IEnumerator<Routine> RunEncounterRoutine(CancellationToken cancellationToken) {
            IsRunningEncounter = true;
            _camera.enabled = true;

            _cover.Hide(0.5f);

            _audioPlayer.Play("music", "encounter-alpha");

            var enemiesAmount = Random.Range(0, 4);

            yield return Routine.WaitForSeconds(5f);

            _audioPlayer.Stop("music", "encounter-alpha");

            _cover.Show(0f);

            _camera.enabled = false;
            IsRunningEncounter = false;
        }
    }
}
