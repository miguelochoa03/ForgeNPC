using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.UIElements;

namespace ForgeNPC
{
    public class RouteGraphWindow : EditorWindow
    {
        RouteGraphView _graph;
        Label _empty;

        [MenuItem("ForgeNPC/Route Graph")]
        public static void Open()
        {
            GetWindow<RouteGraphWindow>("Route Graph");
        }

        void OnEnable()
        {
            var toolbar = new UnityEditor.UIElements.Toolbar();
            toolbar.Add(new Button(AddState) { text = "Add state" });
            toolbar.Add(new Button(Frame) { text = "Frame" });
            rootVisualElement.Add(toolbar);

            _graph = new RouteGraphView();
            _graph.style.flexGrow = 1;
            rootVisualElement.Add(_graph);

            _empty = new Label("Select an NPC or a route. Each action and condition is a node. Done wires set the order. A condition's True wire is the transition. Data ports move values between blocks. Settings stay on the block.");
            _empty.style.unityTextAlign = TextAnchor.MiddleCenter;
            _empty.style.whiteSpace = WhiteSpace.Normal;
            _empty.style.paddingTop = 24;
            _empty.style.paddingLeft = 16;
            _empty.style.paddingRight = 16;
            rootVisualElement.Add(_empty);

            Selection.selectionChanged += LoadFromSelection;
            LoadFromSelection();
        }

        void OnDisable()
        {
            Selection.selectionChanged -= LoadFromSelection;
        }

        void LoadFromSelection()
        {
            NpcBrain brain = null;
            if (Selection.activeObject is NpcBrain selected)
                brain = selected;
            else if (Selection.activeGameObject != null)
            {
                NpcAgent agent = Selection.activeGameObject.GetComponentInParent<NpcAgent>();
                if (agent != null)
                    brain = agent.brain;
            }

            bool has = brain != null;
            _graph.style.display = has ? DisplayStyle.Flex : DisplayStyle.None;
            _empty.style.display = has ? DisplayStyle.None : DisplayStyle.Flex;
            if (has)
                _graph.Load(brain);
        }

        void AddState()
        {
            if (_graph.Brain == null)
                return;

            BrainRouteGUI.AddState(_graph.Brain);
            _graph.Load(_graph.Brain);
        }

        void Frame()
        {
            _graph.FrameAll();
        }
    }

    public class RouteGraphView : GraphView
    {
        public NpcBrain Brain { get; private set; }

        public RouteGraphView()
        {
            Insert(0, new GridBackground());
            this.AddManipulator(new ContentZoomer());
            this.AddManipulator(new ContentDragger());
            this.AddManipulator(new SelectionDragger());
            this.AddManipulator(new RectangleSelector());
            graphViewChanged = OnChange;
        }

        public void Load(NpcBrain brain)
        {
            Brain = brain;
            DeleteElements(graphElements.ToList());
            if (brain == null || brain.states == null)
                return;

            var steps = new Dictionary<string, BlockNode>();
            for (int s = 0; s < brain.states.Length; s++)
            {
                BrainState state = brain.states[s];
                if (state == null)
                    continue;

                if (state.steps != null)
                {
                    for (int i = 0; i < state.steps.Length; i++)
                    {
                        var node = new BlockNode(state, i, true);
                        node.SetPosition(new Rect(StepPosition(state, i, s), new Vector2(220f, 140f)));
                        AddElement(node);
                        steps[state.stateName + "#" + i] = node;
                    }
                }

                if (state.checks == null)
                    continue;

                for (int i = 0; i < state.checks.Length; i++)
                {
                    var node = new BlockNode(state, i, false);
                    node.SetPosition(new Rect(CheckPosition(state, i, s), new Vector2(200f, 80f)));
                    AddElement(node);

                    int entry = state.checkEntry != null && i < state.checkEntry.Length ? state.checkEntry[i] : 0;
                    string targetName = state.checkTargets != null && i < state.checkTargets.Length ? state.checkTargets[i] : "";
                    if (string.IsNullOrEmpty(targetName))
                        continue;
                    if (!steps.TryGetValue(targetName + "#" + entry, out BlockNode target))
                        continue;

                    Edge edge = node.FlowOut.ConnectTo(target.FlowIn);
                    AddElement(edge);
                }
            }

            foreach (BlockNode node in steps.Values)
            {
                BrainState state = node.State;
                if (state.flow == null)
                    continue;

                for (int i = 0; i < state.flow.Length; i++)
                {
                    FlowLink link = state.flow[i];
                    if (!steps.TryGetValue(state.stateName + "#" + link.fromStep, out BlockNode from))
                        continue;
                    if (!steps.TryGetValue(state.stateName + "#" + link.toStep, out BlockNode to))
                        continue;

                    Edge edge = from.FlowOut.ConnectTo(to.FlowIn);
                    AddElement(edge);
                }
            }
        }

