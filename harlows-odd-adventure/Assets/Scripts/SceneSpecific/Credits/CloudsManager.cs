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
        private Vector2 _firstSpawnPosition = new Vector2(0, 0);

        [SerializeField]
        private Vector2 _spawnPosition = new Vector2(0, 300);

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
            var spriteId = Random.Range(0, _cloudsSprites.Length);

            clouds.Add(SpawnCloud(_firstSpawnPosition, 0));

            spriteId = GetNextCloudSpriteId(spriteId);

            while (!cancellationToken.IsCancellationRequested) {
                clouds.Add(SpawnCloud(_spawnPosition, spriteId));

                spriteId = GetNextCloudSpriteId(spriteId);

                yield return Routine.WaitForSeconds(Random.Range(_minCloudSpawnDelaySeconds, _maxCloudSpawnDelaySeconds), cancellationToken);
            }
        }

        private Image SpawnCloud(Vector2 position, int spriteId) {
            var cloud = Instantiate(_cloudPrefab, transform);

            cloud.rectTransform.anchoredPosition = position;

            cloud.sprite = _cloudsSprites[spriteId];
            cloud.SetNativeSize();

            return cloud;
        }

        private int GetNextCloudSpriteId(int currentId) {
            return currentId + 1 >= _cloudsSprites.Length
                    ? 0
                    : currentId + 1;
        }
    }
}
