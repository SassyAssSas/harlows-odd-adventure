using System;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Routines;

namespace Violoncello.Harlow.Gameplay.Encounters {
    public abstract class SkillViewStrategy : PixelPerfectRectTransform {
        protected AudioPlayer AudioPlayer { get; private set; }

        public void Initialize(AudioPlayer audioPlayer) {
            AudioPlayer = audioPlayer;
        }

        public abstract IEnumerator<Routine> PerformRoutine(CancellationToken cancellationToken);
    }
}
