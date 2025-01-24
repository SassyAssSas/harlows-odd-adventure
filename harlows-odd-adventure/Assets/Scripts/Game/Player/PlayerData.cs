using System.Collections.Generic;
using UnityEngine;

namespace Violoncello.Bluename {
    public class PlayerData : MonoBehaviour {
        private List<Character> _party;
        public IReadOnlyList<Character> Party => _party;

        public PlayerData() {
            _party = new();

        }


    }
}
