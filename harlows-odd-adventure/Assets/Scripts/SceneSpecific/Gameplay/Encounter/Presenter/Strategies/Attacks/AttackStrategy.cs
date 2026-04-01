using System;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using UnityEngine.Assertions;
using Violoncello.Extensions;
using Violoncello.Routines;

namespace Violoncello.Harlow.Gameplay.Encounters {
    public abstract class AttackStrategy : ScriptableObject {
        [field: SerializeField, Min(0f)]
        protected float AttackTimeSeconds { get; private set; } = 8f;

        [field: SerializeField, Min(0f)]
        public float SecondaryTensionPoints { get; protected set; }

        [field: SerializeField]
        private AttackModule[] _modules = Array.Empty<AttackModule>();
        public IReadOnlyCollection<AttackModule> Modules => _modules;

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

            foreach (var module in _modules) {
                module.Initialize(audioPlayer, dodgeBox, soul);
            }
        }

        public IEnumerator<Routine> PerformAttackRoutine(CancellationToken cancellationToken = default) {
            if (!IsInitialized) {
                throw new Exception("Attack Strategy wasn't initialized.");
            }

            var cts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);

            Routine.Run(OnPerformAttackRoutine(cts.Token));

            foreach (var module in Modules) {
                Routine.Run(module.PerformRoutine(cts.Token));
            }

            yield return Routine.WaitForSeconds(AttackTimeSeconds, cancellationToken);

            cts.Cancel();
            cts.Dispose();
        }

        public virtual void DrawGizmos(DodgeBox dodgeBox, Soul soul) {
            
        }

        protected abstract IEnumerator<Routine> OnPerformAttackRoutine(CancellationToken cancellationToken);
    }
}
