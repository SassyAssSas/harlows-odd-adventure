using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Routines;

namespace Violoncello.Harlow.Credits {
    public class Credits : MonoBehaviour {
        [SerializeField]
        private CreditsPage[] _pages;

        [SerializeField]
        private float _nextPageDelaySeconds = 0.2f;

        public IEnumerator<Routine> ShowRoutine(CancellationToken cancellationToken) {
            foreach (var page in _pages) {
                if (cancellationToken.IsCancellationRequested) {
                    break;
                }

                yield return Routine.WaitForSubroutine(page.ShowRoutine(cancellationToken));

                yield return Routine.WaitForSeconds(_nextPageDelaySeconds, cancellationToken);
            }
        }
    }
}
