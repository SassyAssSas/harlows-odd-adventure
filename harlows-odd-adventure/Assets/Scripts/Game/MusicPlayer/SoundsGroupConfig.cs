using UnityEngine;

namespace Violoncello.Services.Generic {
   [CreateAssetMenu(fileName = "New Sounds Group", menuName = "Violoncello/Generic Services/Audio/Sound Group")]
   public class SoundsGroupConfig : ScriptableObject {
      public string Name { get => _name; }
      [SerializeField] private string _name;

      public float Volume { get => _volume; }
      [SerializeField][Range(0f, 1f)] private float _volume = 1f;

      public SoundConfig[] Sounds { get => _sounds; }
      [SerializeField] private SoundConfig[] _sounds;
   }
}