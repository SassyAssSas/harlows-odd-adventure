using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Routines;

namespace Violoncello.Harlow.Gameplay.Encounters {
    public class TrashcanLidPress : PixelPerfectMonobehaviour {
        [SerializeField]
        private Bullet _leftBullet;

        [SerializeField]
        private Bullet _rightBullet;

        [SerializeField]
        private WarningRay _warningRay;

        [SerializeField, Min(0f)]
        private float _warningRayWidth = 1.25f;

        [Header("Default Settings")]
        [field: SerializeField, Min(0f)]
        public float DefaultPressTimeSeconds { get; private set; }

        [field: SerializeField, Min(0f)]
        public float DefaultSpreadTimeSeconds { get; private set; }

        private float _alpha;
        public float Alpha {
            get => _alpha;
            set {
                _alpha = value;
                _leftBullet.Alpha = value;
                _rightBullet.Alpha = value;
            }
        }

        private float _distance;
        public float Distance {
            get => _distance;
            set {
                _distance = value;

                var halfDistance = value / 2f;
                _leftBullet.RawPosition3D = RoundPosition3D + halfDistance * -transform.right;
                _rightBullet.RawPosition3D = RoundPosition3D + halfDistance * transform.right;
            }
        }

        private CancellationTokenSource pressCancellationTokenSource;
        private CancellationTokenSource animationCancellationTokenSource;

        private void OnDestroy() {
            pressCancellationTokenSource?.Cancel();
            pressCancellationTokenSource?.Dispose();
            pressCancellationTokenSource = null;

            animationCancellationTokenSource?.Cancel();
            animationCancellationTokenSource?.Dispose();
            animationCancellationTokenSource = null;
        }

        public void FadeIn(float timeSeconds, CancellationToken cancellationToken = default) {
            ResetAnimationCancellationTokenSource(cancellationToken);

            Routine.Run(FadeInInternalRoutine(timeSeconds, animationCancellationTokenSource.Token));
        }

        public IEnumerator<Routine> FadeInRoutine(float timeSeconds, CancellationToken cancellationToken = default) {
            ResetAnimationCancellationTokenSource(cancellationToken);

            yield return Routine.WaitForSubroutine(FadeInInternalRoutine(timeSeconds, animationCancellationTokenSource.Token));
        }

        private IEnumerator<Routine> FadeInInternalRoutine(float timeSeconds, CancellationToken cancellationToken = default) {
            yield return Routine.DoOverTime(timeSeconds, cancellationToken, (t) => {
                Alpha = Easing.InSine(t);
            });
        }

        public void FadeOut(float timeSeconds, CancellationToken cancellationToken = default) {
            ResetAnimationCancellationTokenSource(cancellationToken);

            Routine.Run(FadeOutInternalRoutine(timeSeconds, animationCancellationTokenSource.Token));
        }

        public IEnumerator<Routine> FadeOutRoutine(float timeSeconds, CancellationToken cancellationToken = default) {
            ResetAnimationCancellationTokenSource(cancellationToken);

            yield return Routine.WaitForSubroutine(FadeOutInternalRoutine(timeSeconds, animationCancellationTokenSource.Token));
        }

        private IEnumerator<Routine> FadeOutInternalRoutine(float timeSeconds, CancellationToken cancellationToken = default) {
            yield return Routine.DoOverTime(timeSeconds, cancellationToken, (t) => {
                Alpha = Easing.OutSine(1f - t);
            });
        }

        public void PressAndSpread(float distance, float warningTimeSeconds, float restTimeSeconds, CancellationToken cancellationToken = default) {
            PressAndSpread(distance, warningTimeSeconds, DefaultPressTimeSeconds, restTimeSeconds, DefaultSpreadTimeSeconds, cancellationToken);
        }

        public void PressAndSpread(float distance, float warninigTimeSeconds, float pressTimeSeconds, float restTimeSeconds, float spreadTimeSeconds, CancellationToken cancellationToken = default) {
            ResetPressCancellationTokenSource(cancellationToken);

            Routine.Run(PressAndSpreadInternalRoutine(distance, warninigTimeSeconds, pressTimeSeconds, restTimeSeconds, spreadTimeSeconds, pressCancellationTokenSource.Token));
        }

        public IEnumerator<Routine> PressAndSpreadRoutine(float distance, float warningTimeSeconds, float restTimeSeconds, CancellationToken cancellationToken = default) {
            return PressAndSpreadRoutine(distance, warningTimeSeconds, DefaultPressTimeSeconds, restTimeSeconds, DefaultSpreadTimeSeconds, cancellationToken);
        }

        public IEnumerator<Routine> PressAndSpreadRoutine(float distance, float warninigTimeSeconds, float pressTimeSeconds, float restTimeSeconds, float spreadTimeSeconds, CancellationToken cancellationToken = default) {
            ResetPressCancellationTokenSource(cancellationToken);

            yield return Routine.WaitForSubroutine(PressAndSpreadInternalRoutine(distance, warninigTimeSeconds, pressTimeSeconds, restTimeSeconds, spreadTimeSeconds, pressCancellationTokenSource.Token));
        }

