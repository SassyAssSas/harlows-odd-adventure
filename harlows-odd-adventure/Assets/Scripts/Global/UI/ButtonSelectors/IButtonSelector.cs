using System.Collections.Generic;
using System.Threading;
using System;
using Violoncello.Routines;

namespace Violoncello.Harlow.Global.UI {
    public interface IButtonSelector {
        public void Hide();
        public void ShowPreview();
        public void Show();
        public void SetButtonsContent(int sourceLength, Action<int, MenuButton> bindItem, Func<int, CustomSound> customSounds = null);
        public void DeselectAllButtons();

        public IEnumerator<Routine> SelectButtonRoutine(
            HeapContainer<bool> confirmedSelection,
            HeapContainer<int> selectedContentId,
            CancellationToken cancellationToken = default,
            Action<int, int> onButtonSwitch = null,
            Func<int, bool> blockSelectionCondition = null,
            bool canBeCancelled = true,
            bool hideMarkerAfterConfirm = true,
            bool hideSelfAfterSelection = false,
            bool keepButtonSelectedOnConfirm = false,
            bool hideSelftAfterSelection = false,
            bool canConfirm = true
        );
    }
}
