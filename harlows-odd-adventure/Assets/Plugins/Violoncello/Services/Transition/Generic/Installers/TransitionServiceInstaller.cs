using UnityEngine;
using Violoncello.Services.Generic;
using Zenject;

namespace Violoncello.Services {
   public class TransitionServiceInstaller : MonoInstaller<TransitionServiceInstaller> {
      [SerializeField]
      private MonoTransitionService _prefab;

      public override void InstallBindings() {
         Container.BindInterfacesAndSelfTo<MonoTransitionService>()
                  .FromComponentInNewPrefab(_prefab)
                  .AsSingle();
      }
   }
}
