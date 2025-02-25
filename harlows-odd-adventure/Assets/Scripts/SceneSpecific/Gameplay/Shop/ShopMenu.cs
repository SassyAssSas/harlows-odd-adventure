using System;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Routines;

namespace Violoncello.Harlow.Gameplay {
    public class ShopMenu : Menu {
        [SerializeField]
        private ListButtonSelector _categorySelector;

        public void Start() {
            gameObject.SetActive(false);
        }

        protected override IEnumerator<Routine> OnBrowseRoutine(CancellationToken cancellationToken = default) {
            var onCategoryButtonSwitch = new Action<int, int>((previousId, currentId) => {
                
            });

            var confirmedCategorySelection = new HeapContainer<bool>();
            var selectedCategoryID = new HeapContainer<int>();

            while (!cancellationToken.IsCancellationRequested) {
                yield return Routine.WaitForSubroutine(_categorySelector.SelectButtonRoutine(confirmedCategorySelection, selectedCategoryID, cancellationToken, onCategoryButtonSwitch));
            }
        }
    }
}
