using System;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Extensions;
using Violoncello.Routines;
using Zenject;

namespace Violoncello.Harlow.Gameplay.Encounters {
    public class EncounterTarget : MonoBehaviour {
        [SerializeField]
        private RectTransform _background;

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

        [SerializeField]
        private Vector2 _fullSize;

        [SerializeField]
        private Vector2 _halfSize;

        [SerializeField]
        private Vector2 _thirdSize;

        [SerializeField]
        private float _fullSizeVerticalPosition;

        [SerializeField]
        private float[] _halfSizeVerticalPositions;

        [SerializeField]
        private float[] _thirdSizeVerticalPositions;

        [SerializeField]
        private float _backgroundDefaultWidth;

        private InputService input;

        private LinkedList<ReticleMetadata> allActiveReticles;

        private CancellationTokenSource reticleFlickerCts;
        private List<ReticleView> spawnedReticles;

        private ReticleView.Pool _reticlePool;
        private AudioPlayer _audioPlayer;

        [Inject]
        private void Construct(AudioPlayer audioPlayer, ReticleView.Pool reticlePool) {
            _reticlePool = reticlePool;
            _audioPlayer = audioPlayer;
        }

        private void Awake() {
            input = new();
            
            allActiveReticles = new();
            spawnedReticles = new();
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

        public void ResetBackground() {
            _background.sizeDelta = _background.sizeDelta.But(x: _backgroundDefaultWidth);
        }

        public IEnumerator<Routine> DisappearRoutine(CancellationToken cancellationToken) {
            var elapsedTime = 0f;

            DespawnAllReticles();

            while (elapsedTime != 1 && !cancellationToken.IsCancellationRequested) {
                elapsedTime = _backgroundShrinkTimeSeconds > 0
                    ? Mathf.Clamp01(elapsedTime + Time.deltaTime / _backgroundShrinkTimeSeconds)
                    : 1f;

                _background.sizeDelta = _background.sizeDelta.But(x: _backgroundDefaultWidth * (1f - elapsedTime));

                yield return Routine.NextFrame();
            }
        }

        public IEnumerator<Routine> HitRoutine(HeapContainer<float> accuracyContainer, ReticleQueueSettings reticleQueueSettings, CancellationToken cancellationToken, Action<int, float> OnHit = null) {
            reticleFlickerCts ??= CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);

            var accuracy = 0f;
            var accuracyWeightPerReticle = 1f / reticleQueueSettings.Amount;

            var localReticles = new LinkedList<ReticleMetadata>();
            
            Routine.Run(SpawnReticles(localReticles, reticleQueueSettings, cancellationToken));

            var movementDirection = reticleQueueSettings.SpawnSide == ReticleSpawnSide.Left
                ? Vector2.right
                : Vector2.left;

            var hits = 0;

            while (hits != reticleQueueSettings.Amount && !cancellationToken.IsCancellationRequested) {
                if (localReticles.Count > 0) {
                    var closestLocalReticle = localReticles.First.Value;
                    var closestReticle = allActiveReticles.First.Value;

                    foreach (var reticle in localReticles) {
                        reticle.View.PixelPerfectRectTransform.RawAnchoredPosition += Time.deltaTime * _reticleMovementSpeed * movementDirection;
                    }

                    if (Mathf.Abs(closestLocalReticle.View.PixelPerfectRectTransform.RawAnchoredPosition.x) >= _centerBorderDistance) {
                        yield return Routine.NextFrame();

                        allActiveReticles.RemoveFirst();
                        localReticles.RemoveFirst();

                        hits++;

                        OnHit?.Invoke(hits, 0f);

                        Routine.Run(closestLocalReticle.View.FlickerRoutine(reticleFlickerCts.Token));

                        continue;
                    }

                    if (input.Player.Z.WasPressedThisFrame()) {
                        if (closestLocalReticle.View == closestReticle.View) {
                            yield return Routine.NextFrame();

                            allActiveReticles.RemoveFirst();
                            localReticles.RemoveFirst();

                            var reticleAccuracy = Mathf.InverseLerp(_centerBorderDistance, 0, Mathf.Abs(closestLocalReticle.View.PixelPerfectRectTransform.RawAnchoredPosition.x));

                            accuracy += accuracyWeightPerReticle * reticleAccuracy;

                            hits++;

                            OnHit?.Invoke(hits, reticleAccuracy);

                            if (!string.IsNullOrEmpty(reticleQueueSettings.HitSoundName)) {
                                _audioPlayer.PlayOneShot(reticleQueueSettings.HitSoundName);
                            }

                            Routine.Run(closestLocalReticle.View.FlickerRoutine(reticleFlickerCts.Token));

                            continue;
                        }

                        const float middleWidth = 20f;

                        var closestLocalReticleX = closestLocalReticle.View.PixelPerfectRectTransform.RawAnchoredPosition.x;
                        var closestReticleX = closestReticle.View.PixelPerfectRectTransform.RawAnchoredPosition.x;

                        var distanceFromEachOther = Mathf.Abs(closestReticleX - closestLocalReticleX);
                        var closeToMiddle = Mathf.Abs(closestReticleX) < middleWidth / 2 || Mathf.Abs(closestLocalReticleX) < middleWidth / 2;
                        var followingSameDirection = closestLocalReticle.SpawnSide == closestReticle.SpawnSide;

                        if (distanceFromEachOther < middleWidth && (closeToMiddle || followingSameDirection)) {
                            yield return Routine.NextFrame();

                            allActiveReticles.Remove(closestLocalReticle);
                            localReticles.RemoveFirst();

                            var reticleAccuracy = Mathf.InverseLerp(_centerBorderDistance, 0, Mathf.Abs(closestLocalReticle.View.PixelPerfectRectTransform.RawAnchoredPosition.x));

                            accuracy += accuracyWeightPerReticle * reticleAccuracy;

                            OnHit?.Invoke(hits, reticleAccuracy);

                            if (!string.IsNullOrEmpty(reticleQueueSettings.HitSoundName)) {
                                _audioPlayer.PlayOneShot(reticleQueueSettings.HitSoundName);
                            }

                            hits++;

                            Routine.Run(closestLocalReticle.View.FlickerRoutine(reticleFlickerCts.Token));

                            continue;
                        }
                    }
                }

                yield return Routine.NextFrame();
            }

            accuracyContainer.Value = accuracy;
        }

