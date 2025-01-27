using System.Collections.Generic;
using UnityEngine;

namespace Violoncello.Bluename {
    public class PlayerData : MonoBehaviour {
        private List<Character> _party;
        public IReadOnlyList<Character> Party => _party;

        public void Awake() {
            _party = new();
        }

        public void AddPartyMember(Character characterData) {
            if (_party.Count == 3) {
                Debug.LogWarning("Party can't have more than 3 members.");
                return;
            }

            _party.Add(characterData);
        }

        public void Reset() {
            _party.Clear();

            var harlowData = new Character();

            harlowData.Name = "Harlow";
            harlowData.Level = 1;
            harlowData.Mana = 100;

            _party.Add(harlowData);
        }
    }
}
