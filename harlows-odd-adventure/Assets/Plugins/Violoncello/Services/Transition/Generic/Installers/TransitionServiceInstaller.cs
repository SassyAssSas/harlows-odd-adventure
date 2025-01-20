using UnityEngine;
using Violoncello.Services.Generic;
using Zenject;

namespace Violoncello.Services {
   [CreateAssetMenu(fileName = "TransitionServiceInstaller", menuName = "Violoncello/Generic Services/Transition/Installer")]
   public class TransitionServiceInstaller : ScriptableObjectInstaller<TransitionServiceInstaller> {
      [SerializeField] private MonoTransitionService _prefab;

      public override void InstallBindings() {
         Container.BindInterfacesAndSelfTo<MonoTransitionService>()
                  .FromComponentInNewPrefab(_prefab)
                  .AsSingle();
      }
   }
}
