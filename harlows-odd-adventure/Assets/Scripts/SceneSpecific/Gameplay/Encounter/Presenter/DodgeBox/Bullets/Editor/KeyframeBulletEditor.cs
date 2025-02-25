using UnityEditor;
using UnityEngine;

namespace Violoncello.Harlow.Gameplay.Encounters.UnityEditor {
    [CustomEditor(typeof(KeyframeBullet))]
    public class KeyframeBulletEditor : Editor {
        public override void OnInspectorGUI() {
            var bullet = (KeyframeBullet)target;
            
            if (GUILayout.Button("Add Keyframe")) {
                bullet.Keyframes.Add(new(bullet.RoundPosition));
            }

            if (GUILayout.Button("Save Keyframes")) {

            }
        }
    }
}
