using System;
using System.Collections.Generic;
using UnityEngine;

namespace Violoncello.Harlow.Gameplay.Encounters {
    public class KeyframeBullet : Bullet {
        [SerializeField]
        private List<Keyframe> _keyframes;
        public List<Keyframe> Keyframes => _keyframes;

        [Serializable]
        public struct Keyframe {
            [field: SerializeField]
            public Vector3 Position { get; private set; }

            public Keyframe(Vector3 position) {
                Position = position;
            }
        }
    }
}
