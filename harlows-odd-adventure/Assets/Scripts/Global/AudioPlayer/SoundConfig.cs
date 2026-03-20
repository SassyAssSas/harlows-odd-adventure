using UnityEngine;

namespace Violoncello.Harlow {
    [CreateAssetMenu(fileName = "New Sound", menuName = "Violoncello/Generic Services/Audio/Sound")]
    public class SoundConfig : ScriptableObject {
        [SerializeField]
        private bool _matchNameAndAudioFileName = true;

        [SerializeField]
        private string _name;
        public string Name => _name;

        [SerializeField]
        private AudioClip _auidoClip; // I noticed it too late. I don't wanna reassign 70 audioclips so it stays...
        public AudioClip AudioClip => _auidoClip;

        [SerializeField]
        [Range(0f, 1f)]
        private float _volume = 1f;
        public float Volume => _volume;

        [field: SerializeField]
        public SoundType SoundType { get; private set; }

        public void Reset() {
            _matchNameAndAudioFileName = true;
        }

        public void OnValidate() {
            if (_auidoClip != null && _matchNameAndAudioFileName) {
                _name = _auidoClip.name;
            }
        }
    }
}