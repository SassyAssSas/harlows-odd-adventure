using System.Collections.Generic;
using UnityEngine;

namespace Violoncello.Bluename {
    public class PlayerData : MonoBehaviour {
        private List<CharacterData> _party;
        public IReadOnlyList<CharacterData> Party => _party;

        public void Awake() {
            _party = new();
        }

        public void AddPartyMember(CharacterData characterData) {
            if (_party.Count == 3) {
                Debug.LogWarning("Party can't have more than 3 members.");
                return;
            }

            _party.Add(characterData);
        }

        public void Reset() {
            _party.Clear();

            var harlowData = new CharacterData();

            harlowData.SetName("Harlow");
            harlowData.SetLevel(1);
            harlowData.SetMana(100);

            _party.Add(harlowData);
        }
    }
}
