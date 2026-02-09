using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using UnityEngine.UI;
using Violoncello.Routines;

namespace Violoncello.Harlow.Credits {
    public class CloudsManager : MonoBehaviour {
        [SerializeField]
        private Image _cloudPrefab;

        [Header("Spawning")]
        [SerializeField]
        private Vector2 _spawnPosition = new Vector2(-164, 300);

        [Header("Spawn Delays")]
        [SerializeField, Min(0.001f)]
        private float _minCloudSpawnDelaySeconds;

        [SerializeField, Min(0.001f)]
        private float _maxCloudSpawnDelaySeconds;

        [Header("Clouds Properties")]
        [SerializeField, Min(0f)]
        private float _movementSpeed;

        [SerializeField]
        private float _cloudMinVerticalPosition = -300f;

        [Header("Sprites")]
        [SerializeField]
        private Sprite[] _cloudsSprites;

        private List<Image> clouds = new();
        private CancellationTokenSource cts;

        public void Begin(CancellationToken cancellationToken = default) {
            cts?.Cancel();
            cts?.Dispose();
            cts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);

            Routine.Run(SpawnCloudsRoutine(cancellationToken));
            Routine.Run(MoveCloudsRoutine(cancellationToken));
        }

        public void Stop() {
            cts?.Cancel();
            cts?.Dispose();
            cts = null;
        }

        private IEnumerator<Routine> MoveCloudsRoutine(CancellationToken cancellationToken) {
            while (!cancellationToken.IsCancellationRequested) {
                for (int i = clouds.Count - 1; i >= 0; i--) {
                    var cloud = clouds[i];

                    cloud.rectTransform.anchoredPosition += new Vector2(0f, -_movementSpeed * Time.deltaTime);

                    if (cloud.rectTransform.anchoredPosition.y < _cloudMinVerticalPosition) {
                        clouds.RemoveAt(i);
                        Destroy(cloud.gameObject);
                    }
                }

                yield return Routine.NextFrame();
            }
        }

        private IEnumerator<Routine> SpawnCloudsRoutine(CancellationToken cancellationToken) {
            while (!cancellationToken.IsCancellationRequested) {
                var cloud = Instantiate(_cloudPrefab, transform);

                cloud.rectTransform.anchoredPosition = _spawnPosition;

                cloud.sprite = _cloudsSprites[Random.Range(0, _cloudsSprites.Length)];
                cloud.SetNativeSize();

                clouds.Add(cloud);

                yield return Routine.WaitForSeconds(Random.Range(_minCloudSpawnDelaySeconds, _maxCloudSpawnDelaySeconds), cancellationToken);
            }
        }
    }
}
