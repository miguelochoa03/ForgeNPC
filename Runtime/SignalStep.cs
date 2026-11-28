using System;
using UnityEngine;

namespace ForgeNPC
{
    [Serializable]
    public class SignalStep : BrainStep
    {
        [Tooltip("A Signal Receiver on the NPC runs whatever is hooked to this name: a door, a sound, an animation.")]
        public string signal = "Alarm";
        [Tooltip("Seconds to pause after sending.")]
        public float pauseSeconds = 0.5f;

        public override string Title => "Send signal";
        public override string Explain => "Call a named signal. A Signal Receiver on the NPC runs whatever you hooked to that name.";

        public override void Begin(NpcAgent agent)
        {
            agent.clock.startedAt = Time.time;
            agent.Signal(signal);
        }

        public override bool Tick(NpcAgent agent)
        {
            return Time.time - agent.clock.startedAt >= pauseSeconds;
        }

        public override void CollectNeeds(BrainNeeds needs)
        {
            needs.Signal(signal);
        }
    }
}
