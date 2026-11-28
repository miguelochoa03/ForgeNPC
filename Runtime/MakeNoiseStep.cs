using System;
using UnityEngine;

namespace ForgeNPC
{
    [Serializable]
    public class MakeNoiseStep : BrainStep
    {
        [Tooltip("Other NPCs with a Hearing Sensor inside this radius hear it. This is how one NPC calls another.")]
        public float radius = 10f;
        [Tooltip("Seconds to pause after making the noise.")]
        public float pauseSeconds = 0.5f;

        public override string Title => "Make noise";
        public override string Explain => "Emit a noise. Hearing sensors in range notice the spot, including other NPCs. This NPC does not hear itself.";

        public override void Begin(NpcAgent agent)
        {
            agent.clock.startedAt = Time.time;
            NoisePing.Emit(agent.transform.position, radius, agent.transform);
        }

        public override bool Tick(NpcAgent agent)
        {
            return Time.time - agent.clock.startedAt >= pauseSeconds;
        }
    }
}
