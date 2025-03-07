using System;
using UnityEngine;

namespace Violoncello.Harlow.Global.UI {
    [Serializable]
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

        [field: SerializeField, Range(0, 2)]
        public int ButtonsRowId { get; private set; }

        public bool HasSound => Sound != null;

        public DialogueQuestion(string text, int buttonsRowId, string optionA, string optionB) {
            if (buttonsRowId < 0 || buttonsRowId > 2) {
                throw new Exception(GetButtonsRowIdOutOfRangeExceptionMessage(buttonsRowId));
            }

            Text = text;
            OptionA = optionA;
            OptionB = optionB;
            ButtonsRowId = buttonsRowId;
        }

        public DialogueQuestion(string text, int buttonsRowId, string optionA, string optionB, SoundConfig soundConfig, SoundMode soundMode) {
            if (buttonsRowId < 0 || buttonsRowId > 2) {
                throw new Exception(GetButtonsRowIdOutOfRangeExceptionMessage(buttonsRowId));
            }

            Text = text;
            OptionA = optionA;
            OptionB = optionB;
            Sound = soundConfig;
            SoundMode = soundMode;
            ButtonsRowId = buttonsRowId;
        }

        private string GetButtonsRowIdOutOfRangeExceptionMessage(int value) {
            return $"ButtonsLine is out of range. Make sure it's between 0 and 2 inclusively. Given value: {value}";
        }
    }
}