        static Vector2 StepPosition(BrainState state, int index, int column)
        {
            if (state.stepPositions != null && index < state.stepPositions.Length && state.stepPositions[index] != Vector2.zero)
                return state.stepPositions[index];
            return new Vector2(80f + column * 320f, 40f + index * 180f);
        }

        static Vector2 CheckPosition(BrainState state, int index, int column)
        {
            if (state.checkPositions != null && index < state.checkPositions.Length && state.checkPositions[index] != Vector2.zero)
                return state.checkPositions[index];
            return new Vector2(80f + column * 320f - 240f, 40f + index * 120f);
        }

        public override List<Port> GetCompatiblePorts(Port startPort, NodeAdapter nodeAdapter)
        {
            var result = new List<Port>();
            foreach (Port port in ports.ToList())
            {
                if (port == startPort || port.node == startPort.node)
                    continue;
                if (port.direction == startPort.direction || port.portType != startPort.portType)
                    continue;
                result.Add(port);
            }

            return result;
        }

        GraphViewChange OnChange(GraphViewChange change)
        {
            if (change.movedElements != null)
            {
                foreach (GraphElement element in change.movedElements)
                {
                    if (element is BlockNode node)
                        node.SavePosition();
                }
            }

            if (change.edgesToCreate != null)
            {
                foreach (Edge edge in change.edgesToCreate)
                {
                    if (edge.output?.node is BlockNode from && edge.input?.node is BlockNode to)
                        from.Connect(to);
                }
            }

            if (change.elementsToRemove != null)
            {
                for (int i = change.elementsToRemove.Count - 1; i >= 0; i--)
                {
                    GraphElement element = change.elementsToRemove[i];
                    if (element is BlockNode)
                    {
                        change.elementsToRemove.RemoveAt(i);
                        continue;
                    }

                    if (element is Edge edge && edge.output?.node is BlockNode from && edge.input?.node is BlockNode to)
                        from.Disconnect(to);
                }
            }

            return change;
        }
    }

    public class BlockNode : Node
    {
        public BrainState State { get; }
        public int Index { get; }
        public bool IsAction { get; }
        public Port FlowIn { get; }
        public Port FlowOut { get; }

        public BlockNode(BrainState state, int index, bool action)
        {
            State = state;
            Index = index;
            IsAction = action;

            object block = action
                ? (state.steps != null && index < state.steps.Length ? state.steps[index] : null)
                : (state.checks != null && index < state.checks.Length ? state.checks[index] : null);

            string titleText = action
                ? (block is BrainStep step ? step.Title : "Action")
                : (block is BrainCheck check ? check.Title : "Condition");
            title = state.stateName + "  " + titleText;

            if (action)
            {
                FlowIn = InstantiatePort(Orientation.Horizontal, Direction.Input, Port.Capacity.Multi, typeof(FlowSignal));
                FlowIn.portName = "In";
                inputContainer.Add(FlowIn);

                FlowOut = InstantiatePort(Orientation.Horizontal, Direction.Output, Port.Capacity.Single, typeof(FlowSignal));
                FlowOut.portName = "Done";
                outputContainer.Add(FlowOut);
            }
            else
            {
                FlowOut = InstantiatePort(Orientation.Horizontal, Direction.Output, Port.Capacity.Single, typeof(FlowSignal));
                FlowOut.portName = "True";
                outputContainer.Add(FlowOut);
            }

            BlockPort[] ports = BlockPorts.Of(block);
            for (int i = 0; i < ports.Length; i++)
            {
                Port port = InstantiatePort(
                    Orientation.Horizontal,
                    ports[i].isInput ? Direction.Input : Direction.Output,
                    ports[i].isInput ? Port.Capacity.Single : Port.Capacity.Multi,
                    ports[i].type);
                port.portName = ports[i].name;
                if (ports[i].isInput)
                    inputContainer.Add(port);
                else
                    outputContainer.Add(port);
            }

            RefreshExpandedState();
            RefreshPorts();
        }

