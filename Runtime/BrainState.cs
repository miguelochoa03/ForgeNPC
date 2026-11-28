using System;
using UnityEngine;

namespace ForgeNPC
{
    /// <summary>
    /// One activity on a route. Stored as part of the route asset so its steps and reactions can be added in the inspector.
    /// </summary>
    public class BrainState : ScriptableObject
    {
        public string stateName = "";
        [Tooltip("Off: run the steps once, then wait. On: start again at the first step.")]
        public bool repeatSteps;
        [SerializeReference] public BrainStep[] steps = Array.Empty<BrainStep>();
        [SerializeReference] public BrainCheck[] checks = Array.Empty<BrainCheck>();
        public string[] checkTargets = Array.Empty<string>();
        public int[] checkEntry = Array.Empty<int>();
        public FlowLink[] flow = Array.Empty<FlowLink>();
        public DataLink[] data = Array.Empty<DataLink>();
        public Vector2[] stepPositions = Array.Empty<Vector2>();
        public Vector2[] checkPositions = Array.Empty<Vector2>();
        public Vector2 graphPosition;
    }
}
