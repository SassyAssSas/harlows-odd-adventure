using System;
using UnityEngine;

namespace Violoncello.Harlow.Gameplay {
    [CreateAssetMenu(fileName = "New Character", menuName = "Project/Character")]
    public class Character : GameData.IdentifiableScriptableObject, IEquatable<Character> {
        [field: SerializeField]
        public string Name { get; private set; }

        [field: SerializeField]
        public string Class { get; private set; }

        [field: SerializeField]
        public RuntimeAnimatorController AnimatorController { get; private set; }

        [field: SerializeField]
        public Sprite MenuAvatar { get; private set; }

        [field: SerializeField]
        public Sprite Icon { get; private set; }

        [field: SerializeField]
        public SoulType Soul { get; private set; }

        [field: SerializeField]
        public Color AssociatedColor { get; private set; }

        [field: SerializeField]
        public float AttackMultiplier { get; private set; }

        [field: SerializeField]
        public int DefenseMultiplier { get; private set; }

        [field: SerializeField]
        public Skill[] Skills { get; private set; }

        public bool Equals(Character other) {
            return Id == other.Id;
        }

        public void OnValidate() {
            Skills ??= Array.Empty<Skill>();
        }
    }
}
