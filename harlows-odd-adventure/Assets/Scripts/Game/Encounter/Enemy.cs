using UnityEngine;

namespace Violoncello.Bluename {
    [CreateAssetMenu(fileName = "New Enemy", menuName = "Project/Enemy")]
    public class Enemy : ScriptableObject {
        [field: SerializeField]
        public string Name { get; private set; }

        [field: SerializeField]
        public int MaxHealth { get; private set; }

        [field: SerializeField]
        public Sprite Sprite { get; private set; }
    }
}
