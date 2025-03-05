using TMPro;
using UnityEngine;
using Violoncello.Extensions;
using Zenject;

namespace Violoncello.Harlow.Gameplay {
    [RequireComponent(typeof(TextMeshProUGUI))]
    public class GoldView : MonoBehaviour {
        private TextMeshProUGUI _textMeshProBuffer;
        private TextMeshProUGUI TextMeshPro => this.GetComponentBuffer(ref _textMeshProBuffer);

        private SessionModel _sessionModel;

        [Inject]
        private void Construct(SessionModel sessionModel) {
            _sessionModel = sessionModel;
        }

        private void OnEnable() {
            TextMeshPro.text = $"{_sessionModel.Gold.Value} G";

            _sessionModel.Gold.ValueChanged += UpdateValue;
        }

        private void OnDisable() {
            _sessionModel.Gold.ValueChanged -= UpdateValue;
        }

        private void OnDestroy() {
            _sessionModel.Gold.ValueChanged -= UpdateValue;
        }

        private void UpdateValue(IReadOnlyObservable<int> sender, int value) {
            TextMeshPro.text = $"{value} G";
        }
    }
}
