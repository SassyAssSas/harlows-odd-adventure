using TMPro;
using UnityEngine;
using Violoncello.Harlow.Global.UI;
using Zenject;

namespace Violoncello.Harlow.Gameplay {
    public class MiniatureStatsDisplay : MonoBehaviour {
        private SessionModel _sessionModel;

        [Inject]
        private void Construct(SessionModel sessionModel) {
            _sessionModel = sessionModel;
        }

        [SerializeField]
        private TextMeshProUGUI _nameDisplay;
        public string Name {
            get => _nameDisplay.text;
            set => _nameDisplay.text = value;
        }

        [SerializeField]
        private TextMeshProUGUI _levelDisplay;
        private int _level;
        public int Level {
            get => _level;
            set {
                _level = value;

                _levelDisplay.text = value.ToString();
            }
        }

        [SerializeField]
        private SlashValueDisplay _healthDisplay;
        public int Health {
            get => _healthDisplay.Value;
            set {
                _healthDisplay.Value = value;
            }
        }

        public int MaxHealth {
            get => _healthDisplay.MaxValue;
            set {
                _healthDisplay.MaxValue = value;
            }
        }

        [SerializeField]
        private TextMeshProUGUI _goldDisplay;
        private int _gold;
        public int Gold {
            get => _gold;
            set {
                _gold = value;

                _goldDisplay.text = value.ToString();
            }
        }

        public void UpdateStats() {
            Name = _sessionModel.PartyMembers[0].Config.Name;
            Level = _sessionModel.PartyMembers[0].Level;
            MaxHealth = _sessionModel.PartyMembers[0].MaxHealth;
            Health = _sessionModel.PartyMembers[0].Health;
            Gold = _sessionModel.Gold;
        }
    }
}
