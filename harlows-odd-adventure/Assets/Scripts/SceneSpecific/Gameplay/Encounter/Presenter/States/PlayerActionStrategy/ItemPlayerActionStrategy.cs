using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Routines;
using Zenject;

namespace Violoncello.Harlow.Gameplay.Encounters {
    public class ItemPlayerActionStrategy : PlayerActionStrategy<ItemPlayerAction> {
        private SessionModel _sessionModel;
        private AudioPlayer _audioPlayer;
        private EncounterAudioConfig _audioConfig;

        public ItemPlayerActionStrategy(
            EncounterView view,
            EncounterModel model,
            SessionModel sessionModel,
            AudioPlayer audioPlayer,
            EncounterAudioConfig audioConfig
        ) : base(view, model) {
            _sessionModel = sessionModel;
            _audioPlayer = audioPlayer;
            _audioConfig = audioConfig;
        }

        public override IEnumerator<Routine> PerformRoutine(CancellationToken cancellationToken, ItemPlayerAction[] actions) {
            if (actions.Length == 0) {
                yield break;
            }

            foreach (var action in actions) {
                var character = _sessionModel.PartyMembers[action.CharacterOrderId];
                var targetCharacter = _sessionModel.PartyMembers[action.TargetPartyMemberId];
                var item = _sessionModel.FoodItems[action.ItemId].Item;

                var isFallen = targetCharacter.Health == 0;
                var restoreHealth = isFallen
                    ? item.RestoreHealthForFallenInPercents
                        ? Mathf.RoundToInt(item.RestoreHealthForFallen / 100f * targetCharacter.MaxHealth)
                        : item.RestoreHealthForFallen
                    : item.RestoreHealthInPercents
                        ? Mathf.RoundToInt(item.RestoreHealth / 100f * targetCharacter.MaxHealth)
                        : item.RestoreHealth;

                targetCharacter.Health = Mathf.Clamp(targetCharacter.Health + restoreHealth, 0, targetCharacter.MaxHealth);
                targetCharacter.Mana = Mathf.Clamp(targetCharacter.Mana + item.RestoreMana, 0, 100);

                _sessionModel.FoodItems.RemoveAt(action.ItemId, 1);

                _audioPlayer.PlayOneShot(_audioConfig.HealSfx.Name);

                var text = character.Config.Id == targetCharacter.Config.Id
                    ? View.Textbox.Text.FormatNarrationText($"* {character.Name} uses the {item.Name}!")
                    : View.Textbox.Text.FormatNarrationText($"* {character.Name} gives {targetCharacter.Name} the {item.Name}!");;

                View.Textbox.Text.SetNarrationText(text);

                View.Stats.UpdateContent();

                yield return Routine.WaitForSeconds(1f);

                View.Textbox.Text.Clear();

                yield return Routine.WaitForSeconds(0.25f);
            }
        }
    }
}
