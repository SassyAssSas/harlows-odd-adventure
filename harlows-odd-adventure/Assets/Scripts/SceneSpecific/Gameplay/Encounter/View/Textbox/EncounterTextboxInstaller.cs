using UnityEngine;
using UnityEngine.Assertions;
using Violoncello.Harlow.Gameplay.Encounters;
using Zenject;

namespace Violoncello.Harlow.Gameplay {
    public class EncounterTextboxInstaller : MonoInstaller {
        [SerializeField]
        private EncounterTextboxOld _textbox;

        public override void InstallBindings() {
            ValidateSerializedFields();

            Container.BindInterfacesAndSelfTo<EncounterTextboxOld>()
                     .FromInstance(_textbox)
                     .AsSingle();
        }

        private void ValidateSerializedFields() {
            Assert.IsNotNull(_textbox, $"{_textbox.GetType()} was null.");
        }
    }
}
