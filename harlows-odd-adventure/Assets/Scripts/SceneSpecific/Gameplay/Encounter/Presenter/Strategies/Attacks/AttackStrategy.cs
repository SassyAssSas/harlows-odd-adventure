using ModestTree;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Extensions;
using Violoncello.Routines;

namespace Violoncello.Harlow.Gameplay.Encounters {
    public abstract class AttackStrategy : ScriptableObject {
        [field: SerializeField]
        public Vector2 BoxSize { get; protected set; }

        [field: SerializeField]
        public Vector2 BoxPosition { get; protected set; }

        public bool IsInitialized { get; private set; }

        protected AudioPlayer AudioPlayer { get; private set; }
        protected DodgeBox DodgeBox { get; private set; }
        protected Soul Soul { get; private set; }

        protected virtual void Reset() {
            BoxSize = new Vector2(4f, 3.5f);
            BoxPosition = new Vector2(0f, -1.85f);
        }

        protected virtual void OnValidate() {
            if (BoxPosition.y - BoxSize.y / 2 < -3.6f) {
                BoxPosition = BoxPosition.But(y: -3.6f + BoxSize.y / 2);
            }
        }

        public virtual void Initialize(AudioPlayer audioPlayer, DodgeBox dodgeBox, Soul soul) {
            Assert.IsNotNull(audioPlayer, "Audio player was null.");
            Assert.IsNotNull(dodgeBox, "Dodge Box was null.");
            Assert.IsNotNull(soul, "Soul was null.");

            AudioPlayer = audioPlayer;
            DodgeBox = dodgeBox;
            Soul = soul;

            IsInitialized = true;
        }

        public IEnumerator<Routine> PerformAttackRoutine(CancellationToken cancellationToken = default) {
            if (!IsInitialized) {
                throw new System.Exception("Attack Strategy wasn't initialized.");
            }

            yield return Routine.WaitForSubroutine(OnPerformAttack(cancellationToken));
        }

        public virtual void DrawGizmos(DodgeBox dodgeBox, Soul soul) {
            
        }

        protected abstract IEnumerator<Routine> OnPerformAttack(CancellationToken cancellationToken);
    }
}
