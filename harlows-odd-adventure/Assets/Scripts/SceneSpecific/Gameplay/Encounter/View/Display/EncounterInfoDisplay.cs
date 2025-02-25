using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using UnityEngine.UI;
using Violoncello.Extensions;
using Violoncello.Routines;
using Zenject;
using TMPro;

namespace Violoncello.Harlow.Gameplay.Encounters {
    public class EncounterInfoDisplay : MonoBehaviour {
        [Inject]
        private SessionModel _playerData;

        [SerializeField]
        private TextMeshProUGUI _nameDisplay;
        public string Name {
            get => _nameDisplay.text;
            set {
                _nameDisplay.text = value;
            }
        }

        [SerializeField]
        private RectTransform _levelDisplayContainer;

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
        private EncounterCharacterInfoDisplay[] _characterInfoDisplays;
        public IReadOnlyCollection<EncounterCharacterInfoDisplay> CharacterInfoDisplays => _characterInfoDisplays;

        [SerializeField]
        private Image _selectionMarker;

        [SerializeField]
        private float _markerOffset;

        [SerializeField, Min(0)]
        private float _markerMovementTimeSeconds;

        private CancellationTokenSource selectionAnimationCts;

        private int _members;
        /// <summary>
        /// Clamped between 0 and 3 inclusively
        /// </summary>
        public int Members {
            get => _members;
            set =>_members = Mathf.Clamp(value, 0, 3);
        }

        private int selectedCharacterId;

        public void UpdateContent() {
            Name = _playerData.PartyMembers[selectedCharacterId].Name;
            Level = _playerData.PartyMembers[selectedCharacterId].Level;

            _levelDisplayContainer.anchoredPosition = _playerData.PartyMembers.Count != 3
                ? new Vector2(-132f, 0f)
                : new Vector2(-146f, 0f);

            for (int i = 0; i < _characterInfoDisplays.Length; i++) {
                if (i < _playerData.PartyMembers.Count) {
                    _characterInfoDisplays[i].gameObject.SetActive(true);
                    _characterInfoDisplays[i].Initialize(_playerData.PartyMembers[i], (CharacterInfoDisplaySize)_playerData.PartyMembers.Count);
                }
                else {
                    _characterInfoDisplays[i].gameObject.SetActive(false);
                    break;
                }
            }

            _selectionMarker.rectTransform.sizeDelta = _selectionMarker.rectTransform.sizeDelta.But(x: _characterInfoDisplays[0].RectTransform.sizeDelta.x);
        }

        public void SetSelectedCharacter(int id) {
            selectionAnimationCts?.Cancel();
            selectionAnimationCts?.Dispose();

            selectionAnimationCts = new();

            Routine.Run(MoveSelectionMarkerRoutine(id, selectionAnimationCts.Token));

            Name = _playerData.PartyMembers[id].Name;
            Level = _playerData.PartyMembers[id].Level;
        }
        
        private IEnumerator<Routine> MoveSelectionMarkerRoutine(int id, CancellationToken cancellationToken = default) {
            var startX = _characterInfoDisplays[selectedCharacterId].RectTransform.anchoredPosition.x;
            var targetX = _characterInfoDisplays[id].RectTransform.anchoredPosition.x + _markerOffset;

            var startColor = _playerData.PartyMembers[selectedCharacterId].Config.AssociatedColor;
            var targetColor = _playerData.PartyMembers[id].Config.AssociatedColor;

            var t = Mathf.InverseLerp(startX, targetX, _selectionMarker.rectTransform.anchoredPosition.x);

            selectedCharacterId = id;

            while (!cancellationToken.IsCancellationRequested && t < 1f) {
                t = _markerMovementTimeSeconds != 0
                    ? Mathf.Clamp01(t + Time.deltaTime / _markerMovementTimeSeconds)
                    : 1f;

                var expoT = EaseOutExpo(t);

                _selectionMarker.rectTransform.anchoredPosition = _selectionMarker.rectTransform.anchoredPosition.But(x: Mathf.Lerp(startX, targetX, expoT));
                _selectionMarker.color = Color.Lerp(startColor, targetColor, expoT);

                yield return Routine.NextFrame();
            }
        }

        private float EaseOutExpo(float t) {
            return t == 1 ? 1 : 1 - Mathf.Pow(2, -10 * t);
        }
    }
}
