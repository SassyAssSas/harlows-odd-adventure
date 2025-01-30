using UnityEngine;
using UnityEngine.Assertions;
using Zenject;

namespace Violoncello.Bluename {
    public class AudioPlayerInstaller : MonoInstaller<AudioPlayerInstaller> {
        [SerializeField]
        private AudioPlayer _audioPlayerPrefab;

        public override void InstallBindings() {
            ValidateSerializedFields();

            Container.BindInterfacesAndSelfTo<AudioPlayer>()
                     .FromComponentInNewPrefab(_audioPlayerPrefab)
                     .AsSingle();
        }

        private void ValidateSerializedFields() {
            Assert.IsNotNull(_audioPlayerPrefab, "AudioPlayer prefab was null.");
        }
    }
}
