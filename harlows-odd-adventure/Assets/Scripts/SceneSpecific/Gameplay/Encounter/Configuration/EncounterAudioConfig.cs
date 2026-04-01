using UnityEngine;

namespace Violoncello.Harlow.Gameplay {
    [CreateAssetMenu(fileName = "encounter-audio-config", menuName = "Project/Encounters/Audio Config")]
    public class EncounterAudioConfig : ScriptableObject {
        [field: SerializeField]
        public SoundConfig TextSfx { get; private set; }

        [field: SerializeField]
        public SoundConfig EnemyDealingDamageSfx { get; private set; }

        [field: SerializeField]
        public SoundConfig EnemyGettingDamagedSfx { get; private set; }

        [field: SerializeField]
        public SoundConfig EnemyChargingUp { get; private set; }

        [field: SerializeField]
        public SoundConfig SlashSfx { get; private set; }

        [field: SerializeField]
        public SoundConfig LevelUpSfx { get; private set; }

        [field: SerializeField]
        public SoundConfig HitBlockedSfx { get; private set; }

        [field: SerializeField]
        public SoundConfig FleeSfx { get; private set; }

        [field: SerializeField]
        public SoundConfig HealSfx { get; private set; }

        [field: SerializeField]
        public SoundConfig HurtSfx { get; private set; }

        [field: SerializeField]
        public SoundConfig[] DeathScreams { get; private set; }
    }
}
