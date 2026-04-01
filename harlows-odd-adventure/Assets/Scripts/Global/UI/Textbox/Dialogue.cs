using System.Linq;
using UnityEngine;

namespace Violoncello.Harlow.Global.UI {
    [CreateAssetMenu(fileName = "Dialogue", menuName = "Project/Dialogue", order = 0)]
    public class Dialogue : ScriptableObject {
        [field: SerializeField]
        public DialogueLine[] Lines { get; private set; }

        public bool AnyLineHasVoiceDub => Lines?.Any(l => l.TextLine.HasVoiceDub) ?? false;
    }
}