        private IEnumerator<Routine> SpawnReticles(LinkedList<ReticleMetadata> reticles, ReticleQueueSettings settings, CancellationToken cancellationToken) {
            yield return Routine.WaitForSeconds(settings.FirstSpawnDelaySeconds);

            var size = settings.TotalRowsAmount switch {
                1 => _fullSize,
                2 => _halfSize,
                3 => _thirdSize,
                _ => throw new System.NotImplementedException(),
            };

            var spawnY = settings.TotalRowsAmount switch {
                1 => _fullSizeVerticalPosition,
                2 => _halfSizeVerticalPositions[settings.RowOrderId],
                3 => _thirdSizeVerticalPositions[settings.RowOrderId],
                _ => throw new System.NotImplementedException(),
            };

            var spawnX = settings.SpawnSide == ReticleSpawnSide.Left
                ? _leftStartPointX
                : _rightStartPointX;

            var position = new Vector2(spawnX, spawnY);

            for (int i = 0; i < settings.Amount; i++) {
                if (cancellationToken.IsCancellationRequested) {
                    break;
                }

                var reticle = _reticlePool.Spawn(position, size, settings.Color);
                var metadata = new ReticleMetadata(reticle, settings.SpawnSide);

                reticles.AddLast(metadata);
                allActiveReticles.AddLast(metadata);
                spawnedReticles.Add(reticle);

                yield return Routine.WaitForSeconds(settings.SpawnDelaySeconds);
            }
        }

        private void DespawnAllReticles() {
            reticleFlickerCts?.Cancel();
            reticleFlickerCts?.Dispose();
            reticleFlickerCts = null;

            if (spawnedReticles != null) {
                foreach (var reticle in spawnedReticles) {
                    _reticlePool.Despawn(reticle);
                }

                spawnedReticles.Clear();
            }
        }

        private readonly struct ReticleMetadata {
            public readonly ReticleView View { get; }
            public readonly ReticleSpawnSide SpawnSide { get; }

            public ReticleMetadata(ReticleView view, ReticleSpawnSide spawnSide) {
                View = view;
                SpawnSide = spawnSide;
            }
        }
    }
}
