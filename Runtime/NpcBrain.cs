using System;
using UnityEngine;

namespace ForgeNPC
{
    [CreateAssetMenu(fileName = "NpcBrain", menuName = "ForgeNPC/NPC Brain")]
    public class NpcBrain : ScriptableObject
    {
        public string startingState = "";
        public BrainState[] states = Array.Empty<BrainState>();

        public BrainState FindState(string stateName)
        {
            if (states == null || string.IsNullOrEmpty(stateName))
                return null;

            for (int i = 0; i < states.Length; i++)
            {
                BrainState state = states[i];
                if (state != null && state.stateName == stateName)
                    return state;
            }

            return null;
        }

        /// <summary>Everything this route expects on the NPC: places, sensors, and components.</summary>
        public void CollectNeeds(BrainNeeds needs)
        {
            if (states == null)
                return;

            for (int i = 0; i < states.Length; i++)
            {
                BrainState state = states[i];
                if (state == null)
                    continue;

                if (state.steps != null)
                {
                    for (int s = 0; s < state.steps.Length; s++)
                    {
                        if (state.steps[s] != null)
                            state.steps[s].CollectNeeds(needs);
                    }
                }

                if (state.checks == null)
                    continue;

                for (int t = 0; t < state.checks.Length; t++)
                {
                    if (state.checks[t] != null)
                        state.checks[t].CollectNeeds(needs);
                }
            }
        }
    }
}
