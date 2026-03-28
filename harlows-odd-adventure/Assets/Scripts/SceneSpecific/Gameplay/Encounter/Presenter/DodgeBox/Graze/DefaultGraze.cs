using System.Linq;
using UnityEngine;
using Zenject;

namespace Violoncello.Harlow.Gameplay.Encounters {
    [RequireComponent(typeof(SpriteRenderer))]
    public class DefaultGraze : Graze {
        private SessionModel _sessionModel;
        private EncounterModel _encounterModel;
        private EncounterView _encounterView;
        
        [Inject]
        private void Construct(SessionModel sessionModel, EncounterModel encounterModel, EncounterView encounterView) {
            _sessionModel = sessionModel;
            _encounterModel = encounterModel;
            _encounterView = encounterView;
        }

        protected override void OnMainGraze(float tensionPoints) {
            _encounterModel.TensionPoints += tensionPoints;
            _encounterView.TensionPointsBar.SetValue(_encounterModel.RoundTensionPoints, false);
        }

        protected override int GetGrazeAreaScale() {
            return 1 + _sessionModel.PartyMembers.Sum(c => c.BoostSlot.TryGetEquipment(out BoostItem boost) && boost.IncreaseGrazeArea ? 1 : 0);
        }

        protected override void OnSecondaryGraze() {
            _encounterModel.TensionPoints += SecondaryTensionPointsAmount;
            _encounterView.TensionPointsBar.SetValue(_encounterModel.RoundTensionPoints, false);
        }
    }
}
