using UnityEngine;
using UnityEngine.UI;
using Violoncello.Extensions;
using Violoncello.Harlow.Global.UI;

namespace Violoncello.Harlow.Gameplay.Encounters {
    [RequireComponent(typeof(RectTransform))]
    public class EncounterPartyMemberInfoDisplay : MonoBehaviour {
        [Header("Positions")]
        [SerializeField]
        private Vector2 _positionForFullSize;

        [SerializeField]
        private Vector2 _positionForHalfSize;

        [SerializeField]
        private Vector2 _positionForThirdSize;

        [Header("Sizes")]
        [SerializeField]
        private Vector2 _fullSize = new Vector2(180f, 31f);

        [SerializeField]
        private Vector2 _halfSize = new Vector2(180f, 31f);

        [SerializeField]
        private Vector2 _thirdSize = new Vector2(138f, 31f);

        [Header("Other")]
        [SerializeField]
        private PartyMemberTargetView _targetMarker;
        private bool _isTarget;
        public bool IsTarget {
            get => _isTarget;
            set {
                _isTarget = value;

                if (value) {
                    _targetMarker.Show();
                }
                else {
                    _targetMarker.Hide();
                }
            }
        }

        [SerializeField]
        private Image _icon;
        public Sprite Icon {
            get => _icon.sprite;
            set => _icon.sprite = value;
        }

        public Color Color {
            get => _icon.color;
            set => _icon.color = value;
        }

        [SerializeField]
        private SlashValueDisplay _healthValueDisplay;

        [SerializeField]
        private BarDisplay _healthBar;

        public int Health {
            get => _healthValueDisplay.Value;
            set {
                _healthValueDisplay.Value = value;
                _healthBar.FillingPercentage = (float)_healthValueDisplay.Value / _healthValueDisplay.MaxValue;
            }
        }

        public int MaxHealth {
            get => _healthValueDisplay.MaxValue;
            set {
                _healthValueDisplay.MaxValue = value;
                _healthBar.FillingPercentage = (float)_healthValueDisplay.Value / _healthValueDisplay.MaxValue;
            }
        }

        [SerializeField]
        private PercentageValueDisplay _manaValueDisplay;

        [SerializeField]
        private BarDisplay _manaBar;

        public int Mana {
            get => _healthValueDisplay.Value;
            set {
                _manaValueDisplay.Value = value;
                _manaBar.FillingPercentage = (float)value / 100;
            }
        }

        [field: SerializeField]
        public PartyMemberStatusEffectsView StatusEffectsView { get; private set; }

        private CharacterInfoDisplaySize _size;
        public CharacterInfoDisplaySize Size {
            get => _size;
            set {
                _size = value;

                RectTransform.sizeDelta = CharacterInfoDisplaySizeToVector2(value);
                RectTransform.anchoredPosition = GetPositionForSize(value);

                _healthBar.UpdateFilling();
                _manaBar.UpdateFilling();
            }
        }

        private RectTransform _rectTransormBuffer;
        public RectTransform RectTransform => this.GetComponentBuffer(ref _rectTransormBuffer);

        public void Initialize(CharacterModel data, CharacterInfoDisplaySize size) {
            Icon = data.Icon;
            Color = data.AssociatedColor;
            MaxHealth = data.MaxHealth;
            Health = data.Health;
            Mana = data.Mana;

            Size = size;
        }

        private Vector2 CharacterInfoDisplaySizeToVector2(CharacterInfoDisplaySize size) {
            return size switch {
                CharacterInfoDisplaySize.Full => _fullSize,
                CharacterInfoDisplaySize.Half => _halfSize,
                CharacterInfoDisplaySize.Third => _thirdSize,
                _ => throw new System.NotImplementedException($"Unhandled size: {size}"),
            };
        }

        private Vector2 GetPositionForSize(CharacterInfoDisplaySize size) {
            return size switch {
                CharacterInfoDisplaySize.Full => _positionForFullSize,
                CharacterInfoDisplaySize.Half => _positionForHalfSize,
                CharacterInfoDisplaySize.Third => _positionForThirdSize,
                _ => throw new System.NotImplementedException($"Unhandled size: {size}"),
            };
        }
    }
}
