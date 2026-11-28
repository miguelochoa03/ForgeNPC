using System;
using UnityEngine;

namespace ForgeNPC
{
    public enum AwarenessSide
    {
        AtLeast,
        AtMost,
        Exactly
    }

    [Serializable]
    public class AwarenessCheck : BrainCheck
    {
        public AwarenessSide when = AwarenessSide.AtLeast;
        public AwarenessLevel level = AwarenessLevel.Suspicious;

        public override string Title => "Awareness";
        public override string Explain => "True when the Awareness meter is at least, at most, or exactly the chosen level.";

        public override string Describe()
        {
            if (when == AwarenessSide.Exactly)
                return "awareness is " + level;
            if (when == AwarenessSide.AtMost)
                return "awareness is at most " + level;
            return "awareness is at least " + level;
        }

        public override bool Evaluate(NpcAgent agent, float timeInState)
        {
            Awareness awareness = agent.GetComponent<Awareness>();
            if (awareness == null)
                return false;

            int current = (int)awareness.Level;
            int wanted = (int)level;
            if (when == AwarenessSide.Exactly)
                return current == wanted;
            if (when == AwarenessSide.AtMost)
                return current <= wanted;
            return current >= wanted;
        }

        public override void CollectNeeds(BrainNeeds needs)
        {
            needs.awareness = true;
        }
    }
}
