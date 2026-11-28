using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace ForgeNPC
{
    [CustomPropertyDrawer(typeof(PlaceNameAttribute))]
    class PlaceNameDrawer : PropertyDrawer
    {
        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            NamePicker.Draw(position, property, label, true);
        }
    }

    [CustomPropertyDrawer(typeof(SensorNameAttribute))]
    class SensorNameDrawer : PropertyDrawer
    {
        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            NamePicker.Draw(position, property, label, false);
        }
    }

    /// <summary>A text field with a "Pick" menu of the names that already exist, so names are not retyped.</summary>
    static class NamePicker
    {
        static readonly GUIContent PickLabel = new GUIContent("Pick");
        static readonly BrainNeeds Needs = new BrainNeeds();
        static readonly List<string> Options = new List<string>();

        public static void Draw(Rect position, SerializedProperty property, GUIContent label, bool places)
        {
            if (property.propertyType != SerializedPropertyType.String)
            {
                EditorGUI.LabelField(position, label.text, "Use this attribute on a string field.");
                return;
            }

            Collect(property, places);
            bool hasOptions = Options.Count > 0;
            Rect field = position;
            if (hasOptions)
                field.width -= 54f;

            EditorGUI.BeginProperty(position, label, property);
            EditorGUI.BeginChangeCheck();
            string value = EditorGUI.TextField(field, label, property.stringValue);
            if (EditorGUI.EndChangeCheck())
                property.stringValue = value;
            EditorGUI.EndProperty();

            if (!hasOptions)
                return;

            Rect button = new Rect(field.xMax + 4f, position.y, 50f, position.height);
            if (!EditorGUI.DropdownButton(button, PickLabel, FocusType.Passive))
                return;

            Object target = property.serializedObject.targetObject;
            string path = property.propertyPath;
            string current = property.stringValue;
            GenericMenu menu = new GenericMenu();
            for (int i = 0; i < Options.Count; i++)
            {
                string option = Options[i];
                menu.AddItem(new GUIContent(option), option == current, () => Assign(target, path, option));
            }

            menu.DropDown(button);
        }

        static void Assign(Object target, string path, string value)
        {
            if (target == null)
                return;

            using SerializedObject so = new SerializedObject(target);
            SerializedProperty property = so.FindProperty(path);
            if (property == null)
                return;

            property.stringValue = value;
            so.ApplyModifiedProperties();
        }

        static void Collect(SerializedProperty property, bool places)
        {
            Options.Clear();

            NpcAgent agent = BrainRouteGUI.ContextAgent;
            if (agent != null)
            {
                if (places)
                {
                    if (agent.points != null)
                    {
                        for (int i = 0; i < agent.points.Length; i++)
                        {
                            if (agent.points[i] != null)
                                Add(agent.points[i].name);
                        }
                    }
                }
                else
                {
                    NpcSensor[] sensors = agent.GetComponentsInChildren<NpcSensor>(true);
                    for (int i = 0; i < sensors.Length; i++)
                        Add(sensors[i].sensorName);
                }
            }

            NpcBrain brain = property.serializedObject.targetObject as NpcBrain;
            if (brain == null)
                return;

            Needs.Clear();
            brain.CollectNeeds(Needs);
            List<string> used = places ? Needs.places : Needs.sensors;
            for (int i = 0; i < used.Count; i++)
                Add(used[i]);
        }

        static void Add(string name)
        {
            if (!string.IsNullOrEmpty(name) && !Options.Contains(name))
                Options.Add(name);
        }
    }
}
