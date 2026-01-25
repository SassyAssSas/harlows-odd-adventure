using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Routines;
using Zenject;

namespace Violoncello.Harlow.Gameplay {
    [RequireComponent(typeof(ScriptableObject))]
    public class GasterChaser : PixelPerfectMonobehaviour {
        [SerializeField]
        private SpriteRenderer _spriteRenderer;

        [SerializeField]
        private PixelPerfectMonobehaviour _fallenHarlow;

        [SerializeField]
        private Sprite _normalSprite;

        [SerializeField]
        private Sprite _excitedSprite;

        [SerializeField]
        private SoundConfig _chaseSound;

        [SerializeField]
        private SoundConfig _hitSound;

        [SerializeField]
        private float _chaseTimeSeconds;

        [SerializeField]
        private float _comeBackTimeSeconds;

        [SerializeField]
        private Vector2 _fallenHarlowOffset;

        private Player _player;
        private AudioPlayer _audioPlayer;
        private NavigationMenu _navigationMenu;

        [Inject]
        private void Construct(Player player, AudioPlayer audioPlayer, NavigationMenu navigationMenu) {
            _player = player;
            _audioPlayer = audioPlayer;
            _navigationMenu = navigationMenu;
        }

        public IEnumerator<Routine> CatchPlayerRoutine(CancellationToken cancellationToken) {
            _spriteRenderer.sprite = _excitedSprite;
            _audioPlayer.PlayOneShot(_chaseSound.Name);

            var startPosition = RawPosition;

            var elapsedTime = 0f;

            while (elapsedTime != 1f && !cancellationToken.IsCancellationRequested) {
                elapsedTime = _chaseTimeSeconds > 0f
                    ? Mathf.Clamp01(elapsedTime + Time.deltaTime / _chaseTimeSeconds)
                    : 1f;

                RawPosition = Vector2.Lerp(startPosition, _player.RawPosition, Easing.InSine(elapsedTime));

                yield return Routine.NextFrame();
            }

            _audioPlayer.PlayOneShot(_hitSound.Name);

            _player.CanMove = false;
            _player.gameObject.SetActive(false);

            _navigationMenu.CanBeOpened = false;

            _fallenHarlow.gameObject.SetActive(true);
            _fallenHarlow.RawPosition = _player.RoundPosition + _fallenHarlowOffset;

            elapsedTime = 0f;
            var position = RawPosition;

            while (elapsedTime != 1f && !cancellationToken.IsCancellationRequested) {
                elapsedTime = _chaseTimeSeconds > 0f
                    ? Mathf.Clamp01(elapsedTime + Time.deltaTime / _comeBackTimeSeconds)
                    : 1f;

                RawPosition = Vector2.Lerp(position, startPosition, elapsedTime);

                yield return Routine.NextFrame();
            }
        }
    }
}
