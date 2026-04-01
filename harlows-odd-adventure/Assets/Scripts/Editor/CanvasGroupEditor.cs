#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

namespace Violoncello.Harlow.EditorScripts {
    [CustomEditor(typeof(CanvasGroup))]
    public class CanvasGroupEditor : Editor {
        private const int ButtonWidthPixels = 100;
        private const int ButtonHeightPixels = 20;

        private float _alpha = 1f;

        public override void OnInspectorGUI() {
            DrawDefaultInspector();

            GUILayout.Space(10);

            GUILayout.BeginHorizontal();

            var canvasGroup = (CanvasGroup)target;

            if (canvasGroup.alpha > 0) {
                if (GUILayout.Button("Hide", GUILayout.MinWidth(ButtonWidthPixels), GUILayout.MinHeight(ButtonHeightPixels))) {
                    EditorUtility.SetDirty(target);

                    _alpha = canvasGroup.alpha;
                    canvasGroup.alpha = 0f;
                }
            }
            else {
                if (GUILayout.Button("Show", GUILayout.MinWidth(ButtonWidthPixels), GUILayout.MinHeight(ButtonHeightPixels))) {
                    EditorUtility.SetDirty(target);

                    canvasGroup.alpha = _alpha;
                }
            }

            GUILayout.FlexibleSpace();

            GUILayout.EndHorizontal();
        }
    }
}
#endif