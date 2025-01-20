using UnityEngine;

namespace Violoncello.Services.Generic {
    [CreateAssetMenu(fileName = "New Sound", menuName = "Violoncello/Generic Services/Audio/Sound")]
    public class SoundConfig : ScriptableObject {
        public string Name { get => _name; }
        [SerializeField] private string _name;

        public AudioClip AudioClip { get => _auidoClip; }
        [SerializeField] private AudioClip _auidoClip;

        public float Volume { get => _volume; }
        [SerializeField][Range(0f, 1f)] private float _volume = 1f;
    }
}