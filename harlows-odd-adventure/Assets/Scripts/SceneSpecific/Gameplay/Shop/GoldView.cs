using TMPro;
using UnityEngine;
using Zenject;

namespace Violoncello.Harlow.Gameplay {
    [RequireComponent(typeof(TextMeshProUGUI), typeof(RectTransform))]
    public class GoldView : MonoBehaviour {
        [SerializeField, GetComponent]
        private TextMeshProUGUI _textMeshPro;
        
        private SessionModel _sessionModel;

        [Inject]
        private void Construct(SessionModel sessionModel) {
            _sessionModel = sessionModel;
        }

        private void OnEnable() {
            _textMeshPro.text = $"{_sessionModel.Gold.Value}G";

            _sessionModel.Gold.ValueChanged += OnValueChanged;
        }

        private void OnDisable() {
            _sessionModel.Gold.ValueChanged -= OnValueChanged;
        }

        private void OnDestroy() {
            _sessionModel.Gold.ValueChanged -= OnValueChanged;
        }

        private void OnValueChanged(IReadOnlyObservable<int> sender, int value) {
            _textMeshPro.text = $"{value}G";
        }
    }
}
