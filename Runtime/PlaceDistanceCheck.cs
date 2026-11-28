using System;
using UnityEngine;

namespace ForgeNPC
{
    public enum DistanceSide
    {
        FartherThan,
        CloserThan
    }

    [Serializable]
    public class PlaceDistanceCheck : BrainCheck
    {
        [PlaceName] public string placeName = "";
        public DistanceSide when = DistanceSide.FartherThan;
        public float meters = 8f;

        public override string Title => "Distance to a place";
        public override string Explain => "True when the NPC is closer than, or farther than, a named place.";

        public override string Describe()
        {
            return (when == DistanceSide.FartherThan ? "farther than " : "closer than ") + meters + " m from " + placeName;
        }

        public override bool Evaluate(NpcAgent agent, float timeInState)
        {
            Transform place = agent.FindPoint(placeName);
            if (place == null)
                return false;

            Vector3 delta = place.position - agent.transform.position;
            float sqr = delta.x * delta.x + delta.z * delta.z;
            float limit = meters * meters;
            return when == DistanceSide.FartherThan ? sqr > limit : sqr < limit;
        }

        public override void CollectNeeds(BrainNeeds needs)
        {
            needs.Place(placeName);
        }
    }
}
