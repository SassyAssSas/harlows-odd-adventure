using System;
using UnityEngine;

namespace Violoncello.Harlow {
    [Serializable]
    public class MusicCredit {
        [field: SerializeField]
        public string GameUsage { get; private set; }

        [field: SerializeField]
        public string Author { get; private set; }

        [field: SerializeField]
        public string MusicName { get; private set; }
    }
}
