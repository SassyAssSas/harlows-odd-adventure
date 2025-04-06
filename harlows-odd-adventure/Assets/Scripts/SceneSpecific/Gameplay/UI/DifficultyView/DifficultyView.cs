using System;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Violoncello.Extensions;

namespace Violoncello.Harlow.Gameplay {
    [RequireComponent(typeof(CanvasGroup), typeof(RectTransform))]
    public class DifficultyView : MonoBehaviour {
        [SerializeField]
        private DifficultyIconPair[] _difficultyIcons;

        private Image _imageBuffer;
        private Image Image => this.GetComponentInChildrenBuffer(ref _imageBuffer);

        private CanvasGroup _canvasGroupBuffer;
        private CanvasGroup CanvasGroup => this.GetComponentBuffer(ref _canvasGroupBuffer);

        private RectTransform _rectTransformBuffer;
        private RectTransform RectTransform => this.GetComponentBuffer(ref _rectTransformBuffer);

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
                CanvasGroup.alpha = 0f;
                return;
            }

            CanvasGroup.alpha = 1f;

            var pair = _difficultyIcons?.FirstOrDefault(p => p.Difficulty == difficulty);

            if (pair != null) {
                Image.sprite = pair.Icon;
                Image.SetNativeSize();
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
