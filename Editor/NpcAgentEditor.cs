using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace ForgeNPC
{
    [CustomEditor(typeof(NpcAgent))]
    public class NpcAgentEditor : Editor
    {
        readonly BrainNeeds _needs = new BrainNeeds();
        bool _showUnused;

        public override void OnInspectorGUI()
        {
            NpcAgent agent = (NpcAgent)target;
            serializedObject.Update();

            DrawStatus(agent);

            EditorGUILayout.Space();
            SerializedProperty brainProperty = serializedObject.FindProperty("brain");
            EditorGUILayout.PropertyField(brainProperty, new GUIContent("Route"));

            NpcBrain brain = brainProperty.objectReferenceValue as NpcBrain;
            if (brain == null)
            {
                EditorGUILayout.HelpBox("Create a route with Create > ForgeNPC > NPC Brain, then assign it here. Add states, steps, and reactions on the route.", MessageType.Info);
                serializedObject.ApplyModifiedProperties();
                return;
            }

            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Shared route", EditorStyles.boldLabel);
            EditorGUILayout.LabelField(
                "Edits here change every NPC that uses this route. Places and senses below belong to this NPC only.",
                EditorStyles.wordWrappedMiniLabel);
            BrainRouteGUI.Draw(brain, agent);

            _needs.Clear();
            brain.CollectNeeds(_needs);
            DrawPlaces(agent);
            DrawNeeds(agent);
            serializedObject.ApplyModifiedProperties();
        }

        public void OnSceneGUI()
        {
            NpcAgent agent = (NpcAgent)target;
            if (Application.isPlaying && !string.IsNullOrEmpty(agent.CurrentStateName))
                Handles.Label(agent.transform.position + Vector3.up * 1.4f, agent.CurrentStateName);

            if (agent.points == null)
                return;

            for (int i = 0; i < agent.points.Length; i++)
            {
                NamedPoint point = agent.points[i];
                if (point != null && point.point != null)
                    Handles.Label(point.point.position + Vector3.up * 0.4f, point.name);
            }
        }

        static void DrawStatus(NpcAgent agent)
        {
            if (!Application.isPlaying)
                return;

            string text = string.IsNullOrEmpty(agent.status) ? "Running." : agent.status;
            bool problem = text.StartsWith("Missing") || text.StartsWith("No ") || text.StartsWith("Pick ");
            EditorGUILayout.HelpBox(text, problem ? MessageType.Warning : MessageType.Info);
        }

        void DrawPlaces(NpcAgent agent)
        {
            SerializedProperty points = serializedObject.FindProperty("points");
            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Places on this NPC", EditorStyles.boldLabel);
            if (_needs.places.Count == 0)
            {
                EditorGUILayout.LabelField("This route does not use any places.", EditorStyles.wordWrappedMiniLabel);
            }
            else
            {
                for (int i = 0; i < _needs.places.Count; i++)
                {
                    string slot = _needs.places[i];
                    Transform current = PointAt(points, slot);
                    EditorGUILayout.BeginHorizontal();
                    EditorGUI.BeginChangeCheck();
                    Transform next = (Transform)EditorGUILayout.ObjectField(slot, current, typeof(Transform), true);
                    if (EditorGUI.EndChangeCheck())
                        SetPoint(points, slot, next);
                    if (current == null && GUILayout.Button("Create", GUILayout.Width(70)))
                    {
                        Vector3 spot = agent.transform.position + new Vector3((i + 1) * 3f, 0f, 0f);
                        SetPoint(points, slot, NpcEditorUtil.Marker(agent, slot, spot));
                    }

                    EditorGUILayout.EndHorizontal();
                }
            }

            DrawUnused(points);

            using (new EditorGUI.DisabledScope(!HasPlace(points)))
            {
                if (GUILayout.Button("Copy places for a duplicate"))
                {
                    serializedObject.ApplyModifiedProperties();
                    CopyPlaces(agent);
                    GUIUtility.ExitGUI();
                }
            }

            EditorGUILayout.LabelField(
                "Duplicate the NPC to reuse the route. Use this button on the copy when it should walk to its own spots.",
                EditorStyles.wordWrappedMiniLabel);
        }

        void DrawNeeds(NpcAgent agent)
        {
            bool any = _needs.sensors.Count > 0 || _needs.signals.Count > 0 || _needs.health || _needs.speech || _needs.clock || _needs.awareness;
            if (!any)
                return;

            EditorGUILayout.Space();
            EditorGUILayout.LabelField("What this route needs", EditorStyles.boldLabel);

            NpcSensor[] sensors = agent.GetComponentsInChildren<NpcSensor>(true);
            bool usesSight = false;
            for (int i = 0; i < _needs.sensors.Count; i++)
            {
                string sensorName = _needs.sensors[i];
                NpcSensor sensor = FindSensor(sensors, sensorName);
                if (sensor is SightSensor)
                    usesSight = true;

                EditorGUILayout.BeginHorizontal();
                EditorGUILayout.LabelField("Sense: " + sensorName, sensor != null ? ObjectNames.NicifyVariableName(sensor.GetType().Name) : "missing");
                if (sensor == null && EditorGUILayout.DropdownButton(new GUIContent("Add"), FocusType.Keyboard, GUILayout.Width(70)))
                    ShowSensorMenu(agent, sensorName);
                EditorGUILayout.EndHorizontal();
            }

            if (_needs.health && NeedRow("Health", agent.GetComponent<Health>() != null))
                Undo.AddComponent<Health>(agent.gameObject);

            if (_needs.awareness && NeedRow("Awareness meter", agent.GetComponent<Awareness>() != null))
                Undo.AddComponent<Awareness>(agent.gameObject);

            if (_needs.speech && NeedRow("Speech bubble, to show what it says", agent.GetComponent<SpeechBubble>() != null))
                Undo.AddComponent<SpeechBubble>(agent.gameObject);

            if (_needs.clock && NeedRow("Day clock, one in the scene", Object.FindAnyObjectByType<DayClock>() != null))
                NpcEditorUtil.EnsureDayClock();

            if (_needs.signals.Count > 0)
            {
                string label = "Signal Receiver, for: " + string.Join(", ", _needs.signals);
                if (NeedRow(label, agent.GetComponentInChildren<SignalReceiver>(true) != null))
                    Undo.AddComponent<SignalReceiver>(agent.gameObject);
            }

            if (usesSight)
            {
                EditorGUILayout.LabelField(
                    "A Sight sensor notices objects that have an NPC Target component. Its shape is Sphere, Cone, Box, or Cylinder. Add NPC Target to whatever it should see.",
                    EditorStyles.wordWrappedMiniLabel);
            }
        }

        static bool NeedRow(string label, bool ready)
        {
            EditorGUILayout.BeginHorizontal();
            EditorGUILayout.LabelField(label, ready ? "ready" : "missing");
            bool clicked = !ready && GUILayout.Button("Add", GUILayout.Width(70));
            EditorGUILayout.EndHorizontal();
            return clicked;
        }

        static NpcSensor FindSensor(NpcSensor[] sensors, string sensorName)
        {
            for (int i = 0; i < sensors.Length; i++)
            {
                if (sensors[i] != null && sensors[i].sensorName == sensorName)
                    return sensors[i];
            }

            return null;
        }

        static void ShowSensorMenu(NpcAgent agent, string sensorName)
        {
            GenericMenu menu = new GenericMenu();
            BrainCatalog.Entry[] kinds = BrainCatalog.Sensors;
            for (int i = 0; i < kinds.Length; i++)
            {
                Type type = kinds[i].type;
                menu.AddItem(new GUIContent(kinds[i].label), false, () =>
                {
                    if (agent == null)
                        return;

                    NpcSensor sensor = (NpcSensor)Undo.AddComponent(agent.gameObject, type);
                    sensor.sensorName = sensorName;
                    agent.MarkSensorsDirty();
                    EditorUtility.SetDirty(sensor);
                });
            }

            menu.ShowAsContext();
        }

        void DrawUnused(SerializedProperty points)
        {
            int unused = 0;
            for (int i = 0; i < points.arraySize; i++)
            {
                if (!_needs.places.Contains(points.GetArrayElementAtIndex(i).FindPropertyRelative("name").stringValue))
                    unused++;
            }

            if (unused == 0)
                return;

            _showUnused = EditorGUILayout.Foldout(_showUnused, "Places this route does not use (" + unused + ")");
            if (!_showUnused)
                return;

            int remove = -1;
            for (int i = 0; i < points.arraySize; i++)
            {
                string slot = points.GetArrayElementAtIndex(i).FindPropertyRelative("name").stringValue;
                if (_needs.places.Contains(slot))
                    continue;

                EditorGUILayout.BeginHorizontal();
                EditorGUILayout.LabelField(string.IsNullOrEmpty(slot) ? "(no name)" : slot);
                if (GUILayout.Button("Remove", GUILayout.Width(70)))
                    remove = i;
                EditorGUILayout.EndHorizontal();
            }

            if (remove >= 0)
                points.DeleteArrayElementAtIndex(remove);
        }

        static Transform PointAt(SerializedProperty points, string slot)
        {
            int index = FindIndex(points, slot);
            if (index < 0)
                return null;

            return points.GetArrayElementAtIndex(index).FindPropertyRelative("point").objectReferenceValue as Transform;
        }

        static void SetPoint(SerializedProperty points, string slot, Transform value)
        {
            int index = FindIndex(points, slot);
            if (index < 0)
            {
                index = points.arraySize;
                points.arraySize = index + 1;
            }

            SerializedProperty element = points.GetArrayElementAtIndex(index);
            element.FindPropertyRelative("name").stringValue = slot;
            element.FindPropertyRelative("point").objectReferenceValue = value;
        }

        static int FindIndex(SerializedProperty points, string slot)
        {
            for (int i = 0; i < points.arraySize; i++)
            {
                if (points.GetArrayElementAtIndex(i).FindPropertyRelative("name").stringValue == slot)
                    return i;
            }

            return -1;
        }

        static bool HasPlace(SerializedProperty points)
        {
            for (int i = 0; i < points.arraySize; i++)
            {
                if (points.GetArrayElementAtIndex(i).FindPropertyRelative("point").objectReferenceValue != null)
                    return true;
            }

            return false;
        }

        // A duplicated NPC still points at the original's place objects. This gives it its own, shifted to the side.
        static void CopyPlaces(NpcAgent agent)
        {
            if (agent.points == null || agent.points.Length == 0)
                return;

            Undo.RecordObject(agent, "Copy NPC places");
            Vector3 shift = agent.transform.right * 1.5f;
            Dictionary<Transform, Transform> clones = new Dictionary<Transform, Transform>();
            NamedPoint[] copy = new NamedPoint[agent.points.Length];
            for (int i = 0; i < agent.points.Length; i++)
            {
                NamedPoint source = agent.points[i];
                copy[i] = new NamedPoint
                {
                    name = source != null ? source.name : "",
                    point = source != null ? source.point : null
                };
                if (source == null || source.point == null)
                    continue;

                if (!clones.TryGetValue(source.point, out Transform clone))
                {
                    GameObject cloneObject = Object.Instantiate(source.point.gameObject, source.point.parent);
                    cloneObject.name = source.point.name;
                    Undo.RegisterCreatedObjectUndo(cloneObject, "Copy NPC places");
                    cloneObject.transform.position = source.point.position + shift;
                    clone = cloneObject.transform;
                    clones.Add(source.point, clone);
                }

                copy[i].point = clone;
            }

            agent.points = copy;
            NpcEditorUtil.Touch(agent);
        }
    }
}
