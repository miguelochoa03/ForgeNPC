using System;
using UnityEngine;

namespace ForgeNPC
{
    public enum HealthSide
    {
        Below,
        Above
    }

    [Serializable]
    public class HealthCheck : BrainCheck
    {
        public HealthSide when = HealthSide.Below;
        [Range(0f, 100f)] public float percent = 35f;

        public override string Title => "Health";
        public override string Explain => "True when this NPC's Health is below or above the given percent.";

        public override string Describe()
        {
            return "health is " + (when == HealthSide.Below ? "below " : "above ") + percent + "%";
        }

        public override bool Evaluate(NpcAgent agent, float timeInState)
        {
            Health health = agent.Health;
            if (health == null)
                return false;

            float current = health.Fraction * 100f;
            return when == HealthSide.Below ? current < percent : current > percent;
        }

        public override void CollectNeeds(BrainNeeds needs)
        {
            needs.health = true;
        }
    }
}
