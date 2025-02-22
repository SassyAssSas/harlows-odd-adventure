using Violoncello.Bluename.Saves;
using Zenject;

namespace Violoncello.Bluename {
    public class SaveManagerInstaller : MonoInstaller<SaveManagerInstaller> {
        public override void InstallBindings() {
            Container.BindInterfacesAndSelfTo<SaveManager>()
                     .FromNewComponentOnNewGameObject()
                     .AsSingle();
        }
    }
}
