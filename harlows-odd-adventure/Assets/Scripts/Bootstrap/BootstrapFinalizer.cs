using UnityEngine;
using Violoncello.Services;
using Zenject;

namespace Violoncello.Bluename {
    public class BootstrapFinalizer : MonoBehaviour {
        private ITransitionService _transitionService;

        [Inject]
        public void Construct(ITransitionService transitionService) {
            _transitionService = transitionService;
        }

        public void Start() {
            var options = new TransitionOptionsBuilder()
                             .WithEntranceAnimation(TransitionAnimations.Fade)
                             .Build();

            _transitionService.Transition("Game", options);
        }
    }
}
