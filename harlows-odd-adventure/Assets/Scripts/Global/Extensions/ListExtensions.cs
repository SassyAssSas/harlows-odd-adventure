using System;
using System.Collections.Generic;
using UnityEngine;

namespace Violoncello.Harlow {
    public static class ListExtensions {
        public static void ClearAndDispose<T>(this List<T> list) where T : IDisposable {
            foreach (var item in list) {
                item.Dispose();
            }

            list.Clear();
        }

        public static void ClearAndDestroy(this List<GameObject> list) {
            foreach (var item in list) {
                UnityEngine.Object.Destroy(item);
            }

            list.Clear();
        }

        public static void ClearAndDestroyMonoBehaviourGameObjects<T>(this List<T> list) where T : MonoBehaviour {
            foreach (var item in list) {
                UnityEngine.Object.Destroy(item.gameObject);
            }

            list.Clear();
        }

        public static void ClearAndDestroyComponentGameObjects<T>(this List<T> list) where T : Component {
            foreach (var item in list) {
                UnityEngine.Object.Destroy(item.gameObject);
            }

            list.Clear();
        }
    }
}
