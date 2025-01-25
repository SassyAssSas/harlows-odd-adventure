using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Routines;

namespace Violoncello.Bluename {
    public abstract class Submenu : MonoBehaviour {
        public abstract IEnumerator<Routine> ShowRoutine(CancellationToken cancellationToken);
    }
}
