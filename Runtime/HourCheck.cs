using System;
using UnityEngine;

namespace ForgeNPC
{
    [Serializable]
    public class HourCheck : BrainCheck
    {
        [Range(0f, 24f)] public float fromHour = 18f;
        [Tooltip("May be smaller than From, for a span that crosses midnight.")]
        [Range(0f, 24f)] public float toHour = 6f;

        public override string Title => "Time of day";
        public override string Explain => "True when the Day Clock hour is inside the from/to range.";

        public override string Describe()
        {
            return "the hour is between " + fromHour + " and " + toHour;
        }

        public override bool Evaluate(NpcAgent agent, float timeInState)
        {
            return DayClock.IsBetween(fromHour, toHour);
        }

        public override void CollectNeeds(BrainNeeds needs)
        {
            needs.clock = true;
        }
    }
}
