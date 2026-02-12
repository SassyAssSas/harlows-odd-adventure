using System;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace Violoncello.Harlow.Gameplay {
    [RequireComponent(typeof(CanvasGroup), typeof(RectTransform))]
    public class DifficultyView : MonoBehaviour {
        [SerializeField, GetComponent]
        private CanvasGroup _canvasGroup;

        [SerializeField]
        private Image _image;

        [SerializeField]
        private DifficultyIconPair[] _difficultyIcons;
        
        private Difficulty _difficulty;
        public Difficulty Difficulty {
            get => _difficulty;
            set {
                _difficulty = value;

                UpdateView(value);
            }
        }

        private void UpdateView(Difficulty difficulty) {
            if (difficulty == Difficulty.Safe) {
                _canvasGroup.alpha = 0f;
                return;
            }

            _canvasGroup.alpha = 1f;

            var pair = _difficultyIcons?.FirstOrDefault(p => p.Difficulty == difficulty);

            if (pair != null) {
                _image.sprite = pair.Icon;
                _image.SetNativeSize();
            }
            else {
                Debug.LogWarning($"Icon for \"{difficulty}\" not found.");
            }
        }

        [Serializable]
        private class DifficultyIconPair {
            [field: SerializeField]
            public Difficulty Difficulty { get; private set; }

            [field: SerializeField]
            public Sprite Icon { get; private set; }

            public DifficultyIconPair(Difficulty difficulty, Sprite icon) {
                Difficulty = difficulty;
                Icon = icon;
            }
        }
    }
}
