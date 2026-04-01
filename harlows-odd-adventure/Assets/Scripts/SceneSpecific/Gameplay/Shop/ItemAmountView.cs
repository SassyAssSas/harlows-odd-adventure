using TMPro;
using UnityEngine;
using Violoncello.Extensions;
using Zenject;

namespace Violoncello.Harlow.Gameplay {
    public class ItemAmountView : MonoBehaviour {
        [SerializeField, GetComponent]
        private RectTransform _rectTransform;

        [SerializeField, GetComponent]
        private TextMeshProUGUI _textMeshPro;

        private SessionModel _sessionModel;

        private int _amount;
        public int Amount {
            get => _amount;
            set {
                _amount = value;

                _textMeshPro.text = $"{value}/99";
            }
        }

        [Inject]
        private void Construct(SessionModel sessionModel) {
            _sessionModel = sessionModel;
        }

        private void OnEnable() {
            _sessionModel.Gold.ValueChanged += OnValueChanged;
        }

        private void OnDisable() {
            _sessionModel.Gold.ValueChanged -= OnValueChanged;
        }

        private void OnDestroy() {
            _sessionModel.Gold.ValueChanged -= OnValueChanged;
        }

        private void OnValueChanged(IReadOnlyObservable<int> sender, int value) {
            var scale = value > 9999
                ? 1
                : 2;

            _rectTransform.sizeDelta = _rectTransform.sizeDelta.But(y: 9 * scale);
            _textMeshPro.fontSize = scale * 16;
        }
    }
}
