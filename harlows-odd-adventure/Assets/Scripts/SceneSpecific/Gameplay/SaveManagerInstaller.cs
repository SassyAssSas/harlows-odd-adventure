using Violoncello.Harlow.Saves;
using Zenject;

namespace Violoncello.Harlow {
    public class SaveManagerInstaller : MonoInstaller<SaveManagerInstaller> {
        public override void InstallBindings() {
            Container.BindInterfacesAndSelfTo<SaveManager>()
                     .FromNewComponentOnNewGameObject()
                     .AsSingle();
        }
    }
}
