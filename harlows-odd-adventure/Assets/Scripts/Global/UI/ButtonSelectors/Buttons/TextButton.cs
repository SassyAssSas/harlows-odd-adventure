using TMPro;
using UnityEngine;
using Violoncello.Extensions;

namespace Violoncello.Harlow.Global.UI {
    [RequireComponent(typeof(TextMeshProUGUI))]
    public class TextButton : MenuButton {
        [SerializeField]
        private Font _font;

        private TextMeshProUGUI _tmpBuffer;
        private TextMeshProUGUI TextMeshPro => this.GetComponentBuffer(ref _tmpBuffer);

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

        [SerializeField]
        private Color _defaultColor = Color.white;
        public Color DefaultColor {
            get => _defaultColor;
            set {
                _defaultColor = value;

                UpdateColor();
            }
        }

        [SerializeField]
        private Color _selectedColor = new Color32(255, 255, 0, 255);
        public Color SelectedColor {
            get => _selectedColor;
            set {
                _selectedColor = value;

                UpdateColor();
            }
        }

        [SerializeField]
        private Color _fadedColor = new Color32(128, 128, 128, 255);
        public Color FadedColor {
            get => _fadedColor;
            set {
                _fadedColor = value;

                UpdateColor();
            }
        }

        [SerializeField]
        private bool _changeColorOnSelection;
        public bool ChangeColorOnSelection {
            get => _changeColorOnSelection;
            set {
                _changeColorOnSelection = value;

                UpdateColor();
            }
        }

        private bool _selected;
        public override bool Selected {
            get => _selected;
            set {
                _selected = value;

                UpdateDisplayText();
                UpdateColor();
            }
        }

        private bool _faded;
        public bool Faded {
            get => _faded;
            set {
                _faded = value;

                UpdateColor();
            }
        }

        public Vector2 GetTextDisplayPreferredSize(string value) {
            return TextMeshPro.GetPreferredValues(value);
        }

        private void UpdateColor() {
            var color = Selected && ChangeColorOnSelection
                ? SelectedColor
                : Faded 
                    ? FadedColor
                    : DefaultColor;

            TextMeshPro.color = color;
        }
        
        private void UpdateDisplayText() {
            var prefix = PrependAsterisk
                ? Selected
                    ? GetSpacePrefix()
                    : "* "
                : string.Empty;

            TextMeshPro.text = $"{prefix}{Text}";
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
