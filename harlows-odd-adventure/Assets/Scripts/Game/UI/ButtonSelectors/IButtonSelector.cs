using System.Collections.Generic;
using System.Threading;
using System;
using Violoncello.Routines;

namespace Violoncello.Bluename {
    public interface IButtonSelector {
        public void EnablePreview();

        public void DisablePreview();

        public void SetButtonsContent(int sourceLength, Action<int, MenuButton> bindItem);

        public IEnumerator<Routine> SelectButtonRoutine(
            HeapContainer<bool> confirmedSelection,
            HeapContainer<int> selectedContentId,
            CancellationToken cancellationToken = default,
            Action<int, int> onButtonSwitch = null,
            Func<int, bool> blockSelectionCondition = null,
            bool canBeCancelled = true,
            bool hideMarkerAfterSelection = true
        );
    }
}
