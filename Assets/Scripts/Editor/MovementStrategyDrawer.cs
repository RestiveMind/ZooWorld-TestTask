using System;
using System.Linq;
using UnityEngine;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine.UIElements;
using ZooWorld.Game;

namespace ZooWorld.Editor
{
    [CustomPropertyDrawer(typeof(IMovementStrategy))]
    public sealed class MovementStrategyDrawer : PropertyDrawer
    {
        private const string Postfix = "Movement";

        public override VisualElement CreatePropertyGUI(SerializedProperty property)
        {
            var root = new VisualElement();
            var dropdown = new PopupField<Type> { label = preferredLabel, choices = GetStrategyTypes().ToList() };
            dropdown.AddToClassList(BaseField<Type>.alignedFieldUssClassName);
            dropdown.formatSelectedValueCallback = DisplayName;
            dropdown.formatListItemCallback = DisplayName;
            root.Add(dropdown);

            var settings = new VisualElement();
            settings.AddToClassList(Foldout.contentUssClassName);
            root.Add(settings);

            void Refresh(SerializedProperty movement)
            {
                dropdown.SetValueWithoutNotify(movement.GetPropertyType());
                settings.Clear();
                if (movement.managedReferenceValue == null)
                    return;

                var child = movement.Copy();
                var hasChild = child.NextVisible(true);
                while (hasChild && child.depth > movement.depth)
                {
                    var field = new PropertyField();
                    settings.Add(field);
                    field.BindProperty(child);
                    hasChild = child.NextVisible(false);
                }

                if (settings.childCount == 0)
                    settings.Add(new HelpBox("no settings", HelpBoxMessageType.None));
            }

            dropdown.RegisterValueChangedCallback(change =>
            {
                AssignStrategy(property, change.newValue);
                Refresh(property);
            });
            root.TrackPropertyValue(property, movement =>
            {
                if (movement.GetPropertyType() != dropdown.value)
                    Refresh(movement);
            });
            Refresh(property);
            return root;
        }

        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            EditorGUI.BeginProperty(position, label, property);

            var headerRect = new Rect(position.x, position.y, position.width, EditorGUIUtility.singleLineHeight);
            var dropdownRect = EditorGUI.PrefixLabel(headerRect, label);

            var currentType = property.GetPropertyType();
            var currentName = currentType != null ? DisplayName(currentType) : "None";

            if (EditorGUI.DropdownButton(dropdownRect, new GUIContent(currentName), FocusType.Keyboard))
                ShowTypeMenu(property, currentType);

            if (property.managedReferenceValue != null)
            {
                EditorGUI.indentLevel++;
                property.DrawSerializedFields(
                    position,
                    position.y + EditorGUIUtility.singleLineHeight + EditorGUIUtility.standardVerticalSpacing);
                EditorGUI.indentLevel--; 
            }

            EditorGUI.EndProperty();
        }

        public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
        {
            var height = EditorGUIUtility.singleLineHeight + EditorGUIUtility.standardVerticalSpacing;
            if (property.managedReferenceValue != null)
                height += property.MeasureSerializedFields();
            return height;
        }

        private static void ShowTypeMenu(SerializedProperty property, Type currentType)
        {
            var menu = new GenericMenu();
            foreach (var type in GetStrategyTypes())
                menu.AddItem(new GUIContent(DisplayName(type)), type == currentType, () => AssignStrategy(property, type));

            menu.ShowAsContext();
        }

        private static IOrderedEnumerable<Type> GetStrategyTypes() => TypeCache.GetTypesDerivedFrom<IMovementStrategy>()
            .Where(type => !type.IsAbstract && !type.IsInterface)
            .OrderBy(type => type.Name);

        private static void AssignStrategy(SerializedProperty property, Type type)
        {
            try
            {
                var strategy = Activator.CreateInstance(type);
                property.serializedObject.Update();
                property.managedReferenceValue = strategy;
                property.serializedObject.ApplyModifiedProperties();
            }
            catch (Exception e)
            {
                Debug.LogError($"Failed to create instance of {type}: {e.Message}");
            }
        }

        private static string DisplayName(Type type) => type == null ? "None" : type.Name.Replace(Postfix, string.Empty);
    }
}

