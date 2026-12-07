using System;
using UnityEditor;
using UnityEngine;

namespace ZooWorld.Editor
{
    public static class SerializedPropertyExtensions
    {
        private const string EmptyLabelText = "no settings";

        public static Type GetPropertyType(this SerializedProperty element) =>
            element.managedReferenceValue?.GetType();

        public static float DrawSerializedFields(this SerializedProperty element, Rect position, float yPosition)
        {
            if (element == null)
                return 0f;

            float totalHeight = 0f;
            var iterator = element.Copy();

            if (!iterator.NextVisible(true))
            {
                var labelRect = new Rect(position.x, yPosition, position.width, EditorGUIUtility.singleLineHeight);
                EditorGUI.LabelField(labelRect, EmptyLabelText, EditorStyles.helpBox);
                return EditorGUIUtility.singleLineHeight + EditorGUIUtility.standardVerticalSpacing;
            }

            do
            {
                if (iterator.depth <= element.depth)
                    break;

                var propertyHeight = EditorGUI.GetPropertyHeight(iterator, true);
                var fieldRect = new Rect(position.x, yPosition, position.width, propertyHeight);
                EditorGUI.PropertyField(fieldRect, iterator, true);

                var fieldHeight = propertyHeight + EditorGUIUtility.standardVerticalSpacing;
                totalHeight += fieldHeight;
                yPosition += fieldHeight;
            }
            while (iterator.NextVisible(false));

            return totalHeight;
        }

        public static float MeasureSerializedFields(this SerializedProperty element)
        {
            var iterator = element.Copy();

            if (!iterator.NextVisible(true))
                return EditorGUIUtility.singleLineHeight + EditorGUIUtility.standardVerticalSpacing;

            float totalHeight = 0f;
            do
            {
                if (iterator.depth <= element.depth)
                    break;

                totalHeight += EditorGUI.GetPropertyHeight(iterator, true) + EditorGUIUtility.standardVerticalSpacing;
            }
            while (iterator.NextVisible(false));

            return totalHeight;
        }
    }
}
