using Zenject;

namespace Violoncello.Harlow {
    public class ApplicationWindowManagerInstaller : MonoInstaller {
        public override void InstallBindings() {
            Container.BindInterfacesAndSelfTo<ApplicationWindowManager>()
                     .AsSingle();
        }
    }
}
