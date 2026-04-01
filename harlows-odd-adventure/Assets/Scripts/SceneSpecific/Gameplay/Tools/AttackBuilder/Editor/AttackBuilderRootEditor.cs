using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;

namespace Violoncello.Harlow.Gameplay.Tools {
    [CustomEditor(typeof(AttackBuilderRoot))]
    public class AttackBuilderRootEditor : Editor {
        public override void OnInspectorGUI() {
            DrawDefaultInspector();

            GUILayout.Space(10);

            if (GUILayout.Button("Update DodgeBox and Soul")) {
                ((AttackBuilderRoot)target).UpdateDodgeBoxAndSoul();
            }
        }
    }
}
#endif