using System;
using UnityEngine;

namespace ForgeNPC
{
    [Serializable]
    public class PlayAnimStep : BrainStep
    {
        [Tooltip("Animator trigger name. Leave empty to skip.")]
        public string trigger = "Wave";
        [Tooltip("Seconds before the next step. 0 finishes immediately after the trigger.")]
        public float seconds = 0.5f;

        public override string Title => "Play animation";
        public override string Explain => "Fire an Animator trigger on this NPC, then wait the given seconds.";

        public override void Begin(NpcAgent agent)
        {
            agent.clock.startedAt = Time.time;
            if (string.IsNullOrEmpty(trigger))
                return;

            Animator animator = agent.GetComponentInChildren<Animator>();
            if (animator == null)
            {
                agent.ReportMissing("Animator");
                return;
            }

            animator.SetTrigger(trigger);
        }

        public override bool Tick(NpcAgent agent)
        {
            return Time.time - agent.clock.startedAt >= seconds;
        }
    }
}
