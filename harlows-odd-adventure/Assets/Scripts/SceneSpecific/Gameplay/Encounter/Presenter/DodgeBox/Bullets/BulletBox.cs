using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Routines;

namespace Violoncello.Harlow.Gameplay {
    [RequireComponent(typeof(SpriteRenderer))]
    public class BulletBox : PixelPerfectMonobehaviour {
        [SerializeField]
        private SpriteRenderer _spriteRenderer;

        [SerializeField]
        private Sprite[] _frames;

        [SerializeField]
        private float _delaySeconds;

        public IEnumerator<Routine> FlickerRoutine(CancellationToken cancellationToken) {
            while (!cancellationToken.IsCancellationRequested) {
                for (int i = 0; i < _frames.Length; i++) {
                    _spriteRenderer.sprite = _frames[i];

                    yield return Routine.WaitForSeconds(_delaySeconds, cancellationToken);
                }

                yield return Routine.NextFrame();
            }
        }

        public IEnumerator<Routine> ExplodeAndDisappearRoutine(CancellationToken cancellationToken) {
            yield break;
        }
    }
}
 