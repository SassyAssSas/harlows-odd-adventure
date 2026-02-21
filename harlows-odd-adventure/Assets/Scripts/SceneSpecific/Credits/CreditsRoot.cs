using System;
using System.Collections.Generic;
using System.Runtime.ExceptionServices;
using System.Threading;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements.Experimental;
using Violoncello.Extensions;
using Violoncello.Routines;
using Zenject;

namespace Violoncello.Harlow.Credits {
    public class CreditsRoot : MonoBehaviour {
        [Header("References")]
        [SerializeField]
        private RectTransform _leftCover;

        [SerializeField]
        private RectTransform _rightCover;

        [SerializeField]
        private CanvasGroup _fullCover;

        [SerializeField]
        private RectTransform _floor;

        [SerializeField]
        private OrnamentView _ornament;

        [SerializeField]
        private SoundConfig _backgroundMusic;

        [SerializeField]
        private CloudsManager _cloudsManager;

        [SerializeField]
        private CanvasGroup _mainTitle;

        [SerializeField]
        private CanvasGroup _theEnd;

        [SerializeField]
        private Credits _credits;

        [Header("Covers")]
        [SerializeField]
        private float _coverMoveTimeSeconds;

        [SerializeField]
        private int _coverAboveScreenVerticalPosition = 960;

        [SerializeField]
        private int _coverScreenVerticalPosition = 0;

        [SerializeField]
        private int _coverBelowScreenVerticalPosition = -960;

        [Header("Main Title")]
        [SerializeField]
        private float _mainTitleShowDelaySeconds = 0.5f;

        [SerializeField]
        private float _mainTitleFadeInTimeSeconds = 0.5f;

        [SerializeField]
        private float _mainTitleFadeOutTimeSeconds = 0.5f;

        [Header("The End")]
        [SerializeField]
        private float _fullCoverAppearDelaySeconds = 1f;

        [SerializeField]
        private float _fullCoverFadeInTimeSeconds = 0.5f;

        [SerializeField]
        private float _theEndTextShowDelaySeconds = 0.25f;

        [SerializeField]
        private float _theEndTextShowTimeSeconds = 5.5f;

        [SerializeField]
        private float _theEndTextFadeInTimeSeconds = 1f;

        [SerializeField]
        private float _theEndTextFadeOutTimeSeconds = 2f;

        [Header("Scene Loading")]
        [SerializeField]
        private float _loadSceneDelaySeconds = 1f;

        [SerializeField]
        private string _sceneAfterCreditsName;

        private CancellationTokenSource cts;

        private AudioPlayer _audioPlayer;
        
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

            _cloudsManager.Begin(cancellationToken);

            Routine.Run(UpdateRoutine(cancellationToken));
        }

        private IEnumerator<Routine> UpdateRoutine(CancellationToken cancellationToken) {
            _audioPlayer.StopBackgroundMusic();
            _audioPlayer.PlayOneShot(_backgroundMusic.Name);

            yield return Routine.Sequence()
                                // Show Main Title
                                .WaitForSeconds(_mainTitleShowDelaySeconds, cancellationToken)
                                .Run(FadeInRoutine(_mainTitle, _mainTitleFadeInTimeSeconds, cancellationToken))
                                .WaitForSeconds(0.5f, cancellationToken)

                                // Open and animate the right side of the screen
                                .Run(_ornament.MoveRoutine(6f, cancellationToken))
                                .WaitForSubroutine(MoveCoverRoutine(_rightCover, _coverScreenVerticalPosition, _coverBelowScreenVerticalPosition, cancellationToken))
                                .WaitForSeconds(5.55f - _coverMoveTimeSeconds * 3, cancellationToken)

                                // Switch to the left side of the screen
                                .WaitForSubroutine(FadeOutRoutine(_mainTitle, _mainTitleFadeOutTimeSeconds, cancellationToken))
                                .WaitForSubroutine(MoveCoverRoutine(_rightCover, _coverAboveScreenVerticalPosition, _coverScreenVerticalPosition, cancellationToken))
                                .WaitForSubroutine(MoveCoverRoutine(_leftCover, _coverScreenVerticalPosition, _coverBelowScreenVerticalPosition, cancellationToken))
                                .WaitForSeconds(0.1f, cancellationToken)

                                // Show Credits
                                .WaitForSubroutine(_credits.ShowRoutine(cancellationToken))
                                .WaitForSeconds(_fullCoverAppearDelaySeconds, cancellationToken)

                                // Show The End text
                                .WaitForSubroutine(FadeInRoutine(_fullCover, _fullCoverFadeInTimeSeconds, (t) => Easing.OutCubic(t), cancellationToken))
                                .WaitForSeconds(_theEndTextShowDelaySeconds, cancellationToken)
                                .WaitForSubroutine(FadeInRoutine(_theEnd, _theEndTextFadeInTimeSeconds, (t) => Easing.OutCubic(t), cancellationToken))
                                .WaitForSeconds(_theEndTextShowTimeSeconds, cancellationToken)
                                .WaitForSubroutine(FadeOutRoutine(_theEnd, _theEndTextFadeOutTimeSeconds, (t) => Easing.InCubic(t), cancellationToken))
                                .WaitForSeconds(_loadSceneDelaySeconds, cancellationToken)
                                .Build();

            _cloudsManager.Stop();

            SceneManager.LoadSceneAsync(_sceneAfterCreditsName);
        }

        private IEnumerator<Routine> MoveCoverRoutine(RectTransform cover, int startHeight, int targetHeight, CancellationToken cancellationToken) {
            var startPosition = cover.anchoredPosition.But(y: startHeight);
            var targetPosition = cover.anchoredPosition.But(y: targetHeight);

            cover.anchoredPosition = startPosition;

            yield return Routine.DoOverTime(_coverMoveTimeSeconds, cancellationToken, (t) => {
                cover.anchoredPosition = Vector2.Lerp(startPosition, targetPosition, t);
            });
        }

        private IEnumerator<Routine> FadeInRoutine(CanvasGroup canvasGroup, float timeSeconds, CancellationToken cancellationToken) {
            yield return Routine.DoOverTime(timeSeconds, cancellationToken, (t) => canvasGroup.alpha = t);
        }

        private IEnumerator<Routine> FadeOutRoutine(CanvasGroup canvasGroup, float timeSeconds, CancellationToken cancellationToken) {
            yield return Routine.DoOverTime(timeSeconds, cancellationToken, (t) => canvasGroup.alpha = 1f - t);
        }

        private IEnumerator<Routine> FadeInRoutine(CanvasGroup canvasGroup, float timeSeconds, Func<float, float> easing, CancellationToken cancellationToken) {
            yield return Routine.DoOverTime(timeSeconds, cancellationToken, (t) => canvasGroup.alpha = easing.Invoke(t));
        }

        private IEnumerator<Routine> FadeOutRoutine(CanvasGroup canvasGroup, float timeSeconds, Func<float, float> easing, CancellationToken cancellationToken) {
            yield return Routine.DoOverTime(timeSeconds, cancellationToken, (t) => canvasGroup.alpha = easing.Invoke(1f - t));
        }
    }
}
