using TMPro;
using UnityEngine;

namespace Violoncello.Bluename {
    [RequireComponent(typeof(TextMeshProUGUI))]
    public class TextboxTextButton : MenuButton {
        [SerializeField]
        private Font _font;

        [SerializeField]
        private string _text;
        public string Text {
            get => _text;
            set {
                _text = value;

                UpdateDisplayText();
            }
        }

        [SerializeField]
        private bool _prependAsterisk;
        public bool PrependAsterisk {
            get => _prependAsterisk;
            set {
                _prependAsterisk = value;

                UpdateDisplayText();
            }
        }

        private bool _selected;
        public override bool Selected {
            get => _selected;
            set {
                _selected = value;

                UpdateDisplayText();
            }
        }

        private TextMeshProUGUI _tmp;

        protected override void Awake() {
            base.Awake();

            _tmp = GetComponent<TextMeshProUGUI>();
        }

        private void UpdateDisplayText() {
            var prefix = PrependAsterisk
                ? Selected
                    ? GetSpacePrefix()
                    : "* "
                : string.Empty;

            _tmp.text = $"{prefix}{Text}";
        }

        private string GetSpacePrefix() {
            return _font switch {
                Font.DeterminationMono => "  ", // 2
                Font.DeterminationSans => "    ", // 4
                _ => throw new System.NotImplementedException($"Unhandled case: {_font}"),
            };
        }

        private enum Font {
            DeterminationMono,
            DeterminationSans
        }
    }
}
