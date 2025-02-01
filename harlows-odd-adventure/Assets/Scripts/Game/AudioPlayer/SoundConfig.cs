using UnityEngine;

namespace Violoncello.Bluename {
    [CreateAssetMenu(fileName = "New Sound", menuName = "Violoncello/Generic Services/Audio/Sound")]
    public class SoundConfig : ScriptableObject {
        [SerializeField]
        private string _name;
        public string Name { get => _name; }

        [SerializeField]
        private AudioClip _auidoClip;
        public AudioClip AudioClip { get => _auidoClip; }

        [SerializeField]
        [Range(0f, 1f)]
        private float _volume = 1f;
        public float Volume { get => _volume; }

        [field: SerializeField]
        public SoundType SoundType { get; private set; }
    }
}