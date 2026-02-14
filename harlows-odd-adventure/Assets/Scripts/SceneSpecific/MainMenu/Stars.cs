using UnityEngine;

namespace Violoncello.Harlow.MM {
    public class Stars : MonoBehaviour {
        [SerializeField]
        private ImageAnimation[] _stars;

        public int Amount { get; private set; }

        public void SetAmount(int value) {
            if (value < 0 && value >= _stars.Length) {
                Debug.LogError($"Stars Amount value must be in range between 0 and {_stars.Length - 1} inclusively. {value} provided.");
                return;
            }

            Amount = value;

            for (int i = 0; i < Amount; i++) {
                _stars[i].Play();
            }

            for (int i = value; i < _stars.Length; i++) {
                _stars[i].Stop();
            }
        }
    }
}
