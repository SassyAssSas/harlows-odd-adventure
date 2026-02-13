#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

namespace Violoncello {
    [CustomPropertyDrawer(typeof(GetComponentInChildrenAttribute))]
    public class GetComponentInChildrenPropertyDrawer : PropertyDrawer {
        private float WarningHeight => EditorGUIUtility.singleLineHeight * 2;
        private float WarningOffset = 2f;

        public override float GetPropertyHeight(SerializedProperty property, GUIContent label) {
            if (property.objectReferenceValue == null) {
                return EditorGUI.GetPropertyHeight(property, label) + WarningHeight + WarningOffset;
            }

            return EditorGUI.GetPropertyHeight(property, label);
        }

        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label) {
            if (property.propertyType != SerializedPropertyType.ObjectReference) {
                return;
            }

            if (property.serializedObject.targetObject is Component component) {
                GUI.enabled = false;

                EditorGUI.PropertyField(position, property, label, true);

                GUI.enabled = true;

                if (property.objectReferenceValue == null) {
                    var requiredComponent = component.gameObject.GetComponentInChildren(fieldInfo.FieldType);

                    if (requiredComponent != null) {
                        property.objectReferenceValue = requiredComponent;
                    }
                    else {
                        var helpBoxPosition = new Rect(position.x, position.y + EditorGUIUtility.singleLineHeight + WarningOffset, position.width, WarningHeight);

                        var previousFontSize = EditorStyles.helpBox.fontSize;
                        EditorStyles.helpBox.fontSize = 12;

                        EditorGUI.HelpBox(helpBoxPosition, $"This component requires a {fieldInfo.FieldType.Name} component in children!", MessageType.Error);

                        EditorStyles.helpBox.fontSize = previousFontSize;
                    }
                }
            }
        }
    }
}
#endif