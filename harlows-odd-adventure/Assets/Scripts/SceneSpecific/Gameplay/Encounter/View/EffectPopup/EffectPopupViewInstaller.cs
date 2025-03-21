using UnityEngine;
using UnityEngine.Assertions;
using Zenject;

namespace Violoncello.Harlow.Gameplay.Encounters {
    public class EffectPopupViewInstaller : MonoInstaller {
        [SerializeField]
        private EffectPopupGroupView _prefab;

        [SerializeField]
        private RectTransform _parent;

        [SerializeField, Min(3)]
        private int _initialPoolSize = 6;

        public override void InstallBindings() {
            ValidateSerializedFields();

            Container.BindMemoryPool<EffectPopupGroupView, EffectPopupGroupView.Pool>()
                     .WithInitialSize(_initialPoolSize)
                     .FromComponentInNewPrefab(_prefab)
                     .UnderTransform(_parent.transform);
        }

        private void ValidateSerializedFields() {
            Assert.IsNotNull(_prefab, $"{_prefab.GetType()} prefab was null.");
        }
    }
}
