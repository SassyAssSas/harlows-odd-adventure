using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Violoncello.Routines;

namespace Violoncello.Harlow {
    public static class NativeWinAlert {
        [DllImport("user32.dll")]
        private static extern IntPtr GetActiveWindow();

        public static IntPtr GetWindowHandle() {
            return GetActiveWindow();
        }

        [DllImport("user32.dll", SetLastError = true)]
        static extern int MessageBox(IntPtr hwnd, string lpText, string lpCaption, uint uType);

        public static IEnumerator<Routine> ShowErrorModalRoutine(string text, string title) {
            var task = Task.Run(() => ShowErrorModal(text, title));

            yield return Routine.WaitUntil(() => task.IsCompleted);
        }

        private static void ShowErrorModal(string text, string title) {
            try {
                MessageBox(GetWindowHandle(), text, title, (uint)(0x00000000L | 0x00000010L));
            }
            catch { }
        }
    }
}
