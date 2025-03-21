using TMPro;
using UnityEngine;

namespace Violoncello.Harlow {
    public class CreditView : MonoBehaviour {
        [SerializeField]
        private TextMeshProUGUI _project;

        [SerializeField]
        private TextMeshProUGUI _author;

        [SerializeField]
        private TextMeshProUGUI _usage;

        public void Initialize(string project, string author, string usage) {
            _project.text = project;
            _author.text = author;
            _usage.text = usage;
        }
    }
}
