using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Routines;

namespace Violoncello.Harlow.Gameplay.Encounters {
    public abstract class AttackModule : ScriptableObject {
        public bool IsInitialized { get; private set; }

        protected AudioPlayer AudioPlayer { get; private set; }
        protected DodgeBox DodgeBox { get; private set; }
        protected Soul Soul { get; private set; }

        public void Initialize(AudioPlayer audioPlayer, DodgeBox dodgeBox, Soul soul) {
            AudioPlayer = audioPlayer;
            DodgeBox = dodgeBox;
            Soul = soul;

            IsInitialized = true;
        }

        public IEnumerator<Routine> PerformRoutine(CancellationToken cancellationToken) {
            if (!IsInitialized) {
                Debug.LogError($"{GetType()} wasn't initialized");
                yield break;
            }

            yield return Routine.WaitForSubroutine(OnPerformRoutine(cancellationToken));
        }

        protected abstract IEnumerator<Routine> OnPerformRoutine(CancellationToken cancellationToken);

        public virtual void DrawGizmos(DodgeBox dodgeBox, Soul soul) {
            
        }
    }
}
