using System.Collections.Generic;
using System.Linq;
using System.Threading;
using UnityEngine;
using Violoncello.Routines;

namespace Violoncello.Harlow.Gameplay.Encounters {
    [CreateAssetMenu(fileName = "camera-meteors", menuName = "Project/Encounters/Attack/Cameras/Meteors")]
    public class CameraMeteorsAttackStrategy : RewindableAttackStrategy {
        [SerializeField]
        private Bullet _boxBulletPrefab;

        [SerializeField]
        private Bullet _lightningBulletPrefab;

        [Header("Spawning")]
        [SerializeField]
        private float _boxesSpawnDistance;

        [Header("Spawn Delays")]
        [SerializeField, Min(0.001f)]
        private float _firstBoxSpawnDelaySeconds;

        [SerializeField, Min(0.001f)]
        private float _boxSpawnDelaySeconds;

        [SerializeField, Min(0.001f)]
        private float _lightningLayerSpawnDelaySeconds;

        [Header("Boxes Properties")]
        [SerializeField, Min(1f)]
        private float _boxDefaultScale;

        [SerializeField, Min(1f)]
        private float _boxMaxScale;

        [SerializeField, Min(0f)]
        private float _boxInitialRotationSpeed;

        [SerializeField, Min(0f)]
        private float _boxRotationSpeedAcceleration;

        [SerializeField, Min(0f)]
        private float _boxMaxRotationSpeed;

        [SerializeField, Min(0f)]
        private float _boxMovementTimeSeconds;

        [SerializeField, Min(0f)]
        private float _boxDisappearDelaySeconds;

        [SerializeField, Min(0f)]
        private float _boxDisappearTimeSeconds;

        [Header("Lightnings Properties")]
        [SerializeField]
        private int _lightningLayersPerBox;

        [SerializeField]
        private int _lightningsPerLayer;

        [SerializeField]
        private float _lightningsMinInitialMovementSpeed;

        [SerializeField]
        private float _lightningsMaxInitialMovementSpeed;

        [SerializeField]
        private float _lightningsMovementAcceleration;

        [SerializeField]
        private float _lightningsMaxMovementSpeed;

        [SerializeField]
        private float _lightningFadeInTimeSeconds;

        [Header("Fairness")]
        [SerializeField, Min(1)]
        private int _tensionPointsPerBox = 1;

        private List<Bullet> boxes;
        private List<LightningsLayer> lightningLayers;

        private Stack<State> states;

        protected override IEnumerator<Routine> OnPerformRewindableAttackRoutine(CancellationToken cancellationToken) {
            boxes = new();
            lightningLayers = new();
            states = new();

            yield return Routine.WaitForSubroutine(SpawnBoxesRoutine(cancellationToken));
        }

        protected override void OnAttackFinished() {
            boxes.ClearAndDestroyMonoBehaviourGameObjects();
            lightningLayers.ClearAndDispose();
        }

        protected override void SaveState() {
            var boxesStates = boxes.Select(box => new BoxState(box)).ToArray();
            var lightningLayersStates = lightningLayers.Select(layer => new LightningsLayerState(layer)).ToArray();

            var state = new State(boxesStates, lightningLayersStates);

            states.Push(state);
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
                        var interpolatedBoxStates = new BoxState[nextState.BoxStates.Length];

                        for (int i = 0; i < interpolatedBoxStates.Length; i++) {
                            interpolatedBoxStates[i] = BoxState.Lerp(state.BoxStates[i], nextState.BoxStates[i], rest);
                        }

                        ApplyStatesAndDestroyExcess(boxes, interpolatedBoxStates);

                        var interpolatedLightningsLayers = new LightningsLayerState[nextState.LightningsLayerStates.Length];

                        for (int i = 0; i < interpolatedLightningsLayers.Length; i++) {
                            interpolatedLightningsLayers[i] = LightningsLayerState.Lerp(state.LightningsLayerStates[i], nextState.LightningsLayerStates[i], rest);
                        }

                        ApplyStatesAndDisposeExcess(lightningLayers, interpolatedLightningsLayers);
                    }
                    else {
                        ApplyStatesAndDestroyExcess(boxes, state.BoxStates);
                        ApplyStatesAndDisposeExcess(lightningLayers, state.LightningsLayerStates);
                    }
                }

