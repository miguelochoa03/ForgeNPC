using System;
using UnityEngine;

namespace ForgeNPC
{
    /// <summary>
    /// Rolls once when this reaction is first asked in the current state visit.
    /// The roll lives on the NPC, so a shared route does not share the outcome.
    /// </summary>
    [Serializable]
    public class ChanceCheck : BrainCheck
    {
        [Range(0f, 100f)] public float percent = 50f;

        public override string Title => "Chance";
        public override string Explain => "Rolls once when the NPC enters this state. The result stays for that visit.";

        public override string Describe()
        {
            return percent + "% chance";
        }

        public override bool Evaluate(NpcAgent agent, float timeInState)
        {
            return agent.RollChance(GetHashCode(), percent);
        }
    }
}
