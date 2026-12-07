using UnityEditor;
using UnityEngine;
using ZooWorld.Game;

namespace ZooWorld.Editor
{
    [CustomPropertyDrawer(typeof(RangeFloat))]
    public class RangeFloatPropertyDrawer : PropertyDrawer
    {
        private const float _spacing = 4f;
        private const float _labelWidth = 28f;

        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            var minProp = property.FindPropertyRelative("min");
            var maxProp = property.FindPropertyRelative("max");

            EditorGUI.BeginProperty(position, label, property);

            position = EditorGUI.PrefixLabel(position, label);

            var fieldWidth = (position.width - _labelWidth * 2f - _spacing * 3f) / 2f;
            var x = position.x;

            var minLabelRect = new Rect(x, position.y, _labelWidth, position.height);
            var minFieldRect = new Rect(x + _labelWidth, position.y, fieldWidth, position.height);

            x += _labelWidth + fieldWidth + _spacing;
            var maxLabelRect = new Rect(x, position.y, _labelWidth, position.height);
            var maxFieldRect = new Rect(x + _labelWidth, position.y, fieldWidth, position.height);

            var prevIndent = EditorGUI.indentLevel;
            EditorGUI.indentLevel = 0;

            EditorGUI.LabelField(minLabelRect, "Min");
            EditorGUI.showMixedValue = minProp.hasMultipleDifferentValues;
            EditorGUI.BeginChangeCheck();
            var newMinValue = EditorGUI.FloatField(minFieldRect, minProp.floatValue);
            if (EditorGUI.EndChangeCheck())
                minProp.floatValue = newMinValue;

            EditorGUI.LabelField(maxLabelRect, "Max");
            EditorGUI.showMixedValue = maxProp.hasMultipleDifferentValues;
            EditorGUI.BeginChangeCheck();
            var newMaxValue = EditorGUI.FloatField(maxFieldRect, maxProp.floatValue);
            if (EditorGUI.EndChangeCheck())
                maxProp.floatValue = newMaxValue;

            EditorGUI.showMixedValue = false;
            EditorGUI.indentLevel = prevIndent;

            EditorGUI.EndProperty();
        }

        public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
        {
            return EditorGUIUtility.singleLineHeight;
        }
    }
}