        public void SavePosition()
        {
            if (State == null)
                return;

            Vector2 position = GetPosition().position;
            if (IsAction)
                WritePosition("stepPositions", position);
            else
                WritePosition("checkPositions", position);
        }

        public void Connect(BlockNode to)
        {
            if (State == null || to == null || to.State == null)
                return;

            if (IsAction && to.IsAction && State == to.State)
            {
                AddFlow(to.Index);
                return;
            }

            if (!IsAction && to.IsAction)
                WriteBranch(to);
        }

        public void Disconnect(BlockNode to)
        {
            if (State == null || to == null)
                return;

            if (IsAction && to.IsAction)
                RemoveFlow(to.Index);
            else if (!IsAction)
                WriteBranch(null);
        }

        void AddFlow(int toStep)
        {
            using SerializedObject so = new SerializedObject(State);
            SerializedProperty flow = so.FindProperty("flow");
            for (int i = 0; i < flow.arraySize; i++)
            {
                if (flow.GetArrayElementAtIndex(i).FindPropertyRelative("fromStep").intValue == Index)
                {
                    flow.GetArrayElementAtIndex(i).FindPropertyRelative("toStep").intValue = toStep;
                    so.ApplyModifiedProperties();
                    return;
                }
            }

            int added = flow.arraySize;
            flow.arraySize = added + 1;
            SerializedProperty link = flow.GetArrayElementAtIndex(added);
            link.FindPropertyRelative("fromStep").intValue = Index;
            link.FindPropertyRelative("toStep").intValue = toStep;
            so.ApplyModifiedProperties();
        }

        void RemoveFlow(int toStep)
        {
            using SerializedObject so = new SerializedObject(State);
            SerializedProperty flow = so.FindProperty("flow");
            for (int i = flow.arraySize - 1; i >= 0; i--)
            {
                SerializedProperty link = flow.GetArrayElementAtIndex(i);
                if (link.FindPropertyRelative("fromStep").intValue == Index
                    && link.FindPropertyRelative("toStep").intValue == toStep)
                    flow.DeleteArrayElementAtIndex(i);
            }

            so.ApplyModifiedProperties();
        }

        void WriteBranch(BlockNode to)
        {
            using SerializedObject so = new SerializedObject(State);
            SerializedProperty targets = so.FindProperty("checkTargets");
            SerializedProperty entries = so.FindProperty("checkEntry");
            while (targets.arraySize <= Index)
                targets.arraySize++;
            while (entries.arraySize <= Index)
                entries.arraySize++;
            targets.GetArrayElementAtIndex(Index).stringValue = to != null ? to.State.stateName : "";
            entries.GetArrayElementAtIndex(Index).intValue = to != null ? to.Index : 0;
            so.ApplyModifiedProperties();
        }

        void WritePosition(string property, Vector2 position)
        {
            using SerializedObject so = new SerializedObject(State);
            SerializedProperty positions = so.FindProperty(property);
            while (positions.arraySize <= Index)
                positions.arraySize++;
            positions.GetArrayElementAtIndex(Index).vector2Value = position;
            so.ApplyModifiedProperties();
        }
    }

    public class FlowSignal
    {
    }
}
