using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using UnityEngine;
using Violoncello.Routines;

namespace Violoncello.Harlow.Gameplay.Encounters {
    [CreateAssetMenu(fileName = "camera-shooting-worms", menuName = "Project/Encounters/Attack/Cameras/Shooting Worms")]
    public class CameraShootingWormsAttackStrategy : RewindableAttackStrategy {
        [Header("Bullets")]
        [SerializeField]
        private Bullet _boxPrefab;

        [SerializeField]
        private Bullet _lightningPrefab;

        [Header("Spawn Delays")]
        [SerializeField, Min(0f)]
        private float _firstBoxSpawnDelaySeconds;

        [SerializeField, Min(0f)]
        private float _boxesSpawnDelaySeconds;

        private List<Bullet> lightnings;
        private List<Box> boxes;
        private Stack<State> states;

        protected override IEnumerator<Routine> OnPerformRewindableAttackRoutine(CancellationToken cancellationToken) {
            lightnings = new();
            boxes = new();
            states = new();

            yield return Routine.WaitForSubroutine(SpawnBulletsRoutine(cancellationToken));
        }

        protected override void OnAttackFinished() {
            lightnings.ClearAndDestroy();
            boxes.ClearAndDispose();
        }
        
        private IEnumerator<Routine> SpawnBulletsRoutine(CancellationToken cancellationToken) {
            yield return Routine.WaitForSeconds(_firstBoxSpawnDelaySeconds, cancellationToken);

            while (!cancellationToken.IsCancellationRequested) {
                var position = DodgeBox.RoundPosition + new Vector2(0f, 4f);
                var rotation = Quaternion.Euler(0f, 0f, 0f);

                var bullet = Instantiate(_boxPrefab, position, rotation);

                var box = new Box(bullet, new(), new());

                boxes.Add(box);

                Routine.Run(HandleBoxRoutine(box, cancellationToken));

                yield return Routine.WaitForSeconds(_boxesSpawnDelaySeconds, cancellationToken);
            }
        }

        private IEnumerator<Routine> HandleBoxRoutine(Box box, CancellationToken cancellationToken) {
            Routine.Run(box.Bullet.FadeInRoutine(0.5f, cancellationToken));

            var angle = 0f;

            while (!cancellationToken.IsCancellationRequested) {
                angle += Time.deltaTime * (360f + 90f);

                box.Bullet.RawPosition = DodgeBox.RoundPosition3D + new Vector3(0f, 3f) + Quaternion.Euler(0f, 0f, angle) * Vector3.up;

                yield return Routine.NextFrame();
            }
        }

        protected override void SaveState() {
            var boxesStates = boxes.Select(box => new BoxState(box)).ToArray();
            var lightningsStates = lightnings.Select(lightning => new LightningState(lightning)).ToArray();

            states.Push(new State(Time.timeAsDouble, boxesStates, lightningsStates));
        }

        protected override IEnumerator<Routine> RewindRoutine(CancellationToken cancellationToken) {
            var elapsedTime = 0f;

            State state = null;

            while (states.Count != 0 && !cancellationToken.IsCancellationRequested) {
                elapsedTime += Time.deltaTime;

                var ratio = elapsedTime / Time.fixedDeltaTime;
                var calls = Mathf.FloorToInt(ratio);
                var rest = ratio - calls;

                elapsedTime -= Time.fixedDeltaTime * calls;

                for (int i = 0; i < calls; i++) {
                    states.TryPop(out state);
                }
                
                if (state != null) {
                    if (states.TryPeek(out State nextState)) {
                        var interpolatedBoxStates = new BoxState[nextState.BoxesStates.Length];

                        for (int i = 0; i < interpolatedBoxStates.Length; i++) {
                            interpolatedBoxStates[i] = BoxState.Lerp(state.BoxesStates[i], nextState.BoxesStates[i], rest);
                        }

                        ApplyStatesAndDisposeExcess(boxes, interpolatedBoxStates);
                        ApplyStatesAndDestroyExcess(lightnings, state.LightningsStates);
                    }
                    else {
                        ApplyStatesAndDisposeExcess(boxes, state.BoxesStates);
                        ApplyStatesAndDestroyExcess(lightnings, state.LightningsStates);
                    }
                }
                
                yield return Routine.NextFrame();
            }
        }

        private class Box : IDisposable {
            public Bullet Bullet { get; }
            public Vector2 StartPosition { get; }
            public Vector2 TargetPosition { get; }

            public Box(Bullet bullet, Vector2 startPosition, Vector2 targetPosition) {
                Bullet = bullet;
                StartPosition = startPosition;
                TargetPosition = targetPosition;
            }

            public void Dispose() {
                Destroy(Bullet.gameObject);
            }
        }

        private class BoxState : IAttackObjectState<Box> {
            public Vector2 Position { get; set; }
            public float Rotation { get; set; }
            public float Alpha { get; set; }

            public BoxState(Vector2 position, float rotation, float alpha) {
                Position = position;
                Rotation = rotation;
                Alpha = alpha;
            }

            public BoxState(Box box) {
                Position = box.Bullet.RawPosition;
                Rotation = box.Bullet.Rotation;
                Alpha = box.Bullet.Alpha;
            }

            public void Apply(Box box) {
                box.Bullet.SetRawPositionAndRotation(Position, Rotation);
                box.Bullet.Alpha = Alpha;
            }

            public static BoxState Lerp(BoxState from, BoxState to, float t) {
                var position = Vector2.Lerp(from.Position, to.Position, t);
                var rotation = Mathf.LerpAngle(from.Rotation, to.Rotation, t);
                var alpha = Mathf.Lerp(from.Alpha, to.Alpha, t);

                return new BoxState(position, rotation, alpha);
            }
        }

        private class LightningState : IAttackObjectState<Bullet> {
            public Vector2 Position { get; private set; }

            public LightningState(Bullet bullet) {
                Position = bullet.RawPosition;
            }

            public void Apply(Bullet bullet) {
                bullet.RawPosition = Position;           
            }
        }

        private class State {
            public double Time { get; }
            public BoxState[] BoxesStates { get; }
            public LightningState[] LightningsStates { get; }

            public State(double time, BoxState[] boxesStates, LightningState[] lightningsStates) {
                Time = time;
                BoxesStates = boxesStates;
                LightningsStates = lightningsStates;
            }
        }
    }
}
