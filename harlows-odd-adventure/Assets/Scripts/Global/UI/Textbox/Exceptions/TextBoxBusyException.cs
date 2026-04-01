using System;

namespace Violoncello.Harlow.Global.UI {
    public class TextBoxBusyException : Exception {
        public TextBoxBusyException() {
            
        }

        public TextBoxBusyException(string message) : base(message) {
            
        }

        public TextBoxBusyException(string message, Exception inner) : base(message, inner) {

        }
    }
}
