using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Routines;
using Violoncello.Harlow.Global.UI;
using Zenject;

namespace Violoncello.Harlow.Gameplay {
    public class OpenShopEncounterInteraction : EncounterInteraction {
        [SerializeField]
        private GameObject _shop;

        [SerializeField]
        private SoundConfig _lightFlickerSfx;

        [SerializeField]
        private Vector2 _playerTargetPosition;

        private SessionModel _sessionModel;
        private AudioPlayer _audioPlayer;
        private Cover _cover;
        private Player _player;
        private PartyManager _partyManager;

        [Inject]
        private void Construct(SessionModel sessionModel, Player player, PartyManager partyManager, AudioPlayer audioPlayer, Cover cover) {
            _sessionModel = sessionModel;
            _audioPlayer = audioPlayer;
            _cover = cover;
            _player = player;
            _partyManager = partyManager;
        }

        protected override IEnumerator<Routine> OnEncounterFinished(bool didWin, CancellationToken cancellationToken) {
            if (!didWin) {
                yield break;
            }

            gameObject.SetActive(false);

            yield return Routine.WaitForSeconds(0.5f);

            _cover.Show(0f);
            _audioPlayer.PlayOneShot(_lightFlickerSfx.Name);

            _shop.SetActive(true);
            gameObject.SetActive(false);

            _player.SetRawPosition3D(_playerTargetPosition);
            _partyManager.WarpToPlayer();

            yield return Routine.WaitForSeconds(0.25f);
            
            _cover.Hide(0f);
            _audioPlayer.PlayOneShot(_lightFlickerSfx.Name);
            
            _sessionModel.KilledDiningRoomTrashcan = true;
        }
    }
}
