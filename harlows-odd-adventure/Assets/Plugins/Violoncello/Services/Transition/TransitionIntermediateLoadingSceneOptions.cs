using System;

namespace Violoncello.Services {
    internal class TransitionIntermediateLoadingSceneOptions {
        public string LoadingSceneName { get; }

        public string EntranceAnimationName { get; set; }
        public string ExitAnimationName { get; set; }

        public TransitionIntermediateLoadingSceneOptions(string loadingSceneName) {
            if (string.IsNullOrEmpty(loadingSceneName)) {
                throw new Exception("Loading scene name was null or empty.");
            }

            LoadingSceneName = loadingSceneName;
        }
    }
}
