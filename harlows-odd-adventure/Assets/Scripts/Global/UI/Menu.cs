using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Extensions;
using Violoncello.Routines;

namespace Violoncello.Harlow.Global.UI {
    [RequireComponent(typeof(CanvasGroup))]
    public abstract class Menu : MonoBehaviour {
        private CanvasGroup _canvasGroupBuffer;
        protected CanvasGroup CanvasGroup => this.GetComponentBuffer(ref _canvasGroupBuffer);

        public Menu ParentMenu { get; protected set; }

        public IEnumerator<Routine> BrowseRoutine(CancellationToken cancellationToken = default, Menu parentMenu = null) {
            ParentMenu = parentMenu;

            yield return Routine.WaitForSubroutine(OnBrowseRoutine(cancellationToken));
        }

        protected abstract IEnumerator<Routine> OnBrowseRoutine(CancellationToken cancellationToken = default);

        public virtual void UpdateContent() {
            
        }

        public virtual void EnablePreview() {

        }

        public virtual void DisablePreview() {

        }

        public virtual void Show() {
            CanvasGroup.alpha = 1f;
        }

        public virtual void Hide() {
            CanvasGroup.alpha = 0f;
        }
    }
}
