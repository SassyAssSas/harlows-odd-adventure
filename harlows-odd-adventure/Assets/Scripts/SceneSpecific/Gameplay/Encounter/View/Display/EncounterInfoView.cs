using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using UnityEngine.UI;
using Violoncello.Extensions;
using Violoncello.Routines;
using Zenject;
using TMPro;

namespace Violoncello.Harlow.Gameplay.Encounters {
    public class EncounterInfoView : MonoBehaviour {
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
        private EncounterPartyMemberInfoDisplay[] _characterInfoDisplays;
        public IReadOnlyList<EncounterPartyMemberInfoDisplay> CharacterInfoDisplays => _characterInfoDisplays;

        [SerializeField]
        private EncounterInfoBarsView _bars;

        [SerializeField]
        private Image _selectionMarker;

        [SerializeField]
        private float _markerOffset;

        [SerializeField]
        private float _markerPadding;

        [SerializeField, Min(0)]
        private float _markerMovementTimeSeconds;

        [SerializeField]
        private Color _deadColor;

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

        private SessionModel _sessionModel;
        private EncounterModel _encounterModel;

        [Inject]
        private void Construct(SessionModel sessionModel, EncounterModel encounterModel) {
            _sessionModel = sessionModel;
            _encounterModel = encounterModel;
        }

        public void UpdateNameAndLevel() {
            var characterModel = _encounterModel.PartyMembers[selectedCharacterId].CharacterModel;

            Name = characterModel.Name;
            Level = characterModel.Level;
        }

        public void UpdateLevelPosition() {
            _levelDisplayContainer.anchoredPosition = _sessionModel.PartyMembers.Count != 3
                ? new Vector2(-132f, 0f)
                : new Vector2(-146f, 0f);
        }

        public void UpdateTargets() {
            for (int i = 0; i < _characterInfoDisplays.Length; i++) {
                var characterInfoView = _characterInfoDisplays[i];

                if (characterInfoView.isActiveAndEnabled) {
                    characterInfoView.IsTargeted = _encounterModel.PartyMembers[i].IsTargeted;
                }
            }
        }

        public void DisableTargets() {
            for (int i = 0; i < _characterInfoDisplays.Length; i++) {
                var characterInfoView = _characterInfoDisplays[i];

                if (characterInfoView.isActiveAndEnabled) {
                    characterInfoView.IsTargeted = false;
                }
            }
        }

        public void ClearEffects() {
            for (int i = 0; i < _characterInfoDisplays.Length; i++) {
                var characterInfoView = _characterInfoDisplays[i];

                if (characterInfoView.isActiveAndEnabled) {
                    characterInfoView.StatusEffectsView.Clear();
                }
            }
        }

        public void UpdatePartyMembersInformation(bool updateTargets = true) {
            for (int i = 0; i < _characterInfoDisplays.Length; i++) {
                var characterInfoView = _characterInfoDisplays[i];

                if (i < _encounterModel.PartyMembers.Count) {
                    var characterModelWrapper = _encounterModel.PartyMembers[i];

                    characterInfoView.gameObject.SetActive(true);
                    characterInfoView.Initialize(characterModelWrapper.CharacterModel, (CharacterInfoDisplaySize)_sessionModel.PartyMembers.Count);

                    if (updateTargets) {
                        characterInfoView.IsTargeted = characterModelWrapper.IsTargeted;
                    }
                   
                    characterInfoView.Color = characterModelWrapper.CharacterModel.Health == 0 || characterModelWrapper.StatusEffects.HasEffect(Effect.SkipTurn)
                        ? _deadColor
                        : characterModelWrapper.CharacterModel.AssociatedColor;
                    characterInfoView.StatusEffectsView.SetEffects(characterModelWrapper.StatusEffects);
                }
                else {
                    characterInfoView.IsTargeted = false;
                    characterInfoView.gameObject.SetActive(false);
                }
            }

            _bars.Initialize(_sessionModel.PartyMembers.Count);
            _selectionMarker.rectTransform.sizeDelta = _selectionMarker.rectTransform.sizeDelta.But(x: _characterInfoDisplays[0].RectTransform.sizeDelta.x + _markerPadding * 2);
        }

        public void UpdateContent() {
            UpdateNameAndLevel();
            UpdateLevelPosition();
            UpdatePartyMembersInformation();
            UpdateTargets();
        }

        public void SetSelectedCharacter(int id, bool animate = true) {
            selectionAnimationCts?.Cancel();
            selectionAnimationCts?.Dispose();

            selectionAnimationCts = new();

            if (animate) {
                Routine.Run(MoveSelectionMarkerRoutine(id, selectionAnimationCts.Token));
            }
            else {
                var character = _sessionModel.PartyMembers[id];

                var selectionMarkerX = _characterInfoDisplays[id].RectTransform.anchoredPosition.x + _markerOffset - _markerPadding;

                _selectionMarker.rectTransform.anchoredPosition = _selectionMarker.rectTransform.anchoredPosition.But(x: selectionMarkerX);
                _selectionMarker.color = character.AssociatedColor;
            }

            _selectionMarker.gameObject.SetActive(true);

            Name = _sessionModel.PartyMembers[id].Name;
            Level = _sessionModel.PartyMembers[id].Level;

            selectedCharacterId = id;
        }

        public void HideSelection() {
            selectionAnimationCts?.Cancel();
            selectionAnimationCts?.Dispose();
            selectionAnimationCts = null;

            _selectionMarker.gameObject.SetActive(false);

            Name = _sessionModel.PartyMembers[0].Name;
            Level = _sessionModel.PartyMembers[0].Level;

            selectedCharacterId = 0;
        }

        private IEnumerator<Routine> MoveSelectionMarkerRoutine(int id, CancellationToken cancellationToken = default) {
            var startX = _characterInfoDisplays[selectedCharacterId].RectTransform.anchoredPosition.x;
            var targetX = _characterInfoDisplays[id].RectTransform.anchoredPosition.x + _markerOffset - _markerPadding;

            var startColor = _sessionModel.PartyMembers[selectedCharacterId].Config.AssociatedColor;
            var targetColor = _sessionModel.PartyMembers[id].Config.AssociatedColor;

            var elapsedTime = Mathf.InverseLerp(startX, targetX, _selectionMarker.rectTransform.anchoredPosition.x);

            while (elapsedTime != 1f &&!cancellationToken.IsCancellationRequested) {
                elapsedTime = _markerMovementTimeSeconds != 0
                    ? Mathf.Clamp01(elapsedTime + Time.deltaTime / _markerMovementTimeSeconds)
                    : 1f;

                var t = Easing.OutExpo(elapsedTime);

                _selectionMarker.rectTransform.anchoredPosition = _selectionMarker.rectTransform.anchoredPosition.But(x: Mathf.Lerp(startX, targetX, t));
                _selectionMarker.color = Color.Lerp(startColor, targetColor, t);

                yield return Routine.NextFrame();
            }
        }
    }
}
