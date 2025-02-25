using UnityEngine;
using UnityEngine.Assertions;
using Violoncello.Harlow.Encounters;
using Zenject;

namespace Violoncello.Harlow {
    public class EncounterTextboxInstaller : MonoInstaller {
        [SerializeField]
        private EncounterTextbox _textbox;

        public override void InstallBindings() {
            ValidateSerializedFields();

            Container.BindInterfacesAndSelfTo<EncounterTextbox>()
                     .FromInstance(_textbox)
                     .AsSingle();
        }

        private void ValidateSerializedFields() {
            Assert.IsNotNull(_textbox, $"{_textbox.GetType()} was null.");
        }
    }
}
