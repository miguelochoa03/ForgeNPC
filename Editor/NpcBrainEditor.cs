using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace ForgeNPC
{
    [CustomEditor(typeof(NpcBrain))]
    public class NpcBrainEditor : Editor
    {
        int _usersInLoadedScenes = -1;

        public override void OnInspectorGUI()
        {
            NpcBrain brain = (NpcBrain)target;
            using (new EditorGUI.DisabledScope(true))
            {
                EditorGUILayout.ObjectField("Script", MonoScript.FromScriptableObject(brain), typeof(MonoScript), false);
            }

            EditorGUILayout.HelpBox("One route for many NPCs. Each NPC keeps its own places and senses.", MessageType.None);
            if (GUILayout.Button("Select NPCs using this route"))
                _usersInLoadedScenes = SelectUsers(brain);
            if (_usersInLoadedScenes >= 0)
                EditorGUILayout.LabelField(_usersInLoadedScenes + " in loaded scenes", EditorStyles.miniLabel);

            BrainRouteGUI.Draw(brain);
        }

        static int SelectUsers(NpcBrain brain)
        {
            NpcAgent[] agents = Object.FindObjectsByType<NpcAgent>(FindObjectsInactive.Include);
            List<Object> matches = new List<Object>();
            for (int i = 0; i < agents.Length; i++)
            {
                if (agents[i] != null && agents[i].brain == brain)
                    matches.Add(agents[i].gameObject);
            }

            Selection.objects = matches.ToArray();
            return matches.Count;
        }
    }
}
