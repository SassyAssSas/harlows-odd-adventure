using System.Linq;
using UnityEngine;
using Zenject;

namespace Violoncello.Harlow.Gameplay.Encounters {
    [RequireComponent(typeof(SpriteRenderer), typeof(BoxCollider2D))]
    public class DefaultSoul : Soul {
        [Header("Ability Cost")]
        [SerializeField]
        private int _dashTensionPointsCost;

        private SessionModel _sessionModel;
        private EncounterModel _encounterModel;
        private EncounterView _encounterView;

        [Inject]
        private void Construct(SessionModel sessionModel, EncounterModel encounterModel, EncounterView encounterView) {
            _sessionModel = sessionModel;
            _encounterModel = encounterModel;
            _encounterView = encounterView;
        }

        protected override bool GetCanDash() {
            return _sessionModel.PartyMembers.Any(c => c.BoostSlot.TryGetEquipment(out BoostItem boost) && boost.EnableDashAbility); ;
        }

        protected override bool GetIncreaseGrazeArea() {
            return _sessionModel.PartyMembers.Any(c => c.BoostSlot.TryGetEquipment(out BoostItem boost) && boost.IncreaseGrazeArea);
        }

        protected override int GetExtraInvincibilityFrames() {
            return _sessionModel.PartyMembers.Sum(c => c.BoostSlot.TryGetEquipment(out BoostItem boost) ? boost.ExtraInvincibilityFrames : 0); ;
        }

        protected override bool TryPayForDash() {
            if (_encounterModel.TensionPoints >= _dashTensionPointsCost) {
                _encounterModel.TensionPoints -= _dashTensionPointsCost;
                _encounterView.TensionPointsBar.SetValue(_encounterModel.TensionPoints);
                return true;
            }

            return false;
        }
    }
}
