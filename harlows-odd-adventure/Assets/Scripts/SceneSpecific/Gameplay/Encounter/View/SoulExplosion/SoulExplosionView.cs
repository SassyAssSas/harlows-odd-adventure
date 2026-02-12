using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Violoncello.Routines;
using Zenject;

namespace Violoncello.Harlow.Gameplay {
    [RequireComponent(typeof(RectTransform), typeof(ParticleSystem), typeof(Image))]
    public class SoulExplosionView : MonoBehaviour {
        [SerializeField, GetComponent]
        private RectTransform _rectTransform;

        [SerializeField, GetComponent]
        private Image _image;

        [SerializeField, GetComponent]
        private ParticleSystem _particleSystem;

        [SerializeField]
        private SoundConfig _soulBreakSfx;

        [SerializeField]
        private SoundConfig _soulShatterSfx;
        
        private AudioPlayer _audioPlayer;

        [Inject]
        private void Construct(AudioPlayer audioPlayer) {
            _audioPlayer = audioPlayer;
        }

        public IEnumerator<Routine> ShowRoutine(Vector2 soulPosition, bool useWorldPosition) {
            if (useWorldPosition) {
                _rectTransform.position = soulPosition;
            }
            else {
                _rectTransform.anchoredPosition = soulPosition;
            }


            _image.enabled = true;

            _audioPlayer.PlayOneShot(_soulBreakSfx.Name);

            yield return Routine.WaitForSeconds(1f);

            _image.enabled = false;

            _audioPlayer.PlayOneShot(_soulShatterSfx.Name);

            _particleSystem.Play();

            yield return Routine.WaitForSeconds(_particleSystem.main.startLifetime.constant);
        }
    }
}
