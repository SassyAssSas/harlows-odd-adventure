using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using UnityEngine.UI;
using Violoncello.Routines;
using Zenject;

namespace Violoncello.Harlow.Credits {
    public class CloudsManager : MonoBehaviour {
        [SerializeField, Min(1)]
        private float _movementSpeed;

        [SerializeField]
        private Sprite[] _cloudsSprites;

        private ImageViewPool _imageViewPool;

        private List<Image> spawnedImages = new();

        [Inject]
        private void Construct(ImageViewPool imageViewPool) {
            _imageViewPool = imageViewPool;
        }

        public IEnumerator<Routine> PerformRoutine(CancellationToken cancellationToken) {
            yield return Routine.WaitForAll(
                Routine.Run(SpawnCloudsRoutine(cancellationToken)),
                Routine.Run(MoveCloudsRoutine(cancellationToken))
            );
        }

        private IEnumerator<Routine> MoveCloudsRoutine(CancellationToken cancellationToken) {
            var imagesToDespawn = new Queue<Image>();
            
            while (!cancellationToken.IsCancellationRequested) {
                yield return Routine.NextFrame();

                foreach (var image in spawnedImages) {
                    image.rectTransform.anchoredPosition += Time.deltaTime * _movementSpeed * Vector2.down;

                    if (image.rectTransform.anchoredPosition.y < -300) {
                        imagesToDespawn.Enqueue(image);
                    }
                }

                while (imagesToDespawn.TryDequeue(out Image image)) {
                    spawnedImages.Remove(image);
                    _imageViewPool.Despawn(image);
                }
            }
        }

        private IEnumerator<Routine> SpawnCloudsRoutine(CancellationToken cancellationToken) {
            while (!cancellationToken.IsCancellationRequested) {
                yield return Routine.WaitForSeconds(Random.Range(5f, 8f), cancellationToken);

                var sprite = _cloudsSprites[Random.Range(0, _cloudsSprites.Length)];

                spawnedImages.Add(_imageViewPool.Spawn(new(-164, 300), sprite));
            }
        }
    }
}
