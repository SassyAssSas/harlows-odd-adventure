using System.Text;
using UnityEngine;

namespace Violoncello.Harlow {
    [CreateAssetMenu(fileName = "Credits", menuName = "Project/Credits")]
    public class Credits : ScriptableObject {
        [field: SerializeField]
        public string Title { get; private set; }

        [field: SerializeField]
        public string Author { get; private set; }

        [field: SerializeField]
        public MusicCredit[] Music { get; private set; }
        
        public string GetCreditsString() {
            var stringBuilder = new StringBuilder();

            stringBuilder.AppendLine(Title);
            stringBuilder.AppendLine(Author);
            stringBuilder.AppendLine();

            stringBuilder.AppendLine("Music:");

            foreach (var musicCredit in Music) {
                stringBuilder.AppendLine($" {musicCredit.GameUsage}:");
                stringBuilder.AppendLine($" \"{musicCredit.MusicName}\" - ");
                stringBuilder.AppendLine();
            }

            return stringBuilder.ToString();
        }
    }
}
