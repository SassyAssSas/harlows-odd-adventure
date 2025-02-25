using Zenject;

namespace Violoncello.Harlow.Gameplay {
    public class SaveManagerInstaller : MonoInstaller<SaveManagerInstaller> {
        public override void InstallBindings() {
            Container.BindInterfacesAndSelfTo<SaveManager>()
                     .FromNewComponentOnNewGameObject()
                     .AsSingle();
        }
    }
}
