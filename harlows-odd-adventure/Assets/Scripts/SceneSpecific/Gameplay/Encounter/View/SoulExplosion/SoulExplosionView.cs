using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Violoncello.Extensions;
using Violoncello.Routines;
using Zenject;

namespace Violoncello.Harlow.Gameplay {
    [RequireComponent(typeof(RectTransform), typeof(ParticleSystem), typeof(Image))]
    public class SoulExplosionView : MonoBehaviour {
        [SerializeField]
        private SoundConfig _soulBreakSfx;

        [SerializeField]
        private SoundConfig _soulShatterSfx;

        private RectTransform _rectTransformBuffer;
        private RectTransform RectTransform => this.GetComponentBuffer(ref _rectTransformBuffer);

        private Image _imageBuffer;
        private Image Image => this.GetComponentBuffer(ref _imageBuffer);

        private ParticleSystem _particleSystemBuffer;
        private ParticleSystem ParticleSystem => this.GetComponentBuffer(ref _particleSystemBuffer);

        private AudioPlayer _audioPlayer;

        [Inject]
        private void Construct(AudioPlayer audioPlayer) {
            _audioPlayer = audioPlayer;
        }

        public IEnumerator<Routine> ShowRoutine(Vector2 soulPosition, bool useWorldPosition) {
            if (useWorldPosition) {
                RectTransform.position = soulPosition;
            }
            else {
                RectTransform.anchoredPosition = soulPosition;
            }

          
            Image.enabled = true;

            _audioPlayer.PlayOneShot(_soulBreakSfx.Name);

            yield return Routine.WaitForSeconds(1f);

            Image.enabled = false;

            _audioPlayer.PlayOneShot(_soulShatterSfx.Name);

            ParticleSystem.Play();

            yield return Routine.WaitForSeconds(ParticleSystem.main.startLifetime.constant);
        }
    }
}
