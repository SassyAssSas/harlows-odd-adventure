using UnityEngine;
using Zenject;

namespace Violoncello.Harlow.Gameplay.Encounters {
    public class PlayerActionStrategiesInstaller : MonoInstaller {
        public override void InstallBindings() {
            Container.BindInterfacesAndSelfTo<PlayerActionsSelector>()
                     .AsSingle();

            Container.BindInterfacesAndSelfTo<FightPlayerActionStrategy>()
                     .AsSingle();

            Container.BindInterfacesAndSelfTo<SkillPlayerActionStrategy>()
                     .AsSingle();

            Container.BindInterfacesAndSelfTo<ItemPlayerActionStrategy>()
                     .AsSingle();

            Container.BindInterfacesAndSelfTo<DefendPlayerActionStrategy>()
                     .AsSingle();
        }
    }
}
