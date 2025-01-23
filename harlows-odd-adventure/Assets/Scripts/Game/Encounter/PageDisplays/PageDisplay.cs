using UnityEngine;

namespace Violoncello.Bluename {
    public abstract class PageDisplay : MonoBehaviour {
        public abstract void SetDotsAmount(int amount);
        public abstract void SelectDot(int id);
    }
}
