using UnityEngine;

namespace Violoncello.Harlow {
    [CreateAssetMenu(menuName = "Project/DevelopmentSettings", fileName = "DevelopmentSettings")]
    public class DevelopmentSettings : ScriptableObject {
        [field: SerializeField]
        public bool SkipEnemyTurns { get; private set; }
    }
}
