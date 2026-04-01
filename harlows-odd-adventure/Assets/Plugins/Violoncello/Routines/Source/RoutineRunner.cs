using System.Collections.Generic;
using UnityEngine;
using UnityEngine.PlayerLoop;
using Violoncello.PlayerLoopExtensions;
using Violoncello.Routines.PlayerLoop;

namespace Violoncello.Routines {
    internal static class RoutineRunner {
        private static Dictionary<PlayerLoopTiming, SortedList<int, List<RoutineTuple>>> timingRoutineRunnerPairs;
        private static Dictionary<PlayerLoopTiming, Queue<RoutineTuplePriorityPair>> routinesToAdd;

        private static readonly object RoutineRunnerLock = new();

        private static int nextEarlistIndex = -1;
        private static int nextLatestIndex = 0;

        public static RoutineAwaiter Run(IEnumerator<Routine> routine, RoutinePriority priority, PauseToken pauseToken = default) {
            lock (RoutineRunnerLock) {
                var awaiter = new RoutineAwaiter();

                var tuple = new RoutineTuple(awaiter, routine, pauseToken);

                if (tuple.TryTick(out Routine response)) {
                    int index;

                    if (priority.InsertFirst) {
                        index = nextEarlistIndex;
                        nextEarlistIndex--;
                    }
                    else if (priority.InsertLast) {
                        index = nextLatestIndex;
                        nextLatestIndex++;
                    }
                    else {
                        index = priority.Index;
                        nextEarlistIndex = Mathf.Min(nextEarlistIndex - 1, priority.Index - 1);
                        nextLatestIndex = Mathf.Max(nextEarlistIndex + 1, priority.Index + 1);
                    }

                    var pair = new RoutineTuplePriorityPair(tuple, index);

                    routinesToAdd[response.Timing].Enqueue(pair);
                }

                return awaiter;
            }
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void OnApplicationStarting() {
            timingRoutineRunnerPairs = new() {
                { PlayerLoopTiming.Initialization, new() },
                { PlayerLoopTiming.EarlyUpdate, new() },
                { PlayerLoopTiming.FixedUpdate, new() },
                { PlayerLoopTiming.PreUpdate, new() },
                { PlayerLoopTiming.Update, new() },
                { PlayerLoopTiming.PreLateUpdate, new() },
                { PlayerLoopTiming.PostLateUpdate, new() },
            };

            routinesToAdd = new() {
                { PlayerLoopTiming.Initialization, new() },
                { PlayerLoopTiming.EarlyUpdate, new() },
                { PlayerLoopTiming.FixedUpdate, new() },
                { PlayerLoopTiming.PreUpdate, new() },
                { PlayerLoopTiming.Update, new() },
                { PlayerLoopTiming.PreLateUpdate, new() },
                { PlayerLoopTiming.PostLateUpdate, new() },
            };

            PlayerLoopBuilder.FromDefault()
                             .AddToSubSystem<Initialization, RoutinePlayerLoopSystem.Initialization>(Initialization)
                             .AddToSubSystem<EarlyUpdate, RoutinePlayerLoopSystem.EarlyUpdate>(EarlyUpdate)
                             .AddToSubSystem<FixedUpdate, RoutinePlayerLoopSystem.FixedUpdate>(FixedUpdate)
                             .AddToSubSystem<PreUpdate, RoutinePlayerLoopSystem.PreUpdate>(PreUpdate)
                             .AddToSubSystem<Update, RoutinePlayerLoopSystem.Update>(Update)
                             .AddToSubSystem<PreLateUpdate, RoutinePlayerLoopSystem.PreLateUpdate>(PreLateUpdate)
                             .AddToSubSystem<PostLateUpdate, RoutinePlayerLoopSystem.PostLateUpdate>(PostLateUpdate)
                             .SetPlayerLoop();
        }

        private static void Initialization() {
            AddEnqueuedRoutines();

            UpdateBehaviour(PlayerLoopTiming.Initialization);
        }

        private static void EarlyUpdate() => UpdateBehaviour(PlayerLoopTiming.EarlyUpdate);

        private static void FixedUpdate() => UpdateBehaviour(PlayerLoopTiming.FixedUpdate);

        private static void PreUpdate() => UpdateBehaviour(PlayerLoopTiming.PreUpdate);

        private static void Update() => UpdateBehaviour(PlayerLoopTiming.Update);

        private static void PreLateUpdate() => UpdateBehaviour(PlayerLoopTiming.PreLateUpdate);

        private static void PostLateUpdate() => UpdateBehaviour(PlayerLoopTiming.PostLateUpdate);

        private static void AddEnqueuedRoutines() {
            foreach (var keyValuePair in routinesToAdd) {
                var timing = keyValuePair.Key;
                var queue = keyValuePair.Value;

                while (queue.TryDequeue(out RoutineTuplePriorityPair tuplePriorityPair)) {
                    if (timingRoutineRunnerPairs[timing].TryGetValue(tuplePriorityPair.Priority, out List<RoutineTuple> tuple)) {
                        tuple.Add(tuplePriorityPair.Tuple);
                    }
                    else {
                        timingRoutineRunnerPairs[timing].Add(tuplePriorityPair.Priority, new() { tuplePriorityPair.Tuple });
                    }
                }
            }
        }

        private static void UpdateBehaviour(PlayerLoopTiming timing) {
            if (timingRoutineRunnerPairs.TryGetValue(timing, out SortedList<int, List<RoutineTuple>> timingRoutines)) {
                var prioritiesToRemove = new List<int>();

                foreach (var pair in timingRoutines) {
                    var priority = pair.Key;
                    var tuples = pair.Value;

                    var tuplesToRemove = new List<RoutineTuple>();

                    foreach (var tuple in tuples) {
                        if (tuple.TryTick(out Routine response)) {
                            if (response.Timing != timing) {
                                tuplesToRemove.Add(tuple);

                                if (timingRoutineRunnerPairs[response.Timing].TryGetValue(priority, out List<RoutineTuple> runningTuples)) {
                                    runningTuples.Add(tuple);
                                }
                                else {
                                    timingRoutineRunnerPairs[response.Timing].Add(priority, new() { tuple });
                                }
                            }
                        }
                        else {
                            tuplesToRemove.Add(tuple);
                        }
                    }

                    foreach (var tuple in tuplesToRemove) {
                        tuples.Remove(tuple);

                        if (tuples.Count == 0) {
                            prioritiesToRemove.Add(priority);
                        }
                    }
                }

                foreach (var priority in prioritiesToRemove) {
                    timingRoutines.Remove(priority);
                }
            }
        }

        private class RoutineTuple {
            public bool IsRoutinePaused => _pauseToken.Paused;

            private readonly RoutineAwaiter _awaiter;
            private readonly PauseToken _pauseToken;

            private readonly Stack<IEnumerator<Routine>> enumeratorsChain;

            private IEnumerator<Routine> currentEnumerator;

            public RoutineTuple(RoutineAwaiter awaiter, IEnumerator<Routine> enumerator, PauseToken pauseToken) {
                _awaiter = awaiter;
                _pauseToken = pauseToken;

                enumeratorsChain = new();

                currentEnumerator = enumerator;
            }

            public bool TryTick(out Routine response) {
                if (currentEnumerator == null) {
                    _awaiter.Complete();

                    response = default;

                    return false;
                }

                if (!_pauseToken.Paused) {
                    if (currentEnumerator.MoveNext()) {
                        response = currentEnumerator.Current;

                        if (response.TryGetInternalRoutine(out IEnumerator<Routine> internalRoutine)) {
                            enumeratorsChain.Push(currentEnumerator);

                            currentEnumerator = internalRoutine;

                            return TryTick(out response);
                        }
                    }
                    else {
                        enumeratorsChain.TryPop(out currentEnumerator);

                        return TryTick(out response);
                    }
                }

                response = currentEnumerator.Current;

                return true;
            }
        }

        private class RoutineTuplePriorityPair {
            public RoutineTuple Tuple { get; set; }
            public int Priority { get; set; }

            public RoutineTuplePriorityPair(RoutineTuple tuple, int priority) {
                Tuple = tuple;
                Priority = priority;
            }
        }
    }
}
