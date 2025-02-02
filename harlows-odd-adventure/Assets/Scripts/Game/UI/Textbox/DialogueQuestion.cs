using UnityEngine;

namespace Violoncello.Bluename {
    public class DialogueQuestion {
        [field: SerializeField, TextArea]
        public string Text { get; private set; }

        [field: SerializeField]
        public string OptionA { get; private set; }

        [field: SerializeField]
        public string OptionB { get; private set; }

        [field: SerializeField]
        public SoundConfig Sound { get; private set; }

        [field: SerializeField]
        public SoundMode SoundMode { get; private set; }

        public bool HasSound => Sound != null;

        public DialogueQuestion(string text, string optionA, string optionB) {
            Text = text;
            OptionA = optionA;
            OptionB = optionB;
        }

        public DialogueQuestion(string text, string optionA, string optionB, SoundConfig soundConfig, SoundMode soundMode) {
            Text = text;
            OptionA = optionA;
            OptionB = optionB;
            Sound = soundConfig;
            SoundMode = soundMode;
        }
    }
}
