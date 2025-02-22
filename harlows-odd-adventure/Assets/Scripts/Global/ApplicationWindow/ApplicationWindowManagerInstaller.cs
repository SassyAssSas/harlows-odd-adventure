using Zenject;

namespace Violoncello.Bluename {
    public class ApplicationWindowManagerInstaller : MonoInstaller {
        public override void InstallBindings() {
            Container.BindInterfacesAndSelfTo<ApplicationWindowManager>()
                     .AsSingle();
        }
    }
}
