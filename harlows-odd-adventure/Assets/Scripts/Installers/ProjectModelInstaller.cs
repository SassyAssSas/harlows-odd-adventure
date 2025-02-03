using UnityEngine;
using UnityEngine.Assertions;
using Zenject;

namespace Violoncello.Bluename {
    public class ProjectModelInstaller : MonoInstaller<ProjectModelInstaller> {
        [SerializeField]
        private ProjectModel _gameManager;

        public override void InstallBindings() {
            ValidateSerializedFields();

            Container.BindInterfacesAndSelfTo<ProjectModel>()
                     .FromComponentInNewPrefab(_gameManager)
                     .AsSingle();
        }

        private void ValidateSerializedFields() {
            Assert.IsNotNull(_gameManager, "GameManager prefab was null.");
        }
    }
}
