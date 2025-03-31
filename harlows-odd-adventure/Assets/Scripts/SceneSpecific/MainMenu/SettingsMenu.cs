using System;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Harlow.Global.Saves;
using Violoncello.Harlow.Global.UI;
using Violoncello.Routines;
using Zenject;

namespace Violoncello.Harlow {
    public class SettingsMenu : Menu {
        [SerializeField]
        private ListButtonSelector _settingsButtonSelector;

        private SettingsModel _settingsModel;

        [Inject]
        private void Construct(SettingsModel settingsModel) {
            _settingsModel = settingsModel;
        }

        protected override IEnumerator<Routine> OnBrowseRoutine(CancellationToken cancellationToken = default) {
            _settingsButtonSelector.SetButtonsContent(_settingsModel.SettingsCount + 1, (id, button) => {
                var labelValueButton = (LabelValueButton)button;

                if (id == _settingsModel.SettingsCount) {
                    labelValueButton.SetTextAndValue("Back", string.Empty);
                }
                else {
                    labelValueButton.SetTextAndValue(_settingsModel[id].Name, _settingsModel[id].GetValueString());
                }
            });
            
            var settingConfirmedSelection = new HeapContainer<bool>();
            var settingSelectedId = new HeapContainer<int>();

            while (!cancellationToken.IsCancellationRequested) {
                yield return Routine.WaitForSubroutine(_settingsButtonSelector.SelectButtonRoutine(
                    confirmedSelection: settingConfirmedSelection,
                    selectedContentId: settingSelectedId,
                    cancellationToken: cancellationToken
                ));

                if (!settingConfirmedSelection) {
                    break;
                }

                if (settingSelectedId.Value == _settingsModel.SettingsCount) {
                    break;
                }
                else {
                    _settingsModel[settingSelectedId.Value].ToggleValue();
                }
            }

            yield return Routine.WaitForSubroutine(SaveService.SaveSettingsRoutine(new() {
                AutoRun = _settingsModel.AutoRun.Value,
                MusicVolume = _settingsModel.MusicVolume.Value,
                SfxVolume = _settingsModel.SfxVolume.Value,
                VoiceVolume = _settingsModel.VoiceVolume.Value,
                WindowScale = _settingsModel.WindowScale.Value,
                TTSVoiceDubbing = _settingsModel.TTSVoiceDubbing.Value
            }));
        }
    }
}
