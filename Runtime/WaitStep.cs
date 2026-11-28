using System;
using UnityEngine;

namespace ForgeNPC
{
    [Serializable]
    public class WaitStep : BrainStep
    {
        [Tooltip("0 waits until a reaction switches state.")]
        public float seconds = 1f;

        public override string Title => "Wait";
        public override string Explain => "Stay on this step for the given seconds. Zero seconds holds here until a reaction switches state.";

        public override void Begin(NpcAgent agent)
        {
            agent.clock.startedAt = Time.time;
        }

        public override bool Tick(NpcAgent agent)
        {
            return seconds > 0f && Time.time - agent.clock.startedAt >= seconds;
        }
    }
}
