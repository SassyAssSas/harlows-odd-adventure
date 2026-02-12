using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Extensions;
using Violoncello.Harlow.Gameplay.Encounters;
using Violoncello.Routines;

namespace Violoncello.Harlow.Gameplay {
    public class GasterBlasterBeam : Bullet {
        [SerializeField, GetComponent]
        private BoxCollider2D _boxCollider;
        public BoxCollider2D BoxCollider => _boxCollider;

        public IEnumerator<Routine> PerformRoutine(CancellationToken cancellationToken) {
            Alpha = 1f;

            yield return Routine.WaitForSubroutine(ResizeRoutine(0f, 1f, 0.1f, cancellationToken));

            var delay = 0.075f;
            var minWidth = 0.75f;
            var defWidth = 0.95f;

            yield return Routine.WaitForSubroutine(ResizeRoutine(defWidth, minWidth, delay, cancellationToken));
            yield return Routine.WaitForSubroutine(ResizeRoutine(minWidth, defWidth, delay, cancellationToken));

            yield return Routine.WaitForSubroutine(ResizeRoutine(defWidth, minWidth, delay, cancellationToken));
            yield return Routine.WaitForSubroutine(ResizeRoutine(minWidth, defWidth, delay, cancellationToken));

            yield return Routine.WaitForSubroutine(ResizeRoutine(defWidth, 1.1f, delay, cancellationToken));

            yield return Routine.WaitForAll(
                Routine.Run(ResizeRoutine(1.1f, 0f, 0.25f, cancellationToken)),
                Routine.Run(FadeOutRoutine(0.25f, cancellationToken))
            );
        }

        private IEnumerator<Routine> ResizeRoutine(float startWidth, float targetWidth, float timeSeconds, CancellationToken cancellationToken) {
            var elapsedTime = 0f;

            while (elapsedTime != 1f && !cancellationToken.IsCancellationRequested) {
                elapsedTime = timeSeconds > 0
                    ? Mathf.Clamp01(elapsedTime + Time.deltaTime / timeSeconds)
                    : 1f;

                var width = Mathf.Lerp(startWidth, targetWidth, elapsedTime);

                SpriteRenderer.size = SpriteRenderer.size.But(x: width);
                BoxCollider.size = BoxCollider.size.But(x: width * 0.8f);

                yield return Routine.NextFrame();
            }
        }
    }
}
