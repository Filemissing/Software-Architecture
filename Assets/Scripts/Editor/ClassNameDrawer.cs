using System;
using System.Linq;
using UnityEditor;
using UnityEngine;

[CustomPropertyDrawer(typeof(ClassNameAttribute))]
public class ClassNameDrawer : PropertyDrawer
{
    const string NONE = "(none)";

    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
    {
        if (property.propertyType != SerializedPropertyType.String)
        {
            EditorGUI.PropertyField(position, property, label);
            return;
        }

        Type baseType = ((ClassNameAttribute)attribute).baseType;
        string[] names = TypeCache.GetTypesDerivedFrom(baseType)
            .Where(type => !type.IsAbstract && type.GetConstructor(Type.EmptyTypes) != null)
            .Select(type => type.Name)
            .OrderBy(name => name)
            .Prepend(NONE)
            .ToArray();

        string current = string.IsNullOrEmpty(property.stringValue) ? NONE : property.stringValue;
        if (!names.Contains(current)) names = names.Append(current).ToArray();

        EditorGUI.BeginProperty(position, label, property);
        int selected = EditorGUI.Popup(position, label.text, Array.IndexOf(names, current), names);
        property.stringValue = names[selected] == NONE ? "" : names[selected];
        EditorGUI.EndProperty();
    }
}
