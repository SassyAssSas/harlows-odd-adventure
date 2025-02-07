using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Violoncello.Bluename.Saves;
using Zenject;

namespace Violoncello.Bluename {
    public class SaveSlotButton : MenuButton {
        [Inject]
        private GameData _gameData;

        [SerializeField]
        private GameObject _asterisk;

        [SerializeField]
        private GameObject _emptyMarker;

        [SerializeField]
        private TextMeshProUGUI _fileIdDisplay;
        private int _fileId;
        public int FileId {
            get => _fileId;
            set {
                _fileId = value;

                _fileIdDisplay.text = value.ToString();
            }
        }

        [SerializeField]
        private TextMeshProUGUI _playtimeMinutesDisplay;
        private int _playtimeMinutes;
        public int PlaytimeMinutes {
            get => _playtimeMinutes;
            set {
                _playtimeMinutes = value;
                _playtimeMinutesDisplay.text = $"{value}m";
            }
        }

        [SerializeField]
        private Image[] _iconDisplays = new Image[3];
        public IReadOnlyList<Image> IconDisplays => _iconDisplays;

        private bool _selected;
        public override bool Selected {
            get => _selected;
            set {
                _selected = value;

                _asterisk.SetActive(!value);
            }
        }

        public void Initialize(int fileId, SaveFile data) {
            FileId = fileId;

            if (data != null) {
                _emptyMarker.SetActive(false);
                _playtimeMinutesDisplay.gameObject.SetActive(true);

                PlaytimeMinutes = data.PlaytimeMinutes;

                IconDisplays[0].gameObject.SetActive(true);
                IconDisplays[0].sprite = _gameData.Characters[0].Icon;
                IconDisplays[0].color = _gameData.Characters[0].AssociatedColor;

                var minLength = IconDisplays.Count;

                for (int i = 1; i < minLength; i++) {
                    if (i < data.PartyMembers.Length) {
                        IconDisplays[i].gameObject.SetActive(true);

                        IconDisplays[i].sprite = _gameData.Characters[data.PartyMembers[i].CharacterId].Icon;
                        IconDisplays[i].color = _gameData.Characters[data.PartyMembers[i].CharacterId].AssociatedColor;
                    }
                    else {
                        IconDisplays[i].gameObject.SetActive(false);
                    }
                }
            }
            else {
                _emptyMarker.SetActive(true);
                _playtimeMinutesDisplay.gameObject.SetActive(false);

                foreach (var iconDisplay in _iconDisplays) {
                    iconDisplay.gameObject.SetActive(false);
                }
            }
        }

        private void OnValidate() {
            if (_iconDisplays.Length != 3) {
                Debug.LogWarning("There must be exactly 3 icon displays.");

                Array.Resize(ref _iconDisplays, 3);
            }
        }
    }
}
