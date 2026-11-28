using System;
using UnityEngine;

namespace ForgeNPC
{
    [Serializable]
    public class SayStep : BrainStep
    {
        public string line = "Hello";
        public float seconds = 1.5f;
        [Tooltip("On: stand still until the line is over. Off: carry on while it shows.")]
        public bool waitUntilSaid = true;

        public override string Title => "Say";
        public override string Explain => "Show a line above the NPC when it has a Speech Bubble. It can keep going to the next step while the line is up.";

        public override void Begin(NpcAgent agent)
        {
            agent.clock.startedAt = Time.time;
            agent.Say(line, seconds);
        }

        public override bool Tick(NpcAgent agent)
        {
            return !waitUntilSaid || Time.time - agent.clock.startedAt >= seconds;
        }

        public override void CollectNeeds(BrainNeeds needs)
        {
            needs.speech = true;
        }
    }
}
