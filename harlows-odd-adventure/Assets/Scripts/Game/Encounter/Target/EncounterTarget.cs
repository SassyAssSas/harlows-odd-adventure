using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Extensions;
using Violoncello.Routines;

namespace Violoncello.Bluename.Encounters {
    public class EncounterTarget : MonoBehaviour {
        [SerializeField]
        private RectTransform _background;

        [SerializeField]
        private ReticleView _topReticle;

        [SerializeField]
        private ReticleView _middleReticle;

        [SerializeField]
        private ReticleView _bottomReticle;

        [SerializeField]
        private float _backgroundShrinkTimeSeconds = 0.5f;

        [SerializeField]
        private float _leftStartPointX;

        [SerializeField]
        private float _rightStartPointX;

        [SerializeField]
        private float _reticleMovementSpeed;

        [SerializeField]
        private float _centerBorderDistance;

        private InputService input;

        private ReticleView[] reticles;

        private Queue<ReticleView> hitsQueue;

        private float backgroundDefaultWidth;

        private void Awake() {
            input = new();

            backgroundDefaultWidth = _background.sizeDelta.x;

            hitsQueue = new();

            reticles = new ReticleView[] {
                _topReticle,
                _middleReticle,
                _bottomReticle
            };
        }

        private void OnEnable() {
            input.Enable();
        }

        private void OnDisable() {
            input.Disable();
        }

        private void OnDestroy() {
            input.Disable();
            input.Dispose();
        }

        private void Reset() {
            _leftStartPointX = -250f;
            _rightStartPointX = 250f;
            _centerBorderDistance = 277f;
            _reticleMovementSpeed = 5f;
        }

        public void Show() {
            gameObject.SetActive(true);
        }

        public void Hide() {
            gameObject.SetActive(false); 
        }

        public void ResetBackground() {
            _background.sizeDelta = _background.sizeDelta.But(x: backgroundDefaultWidth);
        }

        public IEnumerator<Routine> ShirnkBackgroundRoutine(CancellationToken cancellationToken) {
            var elapsedTime = 0f;

            while (elapsedTime != 1 && !cancellationToken.IsCancellationRequested) {
                elapsedTime = _backgroundShrinkTimeSeconds > 0
                    ? Mathf.Clamp01(elapsedTime + Time.deltaTime / _backgroundShrinkTimeSeconds)
                    : 1f;

                _background.sizeDelta = _background.sizeDelta.But(x: backgroundDefaultWidth * (1f - elapsedTime));

                yield return Routine.NextFrame();
            }
        }

        public IEnumerator<Routine> HitRoutine(HeapContainer<float> accuracy, ReticleType reticleType, ReticleSize reticleSize, ReticleSpawnSide spawnSide, Color reticleColor, CancellationToken cancellationToken) {
            var reticle = GetReticleViewByReticleType(reticleType);

            reticle.ResetReticle();
            reticle.gameObject.SetActive(true);
            reticle.Color = reticleColor;
            reticle.Size = reticleSize;
            reticle.RectTransform.anchoredPosition = spawnSide == ReticleSpawnSide.Left
                ? reticle.RectTransform.anchoredPosition.But(x: _leftStartPointX)
                : reticle.RectTransform.anchoredPosition.But(x: _rightStartPointX);

            var movementDirection = spawnSide == ReticleSpawnSide.Left
                ? Vector2.right
                : Vector2.left;

            hitsQueue.Enqueue(reticle);

            while (!cancellationToken.IsCancellationRequested) {
                if (input.Player.Z.WasPressedThisFrame() && reticle == hitsQueue.Peek()) {
                    yield return Routine.NextFrame();

                    hitsQueue.Dequeue();

                    accuracy.Value = Mathf.InverseLerp(_centerBorderDistance, 0, Mathf.Abs(reticle.RectTransform.anchoredPosition.x));

                    Routine.Run(reticle.DisappearRoutine(cancellationToken));
                    break;
                }

                reticle.RectTransform.anchoredPosition += Time.deltaTime * _reticleMovementSpeed * movementDirection;

                if (Mathf.Abs(reticle.RectTransform.anchoredPosition.x) >= _centerBorderDistance) {
                    yield return Routine.NextFrame();

                    hitsQueue.Dequeue();

                    accuracy.Value = 0f;

                    Routine.Run(reticle.DisappearRoutine(cancellationToken));
                    break;
                }

                yield return Routine.NextFrame();
            }

        }

        private ReticleView GetReticleViewByReticleType(ReticleType type) {
            return type switch {
                ReticleType.Top => _topReticle,
                ReticleType.Middle => _middleReticle,
                ReticleType.Bottom => _bottomReticle,
                _ => throw new System.NotImplementedException(),
            };
        }
    }
}
