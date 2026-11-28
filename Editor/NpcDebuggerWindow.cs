using UnityEditor;
using UnityEngine;

namespace ForgeNPC
{
    /// <summary>Shows, for the selected NPC, what it is doing and why it did or did not switch state.</summary>
    public class NpcDebuggerWindow : EditorWindow
    {
        static readonly Color TrueColor = new Color(0.45f, 0.9f, 0.5f);

        Vector2 _scroll;

        [MenuItem("ForgeNPC/Debugger")]
        public static void Open()
        {
            GetWindow<NpcDebuggerWindow>("ForgeNPC");
        }

        void OnEnable()
        {
            minSize = new Vector2(260f, 140f);
            EditorApplication.update += OnEditorUpdate;
            Selection.selectionChanged += Repaint;
        }

        void OnDisable()
        {
            EditorApplication.update -= OnEditorUpdate;
            Selection.selectionChanged -= Repaint;
        }

        void OnEditorUpdate()
        {
            if (Application.isPlaying)
                Repaint();
        }

        void OnGUI()
        {
            _scroll = EditorGUILayout.BeginScrollView(_scroll);

            NpcAgent agent = Selection.activeGameObject != null
                ? Selection.activeGameObject.GetComponentInParent<NpcAgent>()
                : null;
            if (agent == null)
            {
                EditorGUILayout.HelpBox("Select an NPC to see what it is doing.", MessageType.Info);
                EditorGUILayout.EndScrollView();
                return;
            }

            EditorGUILayout.LabelField(agent.name, EditorStyles.boldLabel);
            if (!Application.isPlaying)
            {
                Paragraph("Press Play. This window then shows the current state, each reaction and whether it is true, and what every sense has noticed.");
                EditorGUILayout.EndScrollView();
                return;
            }

            DrawState(agent);
            DrawReactions(agent);
            DrawSenses(agent);
            DrawBody(agent);
            EditorGUILayout.EndScrollView();
        }

        static void Paragraph(string text)
        {
            if (string.IsNullOrEmpty(text))
                return;

            GUIStyle style = EditorStyles.wordWrappedLabel;
            float width = Mathf.Max(40f, EditorGUIUtility.currentViewWidth - 28f);
            float height = style.CalcHeight(new GUIContent(text), width);
            EditorGUILayout.LabelField(new GUIContent(text), style, GUILayout.Height(height));
        }

        static void Block(string heading, string text)
        {
            EditorGUILayout.LabelField(heading, EditorStyles.boldLabel);
            Paragraph(text);
        }

        static void DrawState(NpcAgent agent)
        {
            BrainState state = agent.CurrentState;
            if (state == null)
            {
                EditorGUILayout.HelpBox(agent.status, MessageType.Warning);
                return;
            }

            EditorGUILayout.LabelField("State", EditorStyles.boldLabel);
            Paragraph(state.stateName + "   (" + agent.TimeInState.ToString("0.0") + " s)");

            int count = state.steps != null ? state.steps.Length : 0;
            if (count == 0)
            {
                Block("Step", "This state has no steps. It only waits for a reaction.");
            }
            else
            {
                int index = Mathf.Clamp(agent.stepIndex, 0, count - 1);
                BrainStep step = state.steps[index];
                Block("Step", (index + 1) + " of " + count + ":  " + (step != null ? step.Title : "empty"));
            }

            Block("Status", agent.status);
            if (!string.IsNullOrEmpty(agent.LastSwitch))
                Block("Last switch", agent.LastSwitch);
        }

        static void DrawReactions(NpcAgent agent)
        {
            BrainState state = agent.CurrentState;
            if (state == null)
                return;

            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Reactions in this state", EditorStyles.boldLabel);
            if (state.checks == null || state.checks.Length == 0)
            {
                Paragraph("None. The NPC stays in this state.");
                return;
            }

            Color normal = GUI.contentColor;
            float time = agent.TimeInState;
            for (int i = 0; i < state.checks.Length; i++)
            {
                BrainCheck check = state.checks[i];
                if (check == null)
                    continue;

                string toState = state.checkTargets != null && i < state.checkTargets.Length ? state.checkTargets[i] : "";
                bool isTrue = check.Evaluate(agent, time);
                GUI.contentColor = isTrue ? TrueColor : normal;
                Paragraph((isTrue ? "TRUE. " : "Not yet. ") + "When " + check.Describe() + ", switch to " + toState);
            }

            GUI.contentColor = normal;
        }

        static void DrawSenses(NpcAgent agent)
        {
            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Senses", EditorStyles.boldLabel);
            NpcSensor[] sensors = agent.GetComponentsInChildren<NpcSensor>(true);
            if (sensors.Length == 0)
            {
                Paragraph("This NPC has no senses.");
                return;
            }

            Color normal = GUI.contentColor;
            for (int i = 0; i < sensors.Length; i++)
            {
                NpcSensor sensor = sensors[i];
                if (sensor == null)
                    continue;

                string detail;
                if (sensor.HasTarget)
                {
                    float distance = Vector3.Distance(agent.transform.position, sensor.TargetPosition);
                    string who = sensor.Target != null ? sensor.Target.name : "a spot";
                    detail = "has " + who + ", " + distance.ToString("0.0") + " m away";
                }
                else if (sensor.LostTarget)
                {
                    detail = "lost it. Still remembers the spot.";
                }
                else
                {
                    detail = "nothing noticed yet";
                }

                GUI.contentColor = sensor.HasTarget ? TrueColor : normal;
                Block(string.IsNullOrEmpty(sensor.sensorName) ? sensor.GetType().Name : sensor.sensorName, detail);
            }

            GUI.contentColor = normal;
        }

        static void DrawBody(NpcAgent agent)
        {
            Health health = agent.GetComponent<Health>();
            if (health == null)
                return;

            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Body", EditorStyles.boldLabel);
            Rect bar = EditorGUILayout.GetControlRect(false, 18f);
            EditorGUI.ProgressBar(bar, health.Fraction, "Health " + Mathf.RoundToInt(health.Current) + " / " + Mathf.RoundToInt(health.max));
        }
    }
}
