using UnityEngine;
using UnityEngine.UI;
using Violoncello.Extensions;
using Zenject;

namespace Violoncello.Bluename {
    [RequireComponent(typeof(RectTransform), typeof(Image))]
    public class EnemyView : MonoBehaviour {
        private RectTransform _rectTransformBuffer;
        public RectTransform RectTransform => this.GetComponentBuffer(ref _rectTransformBuffer);

        private Image _spriteRendererBuffer;
        private Image Image => this.GetComponentBuffer(ref _spriteRendererBuffer);
        public Sprite Sprite {
            get => Image.sprite;
            set => Image.sprite = value;
        }

        public class Pool : MonoMemoryPool<EnemyView> {
            
        }
    }
}
