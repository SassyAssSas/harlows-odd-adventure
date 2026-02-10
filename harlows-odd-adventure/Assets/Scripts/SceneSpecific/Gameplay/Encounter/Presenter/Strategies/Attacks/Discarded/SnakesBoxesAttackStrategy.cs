using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Routines;

namespace Violoncello.Harlow.Gameplay.Encounters {
    [CreateAssetMenu(fileName = "snakes-boxes-attack-strategy", menuName = "Project/Encounters/Attack/DISCARDED/Snakes Boxes")]
    public class SnakesBoxesAttackStrategy : TimedAttackStrategy {
        [SerializeField]
        private Bullet _bulletPrefab;

        [SerializeField]
        private int _bulletsPerSnake;

        [SerializeField]
        private float _movementSpeed;

        [Header("Delays")]
        [SerializeField]
        private float _boxSpawnDelay;

        private List<Snake> snakes;

        protected override IEnumerator<Routine> OnPerformTimedAttackRoutine(CancellationToken cancellationToken) {
            snakes = new();

            yield return Routine.NextFrame();



            snakes.Clear();
        }

        private IEnumerator<Routine> SpawnSnakesRoutine(CancellationToken cancellationToken) {
            yield break;
        }

        private class Snake {
            public List<Bullet> Bullets { get; set; }
            public Vector2 Position { get; set; }
            public Vector2 Direction { get; set; }
            public float Offset { get; set; }
        }
    }
}
