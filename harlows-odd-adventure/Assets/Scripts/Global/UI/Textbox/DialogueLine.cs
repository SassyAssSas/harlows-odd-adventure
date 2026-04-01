using System;
using UnityEngine;

namespace Violoncello.Harlow.Global.UI {
    [Serializable]
    public class DialogueLine {
        [field: SerializeField]
        public Sprite Avatar { get; private set; }

        [field: SerializeField]
        public TextLine TextLine { get; set; }

        public DialogueLine(Sprite avatar, TextLine textLine) {
            Avatar = avatar;
            TextLine = textLine;
        }

        public DialogueLine(TextLine textLine) {
            TextLine = textLine;
        }
    }
}
