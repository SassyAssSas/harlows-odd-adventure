using System;
using System.Collections.Generic;
using System.Threading;
using TMPro;
using UnityEngine;
using Violoncello.Harlow.Global.UI;
using Violoncello.Routines;

namespace Violoncello.Harlow.Gameplay {
    public class StatSkillsMenu : MonoBehaviour {
        [SerializeField]
        private ListButtonSelector _listButtonSelector;

        [SerializeField]
        private TextMeshProUGUI _description;

        public IEnumerator<Routine> BrowseRoutine(CharacterModel characterModel, CancellationToken cancellationToken = default) {
            gameObject.SetActive(true);

            _listButtonSelector.SetButtonsContent(characterModel.Skills.Length, (id, button) => {
                ((StatSkillButton)button).Initialize(characterModel.Skills[id]);
            });

            var onButtonSwitch = new Action<int, int>((previousId, currentId) => {
                _description.text = characterModel.Skills[currentId].StatMenuDescription;
            });

            onButtonSwitch.Invoke(0, 0);

            var confirmedSelection = new HeapContainer<bool>();
            var selectedContentId = new HeapContainer<int>();

            yield return Routine.WaitForSubroutine(_listButtonSelector.SelectButtonRoutine(
                confirmedSelection: confirmedSelection,
                selectedContentId: selectedContentId,
                cancellationToken: cancellationToken,
                onButtonSwitch: onButtonSwitch,
                canConfirm: false
            ));

            gameObject.SetActive(false);
        }
    }
}
