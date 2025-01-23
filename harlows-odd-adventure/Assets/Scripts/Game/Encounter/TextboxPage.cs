using System.Collections;

namespace Violoncello.Bluename {
    public class TextboxPage : IEnumerable {
        public string this[int x, int y] {
            get => buttons[x, y];
            set => buttons[x, y] = value;
        }

        public const int Width = 2;
        public const int Height = 3;

        private readonly string[,] buttons;

        public TextboxPage(string tl = null, string tr = null, string ml = null, string mr = null, string bl = null, string br = null) {
            buttons = new string[Width, Height] {
                { bl, ml, tl },
                { br, mr, tr }
            };
        }

        public IEnumerator GetEnumerator() {
            return buttons.GetEnumerator();
        }
    }
}