        private IEnumerator<Routine> PressAndSpreadInternalRoutine(float distance, float warninigTimeSeconds, float pressTimeSeconds, float restTimeSeconds, float spreadTimeSeconds, CancellationToken cancellationToken) {
            yield return Routine.WaitForSubroutine(PressInternalRoutine(distance, warninigTimeSeconds, pressTimeSeconds, cancellationToken));

            yield return Routine.WaitForSeconds(restTimeSeconds, cancellationToken);

            yield return Routine.WaitForSubroutine(SpreadInternalRoutine(distance, spreadTimeSeconds, cancellationToken));
        }

        public void Press(float distance, float warningTimeSeconds, CancellationToken cancellationToken = default) {
            Press(distance, warningTimeSeconds, DefaultPressTimeSeconds, cancellationToken);
        }

        public void Press(float distance, float warningTimeSeconds, float pressTimeSeconds, CancellationToken cancellationToken = default) {
            ResetPressCancellationTokenSource(cancellationToken);

            Routine.Run(PressInternalRoutine(distance, warningTimeSeconds, pressTimeSeconds, pressCancellationTokenSource.Token));
        }

        public IEnumerator<Routine> PressRoutine(float distance, float warningTimeSeconds, CancellationToken cancellationToken = default) {
            return PressRoutine(distance, warningTimeSeconds, DefaultPressTimeSeconds, cancellationToken);
        }

        public IEnumerator<Routine> PressRoutine(float distance, float warningTimeSeconds, float pressTimeSeconds, CancellationToken cancellationToken = default) {
            ResetPressCancellationTokenSource(cancellationToken);

            yield return Routine.WaitForSubroutine(PressInternalRoutine(distance, warningTimeSeconds, pressTimeSeconds, pressCancellationTokenSource.Token));
        }

        private IEnumerator<Routine> PressInternalRoutine(float distance, float warningTimeSeconds, float pressTimeSeconds, CancellationToken cancellationToken) {
            yield return Routine.WaitForSubroutine(_warningRay.ShowRoutine(RoundPosition3D, _warningRayWidth, transform.eulerAngles.z + 90f, warningTimeSeconds, cancellationToken, distance));

            var halfDistance = distance / 2f;

            yield return Routine.DoOverTime(pressTimeSeconds, cancellationToken, (t) => {
                _leftBullet.RawPosition3D = Vector3.Lerp(RoundPosition3D + halfDistance * -transform.right, RoundPosition3D, Easing.InSine(t));
                _rightBullet.RawPosition3D = Vector3.Lerp(RoundPosition3D + halfDistance * transform.right, RoundPosition3D, Easing.InSine(t));
            });
        }

        public void Spread(float distance, CancellationToken cancellationToken = default) {
            Spread(distance, DefaultSpreadTimeSeconds, cancellationToken);
        }

        public void Spread(float distance, float timeSeconds, CancellationToken cancellationToken = default) {
            ResetPressCancellationTokenSource(cancellationToken);

            Routine.Run(SpreadInternalRoutine(distance, timeSeconds, pressCancellationTokenSource.Token));
        }

        public IEnumerator<Routine> SpreadRoutine(float distance, CancellationToken cancellationToken = default) {
            return SpreadRoutine(distance, DefaultSpreadTimeSeconds, cancellationToken);
        }

        public IEnumerator<Routine> SpreadRoutine(float distance, float timeSeconds, CancellationToken cancellationToken = default) {
            ResetPressCancellationTokenSource(cancellationToken);

            yield return Routine.WaitForSubroutine(SpreadInternalRoutine(distance, timeSeconds, pressCancellationTokenSource.Token));
        }

        private IEnumerator<Routine> SpreadInternalRoutine(float distance, float timeSeconds, CancellationToken cancellationToken) {
            var halfDistance = distance / 2f;

            yield return Routine.DoOverTime(timeSeconds, cancellationToken, (t) => {
                _leftBullet.RawPosition3D = Vector3.Lerp(RoundPosition3D, RoundPosition3D + halfDistance * -transform.right, t);
                _rightBullet.RawPosition3D = Vector3.Lerp(RoundPosition3D, RoundPosition3D + halfDistance * transform.right, t);
            });
        }

        private void ResetPressCancellationTokenSource(CancellationToken cancellationToken) {
            pressCancellationTokenSource?.Cancel();
            pressCancellationTokenSource?.Dispose();
            pressCancellationTokenSource = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        }

        private void ResetAnimationCancellationTokenSource(CancellationToken cancellationToken) {
            animationCancellationTokenSource?.Cancel();
            animationCancellationTokenSource?.Dispose();
            animationCancellationTokenSource = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        }
    }
}
