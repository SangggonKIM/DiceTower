using UnityEditor;
using UnityEngine;

namespace Game.Common
{
    [CustomPropertyDrawer(typeof(ToggledByAttribute))]
    public sealed class ToggledByDrawer : PropertyDrawer
    {
        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            var toggledBy = (ToggledByAttribute)attribute;
            SerializedProperty toggle = property.serializedObject.FindProperty(toggledBy.ToggleFieldName);
            bool isEnabled = toggle == null || toggle.boolValue;
            using (new EditorGUI.DisabledScope(!isEnabled))
            {
                EditorGUI.PropertyField(position, property, label, true);
            }
        }

        public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
        {
            return EditorGUI.GetPropertyHeight(property, label, true);
        }
    }
}
