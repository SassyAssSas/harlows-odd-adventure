using System.Collections.Generic;
using System.Threading;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Violoncello.Extensions;
using Violoncello.Routines;
using Zenject;

namespace Violoncello.Harlow {
    public class CreditsRoot : MonoBehaviour {
        [SerializeField]
        private RectTransform _leftCover;

        [SerializeField]
        private RectTransform _rightCover;

        [SerializeField]
        private RectTransform _floor;

        [SerializeField]
        private OrnamentView _ornament;

        [SerializeField]
        private SoundConfig _backgroundMusic;

        [SerializeField]
        private CloudsManager _cloudsManager;

        [SerializeField]
        private CanvasGroup _title;

        [SerializeField]
        private float _coverMoveTimeSeconds;

        [SerializeField]
        private CreditsPage[] _credits;

        private CancellationTokenSource cts;

        private AudioPlayer _audioPlayer;
        
        private const int CoverAboveScreenHeight = 960;
        private const int CoverScreenHeight = 0;
        private const int CoverBelowScreenHeight = -960;

        [Inject]
        private void Construct(AudioPlayer audioPlayer) {
            _audioPlayer = audioPlayer;
        }

        private void Awake() {
            cts = new();
        }

        private void Start() {
            Routine.Run(StartRoutine(cts.Token));
        }

        private void OnDestroy() {
            cts?.Cancel();
            cts?.Dispose();
        }

        private IEnumerator<Routine> StartRoutine(CancellationToken cancellationToken) {
            yield return Routine.NextFrame();

            Routine.Run(_cloudsManager.PerformRoutine(cancellationToken));
            Routine.Run(UpdateRoutine(cancellationToken));
        }

        private IEnumerator<Routine> UpdateRoutine(CancellationToken cancellationToken) {
            _audioPlayer.StopBackgroundMusic();
            _audioPlayer.PlayOneShot(_backgroundMusic.Name);

            yield return Routine.WaitForSeconds(0.5f);

            Routine.Run(FadeInRoutine(_title, 0.5f, cancellationToken));

            yield return Routine.WaitForSeconds(0.5f);

            var cts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            Routine.Run(_ornament.MoveRoutine(cts.Token));

            yield return Routine.WaitForSubroutine(MoveCoverRoutine(_rightCover, CoverScreenHeight, CoverBelowScreenHeight, cancellationToken));

            yield return Routine.WaitForSeconds(4.7f);

            yield return Routine.WaitForSubroutine(FadeOutRoutine(_title, 0.5f, cancellationToken));

            yield return Routine.WaitForSubroutine(MoveCoverRoutine(_rightCover, CoverAboveScreenHeight, CoverScreenHeight, cancellationToken));

            cts.Cancel();
            cts.Dispose();

            yield return Routine.WaitForSubroutine(MoveCoverRoutine(_leftCover, CoverScreenHeight, CoverBelowScreenHeight, cancellationToken));

            yield return Routine.WaitForSeconds(0.1f);

            foreach (var page in _credits) {
                yield return Routine.WaitForSubroutine(page.ShowRoutine(cancellationToken));

                if (cancellationToken.IsCancellationRequested) {
                    break;
                }

                yield return Routine.WaitForSeconds(0.5f);
            }


        }

        private IEnumerator<Routine> MoveCoverRoutine(RectTransform cover, int startHeight, int targetHeight, CancellationToken cancellationToken) {
            var startPosition = cover.anchoredPosition.But(y: startHeight);
            var targetPosition = cover.anchoredPosition.But(y: targetHeight);

            cover.anchoredPosition = startPosition;

            var elapsedTime = 0f;

            while (elapsedTime != 1f && !cancellationToken.IsCancellationRequested) {
                yield return Routine.NextFrame();

                elapsedTime = _coverMoveTimeSeconds > 0
                    ? Mathf.Clamp01(elapsedTime + Time.deltaTime / _coverMoveTimeSeconds)
                    : 1f;

                cover.anchoredPosition = Vector2.Lerp(startPosition, targetPosition, elapsedTime);
            }
        }

        private IEnumerator<Routine> FadeInRoutine(CanvasGroup canvasGroup, float timeSeconds, CancellationToken cancellationToken) {
            var elapsedTime = 0f;

            while (elapsedTime != 1f && !cancellationToken.IsCancellationRequested) {
                yield return Routine.NextFrame();

                elapsedTime = _coverMoveTimeSeconds > 0
                    ? Mathf.Clamp01(elapsedTime + Time.deltaTime / timeSeconds)
                    : 1f;

                canvasGroup.alpha = elapsedTime;
            }
        }

        private IEnumerator<Routine> FadeOutRoutine(CanvasGroup canvasGroup, float timeSeconds, CancellationToken cancellationToken) {
            var elapsedTime = 0f;

            while (elapsedTime != 1f && !cancellationToken.IsCancellationRequested) {
                yield return Routine.NextFrame();

                elapsedTime = _coverMoveTimeSeconds > 0
                    ? Mathf.Clamp01(elapsedTime + Time.deltaTime / timeSeconds)
                    : 1f;

                canvasGroup.alpha = 1f - elapsedTime;
            }
        }
    }
}
