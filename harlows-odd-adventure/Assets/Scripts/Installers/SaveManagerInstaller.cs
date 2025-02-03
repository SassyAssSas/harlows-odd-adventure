using UnityEngine;
using UnityEngine.Assertions;
using Violoncello.Bluename.Saves;
using Zenject;

namespace Violoncello.Bluename {
    public class SaveManagerInstaller : MonoInstaller<SaveManagerInstaller> {
        [SerializeField]
        private SaveManager _saveManager;

        public override void InstallBindings() {
            ValidateSerializedFields();

            Container.BindInterfacesAndSelfTo<SaveManager>()
                     .FromComponentInNewPrefab(_saveManager)
                     .AsSingle();
        }

        private void ValidateSerializedFields() {
            Assert.IsNotNull(_saveManager, "SaveManager prefab was null.");
        }
    }
}
