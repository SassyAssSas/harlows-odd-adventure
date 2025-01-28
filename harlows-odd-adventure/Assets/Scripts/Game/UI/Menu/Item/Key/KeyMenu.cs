using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Routines;

namespace Violoncello.Bluename {
    public class KeyMenu : Menu {
        private void Start() {
            gameObject.SetActive(false);
        }

        protected override IEnumerator<Routine> OnBrowseRoutine(CancellationToken cancellationToken = default) {
            yield return Routine.NextFrame();
        }
    }
}
