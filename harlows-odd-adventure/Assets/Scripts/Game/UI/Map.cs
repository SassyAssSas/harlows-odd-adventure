using System;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace Violoncello.Bluename {
    public class Map : MonoBehaviour {
        [SerializeField]
        private Image _outlineDisplay;

        [SerializeField]
        private Image _fillingDisplay;

        [SerializeField]
        private NameSpritePair[] _fillings;

        public void SetActiveRoom(string name) {
            var pair = _fillings.FirstOrDefault(p => p.Name == name);

            if (pair == null) {
                Debug.LogWarning($"Couldn't find filling named: {name}");
                return;
            }

            _fillingDisplay.sprite = pair.Sprite;
        }

        [Serializable]
        private class NameSpritePair {
            [field: SerializeField]
            public string Name { get; set; }

            [field: SerializeField]
            public Sprite Sprite { get; set; }
        }
    }
}
