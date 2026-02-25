using System.Threading;
using System.Collections.Generic;
using UnityEngine;

namespace Violoncello.Routines {
    public readonly partial struct Routine {
        public static Routine WaitForSeconds(float value, CancellationToken cancellationToken = default) {
            return new Routine(PlayerLoopTiming.Update, WaitForSecondsRoutine(value, cancellationToken));
        }

        private static IEnumerator<Routine> WaitForSecondsRoutine(float value, CancellationToken cancellationToken = default) {
            if (value <= 0) {
                yield return NextFrame();
                yield break;
            }

            var elapsedTime = 0f;

            while (elapsedTime < value && !cancellationToken.IsCancellationRequested) {
                elapsedTime += Time.deltaTime;

                yield return NextFrame();
            }
        }

        public class SequenceBuilder {
            private List<RoutineWrapper> routines;

            internal SequenceBuilder() {
                routines = new();
            }

            public SequenceBuilder Add(IEnumerator<Routine> routine) {
                routines.Add(new RoutineWrapper(routine, Mode.Forget));

                return this;
            }

            public SequenceBuilder WaitForSubroutine(IEnumerator<Routine> routine) {
                routines.Add(new RoutineWrapper(routine, Mode.Wait));

                return this;
            }

            public SequenceBuilder WaitForSeconds(float timeSeconds, CancellationToken cancellationToken = default) {
                routines.Add(new RoutineWrapper(WaitForSecondsRoutine(timeSeconds, cancellationToken), Mode.Wait));

                return this;
            }

            public Routine Build() {
                return new Routine(RunSequenceRoutine());
            }

            private IEnumerator<Routine> RunSequenceRoutine() {
                foreach (var wrapper in routines) {
                    switch (wrapper.Mode) {
                        case Mode.Forget:
                            Routine.Run(wrapper.Enumerator);
                            continue;

                        case Mode.Wait:
                            yield return Routine.WaitForSubroutine(wrapper.Enumerator);
                            break;

                        default:
                            throw new System.Exception($"Unhandled case: {wrapper.Mode}");
                    }
                }
            }

            private class RoutineWrapper {
                public IEnumerator<Routine> Enumerator { get; }
                public Mode Mode { get; }

                public RoutineWrapper(IEnumerator<Routine> enumerator, Mode mode) {
                    Enumerator = enumerator;
                    Mode = mode;
                }
            }

            public enum Mode {
                Forget = 0,
                Wait = 1
            }
        }
    }
}