                yield return Routine.NextFrame();
            }
        }

        private IEnumerator<Routine> SpawnBoxesRoutine(CancellationToken cancellationToken) {
            yield return Routine.WaitForSeconds(_firstBoxSpawnDelaySeconds, cancellationToken);

            while (!cancellationToken.IsCancellationRequested) {
                var position = Soul.RawPosition != DodgeBox.RawPosition
                    ? DodgeBox.RawPosition + (Soul.RawPosition - DodgeBox.RawPosition).normalized * _boxesSpawnDistance
                    : DodgeBox.RawPosition + Random.insideUnitCircle.normalized * _boxesSpawnDistance;

                var box = Instantiate(_boxBulletPrefab, position, new());
                box.SetLocalScale(_boxDefaultScale);
                box.TensionPoints = _tensionPointsPerBox;

                boxes.Add(box);

                Routine.Run(HandleBoxRoutine(box, cancellationToken));

                yield return Routine.WaitForSeconds(_boxSpawnDelaySeconds * AttackTimeScale, cancellationToken);
            }
        }

        private IEnumerator<Routine> HandleBoxRoutine(Bullet box, CancellationToken cancellationToken) {
            var startPosition = box.RawPosition;
            var rotationDirection = RandomEx.Sign;
            var rotationSpeed = _boxInitialRotationSpeed * rotationDirection;

            Routine.Run(box.FadeInRoutine(_boxMovementTimeSeconds * AttackTimeScale / 3f));

            yield return Routine.DoOverTime(_boxMovementTimeSeconds * AttackTimeScale, cancellationToken, (t) => {
                UpdateBoxRotation(box, ref rotationSpeed, rotationDirection);

                box.RawPosition = Vector2.Lerp(startPosition, DodgeBox.RoundPosition, Easing.InOutSine(t));
            });

            box.ColliderEnabled = false;

            Routine.Run(SpawnLightningsRoutine(DodgeBox.RoundPosition, cancellationToken));

            yield return Routine.DoOverTime(_boxDisappearDelaySeconds, cancellationToken, (t) => {
                UpdateBoxRotation(box, ref rotationSpeed, rotationDirection);
            });

            yield return Routine.DoOverTime(_boxDisappearTimeSeconds, cancellationToken, (t) => {
                UpdateBoxRotation(box, ref rotationSpeed, rotationDirection);

                box.SetLocalScale(Mathf.Lerp(_boxDefaultScale, _boxMaxScale, t));
                box.Alpha = Easing.InSine(1f - t);
            });
        }

        private void UpdateBoxRotation(Bullet box, ref float rotationSpeed, float rotationDirection) {
            rotationSpeed += Time.deltaTime * AttackTimeScale * _boxRotationSpeedAcceleration * rotationDirection;
            rotationSpeed = rotationDirection == 1
                 ? Mathf.Min(rotationSpeed, _boxMaxRotationSpeed)
                 : Mathf.Max(rotationSpeed, -_boxMaxRotationSpeed);

            box.transform.rotation = Quaternion.Euler(0f, 0f, box.transform.eulerAngles.z + Time.deltaTime * AttackTimeScale * rotationSpeed);
        }

        private IEnumerator<Routine> SpawnLightningsRoutine(Vector2 position, CancellationToken cancellationToken) {
            var angleStep = 360f / _lightningsPerLayer;
            var layerOffset = angleStep / 2f;
            var randomOffset = Random.Range(-layerOffset, layerOffset);

            for (int i = 0; i < _lightningLayersPerBox; i++) {
                var bullets = new List<Bullet>();
                var angleOffset = i % 2 == 0
                    ? randomOffset
                    : randomOffset + layerOffset;

                for (int j = 0; j < _lightningsPerLayer; j++) {
                    var bullet = Instantiate(_lightningBulletPrefab, position, Quaternion.Euler(0f, 0f, angleStep * j + angleOffset));
                    bullet.SortingOrder = 8;

                    bullets.Add(bullet);
                }

                var movementSpeed = Mathf.Lerp(_lightningsMaxInitialMovementSpeed, _lightningsMinInitialMovementSpeed, (float)i / _lightningLayersPerBox);

                var layer = new LightningsLayer(bullets, angleOffset, movementSpeed, DodgeBox.RoundPosition);
                lightningLayers.Add(layer);

                Routine.Run(HandleLightningsMovementRoutine(layer, cancellationToken));

                yield return Routine.WaitForSeconds(_lightningLayerSpawnDelaySeconds * AttackTimeScale, cancellationToken);
            }
        }

        private IEnumerator<Routine> HandleLightningsMovementRoutine(LightningsLayer layer, CancellationToken cancellationToken) {
            Routine.Run(layer.FadeInRoutine(_lightningFadeInTimeSeconds, cancellationToken));

            while (!cancellationToken.IsCancellationRequested) {
                layer.MovementSpeed += Time.deltaTime * AttackTimeScale * _lightningsMovementAcceleration;
                layer.MovementSpeed = Mathf.Min(layer.MovementSpeed, _lightningsMaxMovementSpeed);

                layer.Distance += Time.deltaTime * AttackTimeScale * layer.MovementSpeed;

                layer.UpdateBullets();

                yield return Routine.NextFrame();
            }    
        }

        public override void DrawGizmos(DodgeBox dodgeBox, Soul soul) {
            Gizmos.color = Color.green;
            GizmosEx.DrawWireCircle(dodgeBox.transform.position, _boxesSpawnDistance, 36);
        }

        private class LightningsLayer : System.IDisposable {
            public List<Bullet> Bullets { get; }

            public Vector3 Center { get; }

            public float Angle { get; }
            public float InitialMovementSpeed { get; }

            public float MovementSpeed { get; set; }
            public float Distance { get; set; }
            public float Alpha { get; set; }

            public LightningsLayer(List<Bullet> bullets, float angle, float initialMovementSpeed, Vector3 center) {
                Bullets = bullets;
                Angle = angle;
                InitialMovementSpeed = initialMovementSpeed;
                MovementSpeed = initialMovementSpeed;
                Center = center;
            }

            public void UpdateBullets() {
                var angleStep = 360f / Bullets.Count;

                for (int i = 0; i < Bullets.Count; i++) {
                    var bullet = Bullets[i];

                    bullet.RawPosition = Center + Quaternion.Euler(0f, 0f, Angle + angleStep * i) * new Vector2(0f, Distance);
                    bullet.Alpha = Alpha;
                }
            }

            public IEnumerator<Routine> FadeInRoutine(float timeSeconds, CancellationToken cancellationToken) {
                yield return Routine.DoOverTime(timeSeconds, cancellationToken, (t) => {
                    Alpha = Easing.OutSine(t);

                    foreach (var bullet in Bullets) {
                        bullet.Alpha = Alpha;
                    }
                });
            }

            public void Dispose() {
                foreach (var bullet in Bullets) {
                    Destroy(bullet.gameObject);
                }

                Bullets.Clear();
            }
        }

        private class State {
            public BoxState[] BoxStates { get; }
            public LightningsLayerState[] LightningsLayerStates { get; }

            public State(BoxState[] boxStates, LightningsLayerState[] layerStates) {
                BoxStates = boxStates;
                LightningsLayerStates = layerStates;
            }
        }

        private class LightningsLayerState : IAttackObjectState<LightningsLayer> {
            public float Distance { get; }
            public float Alpha { get; }

            public LightningsLayerState(LightningsLayer layer) {
                Distance = layer.Distance;
                Alpha = layer.Alpha;
            }

            public LightningsLayerState(float distance, float alpha) {
                Distance = distance;
                Alpha = alpha;
            }

            public void Apply(LightningsLayer layer) {
                layer.Distance = Distance;
                layer.Alpha = Alpha;

                layer.UpdateBullets();
            }

            public static LightningsLayerState Lerp(LightningsLayerState from, LightningsLayerState to, float t) {
                var distance = Mathf.Lerp(from.Distance, to.Distance, t);
                var alpha = Mathf.Lerp(from.Alpha, to.Alpha, t);

                return new LightningsLayerState(distance, alpha);
            }
        }

        private class BoxState : IAttackObjectState<Bullet> {
            public Vector2 Position { get; }
            public float Angle { get; }
            public float Alpha { get; }
            public float Scale { get; }
            public bool ColliderEnabled { get; }

            public BoxState(Bullet box) {
                Position = box.RawPosition;
                Angle = box.transform.eulerAngles.z;
                Alpha = box.Alpha;
                Scale = box.transform.localScale.x;
                ColliderEnabled = box.ColliderEnabled;
            }

            public BoxState(Vector2 position, float angle, float alpha, float scale, bool colliderEnabled) {
                Position = position;
                Angle = angle;
                Alpha = alpha;
                Scale = scale;
                ColliderEnabled = colliderEnabled;
            }

            public void Apply(Bullet box) {
                box.RawPosition = Position;
                box.SetLocalScale(Scale);
                box.Alpha = Alpha;
                box.transform.rotation = Quaternion.Euler(0f, 0f, Angle);
                box.ColliderEnabled = ColliderEnabled;
            }

            public static BoxState Lerp(BoxState from, BoxState to, float t) {
                var position = Vector2.Lerp(from.Position, to.Position, t);
                var angle = Mathf.LerpAngle(from.Angle, to.Angle, t);
                var alpha = Mathf.Lerp(from.Alpha, to.Alpha, t);
                var scale = Mathf.Lerp(from.Scale, to.Scale, t);

                return new BoxState(position, angle, alpha, scale, from.ColliderEnabled);
            }
        }
    }
}
