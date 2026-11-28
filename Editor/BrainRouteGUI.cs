using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace ForgeNPC
{
    /// <summary>Draws a route: its states, the steps in each state, and the reactions that switch state.</summary>
    static class BrainRouteGUI
    {
        /// <summary>The NPC whose inspector is drawing the route, so name pickers can offer its places and sensors.</summary>
        public static NpcAgent ContextAgent { get; private set; }

        public static void Draw(NpcBrain brain, NpcAgent agent = null)
        {
            NpcAgent previous = ContextAgent;
            ContextAgent = agent;
            try
            {
                using SerializedObject so = new SerializedObject(brain);
                so.Update();

                SerializedProperty states = so.FindProperty("states");
                SerializedProperty startingState = so.FindProperty("startingState");
                DrawStartingState(states, startingState);
                DrawStates(brain, states, startingState);

                if (GUILayout.Button("Add state"))
                    AddState(brain, states, startingState);

                so.ApplyModifiedProperties();
            }
            finally
            {
                ContextAgent = previous;
            }
        }

        static void DrawStartingState(SerializedProperty states, SerializedProperty startingState)
        {
            if (states.arraySize == 0)
            {
                EditorGUILayout.HelpBox("Add a state. A state is one activity, such as Patrol.", MessageType.Info);
                return;
            }

            string[] names = StateNames(states);
            int selected = Array.IndexOf(names, startingState.stringValue);
            int next = EditorGUILayout.Popup("Starts in", selected, names);
            if (next >= 0 && next != selected)
                startingState.stringValue = names[next];
            if (selected < 0)
                EditorGUILayout.HelpBox("Choose which state the NPC starts in.", MessageType.Warning);

            HashSet<string> seen = new HashSet<string>();
            for (int i = 0; i < names.Length; i++)
            {
                if (seen.Add(names[i]))
                    continue;

                EditorGUILayout.HelpBox("Two states are named " + names[i] + ". Only the first one is used.", MessageType.Warning);
                break;
            }
        }

        static void DrawStates(NpcBrain brain, SerializedProperty states, SerializedProperty startingState)
        {
            int removeState = -1;
            for (int i = 0; i < states.arraySize; i++)
            {
                BrainState state = states.GetArrayElementAtIndex(i).objectReferenceValue as BrainState;
                if (state == null)
                    continue;

                EditorGUILayout.BeginVertical(EditorStyles.helpBox);
                using (SerializedObject stateObject = new SerializedObject(state))
                {
                    stateObject.Update();
                    SerializedProperty stateName = stateObject.FindProperty("stateName");
                    EditorGUILayout.BeginHorizontal();
                    EditorGUI.BeginChangeCheck();
                    string renamed = EditorGUILayout.DelayedTextField("State", stateName.stringValue);
                    if (EditorGUI.EndChangeCheck() && renamed != stateName.stringValue)
                        RenameState(brain, startingState, stateName, renamed);
                    if (GUILayout.Button("Remove", GUILayout.Width(70)))
                        removeState = i;
                    EditorGUILayout.EndHorizontal();

                    EditorGUILayout.PropertyField(stateObject.FindProperty("repeatSteps"), new GUIContent("Repeat steps"));
                    DrawSteps(stateObject.FindProperty("steps"));

                    EditorGUILayout.Space(4f);
                    EditorGUILayout.LabelField("Reactions, checked all the time. The first true one switches state.", EditorStyles.miniBoldLabel);
                    DrawTransitions(stateObject, StateNames(states));
                    stateObject.ApplyModifiedProperties();
                }

                EditorGUILayout.EndVertical();
            }

            if (removeState < 0)
                return;

            BrainState removed = states.GetArrayElementAtIndex(removeState).objectReferenceValue as BrainState;
            states.DeleteArrayElementAtIndex(removeState);
            if (states.arraySize > removeState && states.GetArrayElementAtIndex(removeState).objectReferenceValue == null)
                states.DeleteArrayElementAtIndex(removeState);
            states.serializedObject.ApplyModifiedProperties();
            if (removed != null)
                Undo.DestroyObjectImmediate(removed);
            GUIUtility.ExitGUI();
        }

        // Reactions point at states by name, so a rename has to follow through.
        static void RenameState(NpcBrain brain, SerializedProperty startingState, SerializedProperty stateName, string renamed)
        {
            string old = stateName.stringValue;
            stateName.stringValue = renamed;
            if (startingState.stringValue == old)
                startingState.stringValue = renamed;

            if (brain.states == null)
                return;

            for (int i = 0; i < brain.states.Length; i++)
            {
                BrainState state = brain.states[i];
                if (state == null || state.checkTargets == null)
                    continue;

                for (int t = 0; t < state.checkTargets.Length; t++)
                {
                    if (state.checkTargets[t] == old)
                        state.checkTargets[t] = renamed;
                }

                EditorUtility.SetDirty(state);
            }
        }

        static void DrawSteps(SerializedProperty steps)
        {
            int remove = -1;
            int moveFrom = -1;
            int moveTo = -1;
            for (int s = 0; s < steps.arraySize; s++)
            {
                SerializedProperty step = steps.GetArrayElementAtIndex(s);
                BrainStep value = step.managedReferenceValue as BrainStep;

                EditorGUILayout.BeginVertical(EditorStyles.helpBox);
                EditorGUILayout.BeginHorizontal();
                EditorGUILayout.LabelField((s + 1) + "   " + (value != null ? value.Title : "Empty step"), EditorStyles.boldLabel);
                DrawRowButtons(s, steps.arraySize, ref moveFrom, ref moveTo, ref remove);
                EditorGUILayout.EndHorizontal();
                if (value != null)
                    DrawFields(step);
                EditorGUILayout.EndVertical();
            }

            if (ApplyRowButtons(steps, moveFrom, moveTo, remove))
                GUIUtility.ExitGUI();

            if (GUILayout.Button(IsChooserOpen(steps) ? "Close" : "Add step"))
                ToggleChooser(steps.serializedObject.targetObject, steps.propertyPath);
            DrawChooser(steps, BrainCatalog.Steps, false);
        }

        static void DrawTransitions(SerializedObject stateObject, string[] stateNames)
        {
            SerializedProperty checks = stateObject.FindProperty("checks");
            SerializedProperty targets = stateObject.FindProperty("checkTargets");
            int count = Mathf.Min(checks.arraySize, targets.arraySize);
            int remove = -1;
            for (int i = 0; i < count; i++)
            {
                SerializedProperty check = checks.GetArrayElementAtIndex(i);
                SerializedProperty toState = targets.GetArrayElementAtIndex(i);
                BrainCheck value = check.managedReferenceValue as BrainCheck;

                EditorGUILayout.BeginVertical(EditorStyles.helpBox);
                EditorGUILayout.BeginHorizontal();
                EditorGUILayout.LabelField("When:  " + (value != null ? value.Title : "nothing chosen"), EditorStyles.boldLabel);
                if (GUILayout.Button("Remove", GUILayout.Width(70)))
                    remove = i;
                EditorGUILayout.EndHorizontal();
                if (value != null)
                    DrawFields(check);

                int selected = Array.IndexOf(stateNames, toState.stringValue);
                int next = EditorGUILayout.Popup("Switch to", selected, stateNames);
                if (next >= 0 && next != selected)
                    toState.stringValue = stateNames[next];
                if (selected < 0 && !string.IsNullOrEmpty(toState.stringValue))
                    EditorGUILayout.HelpBox("There is no state named \"" + toState.stringValue + "\". Choose one.", MessageType.Warning);
                EditorGUILayout.EndVertical();
            }

            if (remove >= 0)
            {
                checks.DeleteArrayElementAtIndex(remove);
                targets.DeleteArrayElementAtIndex(remove);
                stateObject.ApplyModifiedProperties();
                GUIUtility.ExitGUI();
            }

            if (GUILayout.Button(_openTarget == checks.serializedObject.targetObject && _openPath == checks.propertyPath ? "Close" : "Add reaction"))
                ToggleChooser(checks.serializedObject.targetObject, checks.propertyPath);
            DrawChooser(checks, BrainCatalog.Checks, true);
        }

        static void DrawRowButtons(int index, int count, ref int moveFrom, ref int moveTo, ref int remove)
        {
            using (new EditorGUI.DisabledScope(index == 0))
            {
                if (GUILayout.Button("Up", GUILayout.Width(36)))
                {
                    moveFrom = index;
                    moveTo = index - 1;
                }
            }

            using (new EditorGUI.DisabledScope(index == count - 1))
            {
                if (GUILayout.Button("Down", GUILayout.Width(48)))
                {
                    moveFrom = index;
                    moveTo = index + 1;
                }
            }

            if (GUILayout.Button("Remove", GUILayout.Width(70)))
                remove = index;
        }

        static bool ApplyRowButtons(SerializedProperty array, int moveFrom, int moveTo, int remove)
        {
            if (moveFrom >= 0)
                array.MoveArrayElement(moveFrom, moveTo);
            else if (remove >= 0)
                array.DeleteArrayElementAtIndex(remove);
            else
                return false;

            array.serializedObject.ApplyModifiedProperties();
            return true;
        }

        // Draws whatever serialized fields the step or check has, so a user-written class needs no editor code.
        // Convention: when a field named "aim" exists, only the matching one of placeName and sensorName shows.
        static void DrawFields(SerializedProperty managed)
        {
            SerializedProperty aim = managed.FindPropertyRelative("aim");
            bool hasAim = aim != null && aim.propertyType == SerializedPropertyType.Enum;

            SerializedProperty field = managed.Copy();
            SerializedProperty end = managed.GetEndProperty();
            if (!field.NextVisible(true))
                return;

            while (!SerializedProperty.EqualContents(field, end))
            {
                bool show = true;
                if (hasAim && field.name == "placeName")
                    show = aim.enumValueIndex == (int)StepAim.Place;
                else if (hasAim && field.name == "sensorName")
                    show = aim.enumValueIndex == (int)StepAim.Sensor;

                if (show)
                    EditorGUILayout.PropertyField(field, true);

                if (!field.NextVisible(false))
                    break;
            }
        }

        static Object _openTarget;
        static string _openPath;
        static Vector2 _chooserScroll;

        static bool IsChooserOpen(SerializedProperty array)
        {
            return _openTarget == array.serializedObject.targetObject && _openPath == array.propertyPath;
        }

        static void ToggleChooser(Object target, string path)
        {
            if (_openTarget == target && _openPath == path)
            {
                _openTarget = null;
                _openPath = null;
            }
            else
            {
                _openTarget = target;
                _openPath = path;
            }

            _chooserScroll = Vector2.zero;
        }

        static void DrawChooser(SerializedProperty array, BrainCatalog.Entry[] entries, bool reaction)
        {
            if (!IsChooserOpen(array) || entries == null)
                return;

            EditorGUILayout.BeginVertical(EditorStyles.helpBox);
            EditorGUILayout.LabelField(reaction ? "Choose a reaction" : "Choose a step", EditorStyles.boldLabel);
            _chooserScroll = EditorGUILayout.BeginScrollView(_chooserScroll, GUILayout.MaxHeight(260f));
            for (int i = 0; i < entries.Length; i++)
            {
                EditorGUILayout.LabelField(entries[i].label, EditorStyles.boldLabel);
                DrawWrapped(string.IsNullOrEmpty(entries[i].explain) ? "No description for this choice." : entries[i].explain);
                if (GUILayout.Button("Add " + entries[i].label))
                {
                    Append(array.serializedObject.targetObject, array.propertyPath, entries[i].type, reaction);
                    _openTarget = null;
                    _openPath = null;
                    GUIUtility.ExitGUI();
                }

                EditorGUILayout.Space(4f);
            }

            EditorGUILayout.EndScrollView();
            EditorGUILayout.EndVertical();
        }

        static void DrawWrapped(string text)
        {
            GUIStyle style = EditorStyles.wordWrappedLabel;
            float width = Mathf.Max(40f, EditorGUIUtility.currentViewWidth - 48f);
            float height = style.CalcHeight(new GUIContent(text), width);
            EditorGUILayout.LabelField(new GUIContent(text), style, GUILayout.Height(height));
        }

        static void Append(Object target, string path, Type type, bool reaction)
        {
            if (target == null)
                return;

            using SerializedObject so = new SerializedObject(target);
            SerializedProperty array = so.FindProperty(path);
            if (array == null)
                return;

            int index = array.arraySize;
            array.arraySize = index + 1;
            SerializedProperty element = array.GetArrayElementAtIndex(index);
            element.managedReferenceValue = Activator.CreateInstance(type);
            if (reaction)
            {
                SerializedProperty targets = so.FindProperty("checkTargets");
                if (targets != null)
                {
                    targets.arraySize = index + 1;
                    targets.GetArrayElementAtIndex(index).stringValue = "";
                }
            }

            so.ApplyModifiedProperties();
            EditorUtility.SetDirty(target);
        }

        static string[] StateNames(SerializedProperty states)
        {
            string[] names = new string[states.arraySize];
            for (int i = 0; i < states.arraySize; i++)
            {
                BrainState state = states.GetArrayElementAtIndex(i).objectReferenceValue as BrainState;
                names[i] = state != null ? state.stateName : "";
            }

            return names;
        }

        public static void AddState(NpcBrain brain)
        {
            using SerializedObject so = new SerializedObject(brain);
            AddState(brain, so.FindProperty("states"), so.FindProperty("startingState"));
        }

        static void AddState(NpcBrain brain, SerializedProperty states, SerializedProperty startingState)
        {
            BrainState created = ScriptableObject.CreateInstance<BrainState>();
            created.stateName = "State " + (states.arraySize + 1);
            created.steps = Array.Empty<BrainStep>();
            created.checks = Array.Empty<BrainCheck>();
            created.checkTargets = Array.Empty<string>();
            created.name = created.stateName;
            AssetDatabase.AddObjectToAsset(created, brain);
            created.hideFlags = HideFlags.HideInHierarchy;

            int index = states.arraySize;
            states.arraySize = index + 1;
            states.GetArrayElementAtIndex(index).objectReferenceValue = created;
            if (string.IsNullOrEmpty(startingState.stringValue))
                startingState.stringValue = created.stateName;

            states.serializedObject.ApplyModifiedProperties();
            EditorUtility.SetDirty(brain);
            AssetDatabase.ImportAsset(AssetDatabase.GetAssetPath(brain));
        }
    }
}
