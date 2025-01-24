using System;
using UnityEngine;

namespace Violoncello.Bluename {
    [Serializable]
    public class DialogueLine {
        [field: SerializeField]
        public Sprite Avatar { get; private set; }

        [field: SerializeField, TextArea]
        public string Text { get; private set; }

        [field: SerializeField, Min(1)]
        public float TextPlaybackSpeed { get; private set; }

        [field: SerializeField]
        public SoundConfig Sound { get; private set; }

        [field: SerializeField]
        public SoundMode SoundMode { get; private set; }

        public bool HasSound => Sound != null;

        public DialogueLine(string text, float playbackSpeed, Sprite avatar = null) {
            Text = text;
            TextPlaybackSpeed = playbackSpeed;
            Avatar = avatar;
        }

        public DialogueLine(string text, float playbackSpeed, SoundMode soundMode, SoundConfig sound, Sprite avatar = null) {
            Text = text;
            TextPlaybackSpeed = playbackSpeed;
            Avatar = avatar;
            Sound = sound;
            SoundMode = soundMode;
        }
    }
}
