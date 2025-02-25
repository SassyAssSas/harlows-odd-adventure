using UnityEngine;

namespace Violoncello.Extensions {
    public static class GameObjectExtensions {
        public static T GetComponentBuffer<T>(this MonoBehaviour monoBehaviour, ref T buffer) where T : Component {
            if (buffer == null) {
                buffer = monoBehaviour.GetComponent<T>();
            }

            return buffer;
        }

        public static T GetComponentInChildrenBuffer<T>(this MonoBehaviour monoBehaviour, ref T buffer) where T : Component {
            if (buffer == null) {
                buffer = monoBehaviour.GetComponentInChildren<T>();
            }

            return buffer;
        }

        public static T[] GetComponentsInChildrenBuffer<T>(this MonoBehaviour monoBehaviour, ref T[] buffer) where T : Component {
            if (buffer == null) {
                buffer = monoBehaviour.GetComponentsInChildren<T>();
            }

            return buffer;
        }
    }
}
