using System;
using UnityEngine;

namespace ForgeNPC
{
    [Serializable]
    public class WanderStep : BrainStep
    {
        public float radius = 4f;
        [Tooltip("Leave empty to wander around wherever the NPC is standing.")]
        [PlaceName] public string aroundPlace = "";
        public float stopDistance = 0.3f;
        public StepMotion motion = StepMotion.Walking;

        public override string Title => "Wander";
        public override string Explain => "Pick a random point inside a radius and walk there. The next time this step starts, it picks a new point.";

        public override void Begin(NpcAgent agent)
        {
            Vector3 center = agent.transform.position;
            if (!string.IsNullOrEmpty(aroundPlace) && agent.TryGetPlace(aroundPlace, out Vector3 place))
                center = new Vector3(place.x, agent.transform.position.y, place.z);

            Vector2 circle = UnityEngine.Random.insideUnitCircle * Mathf.Max(0f, radius);
            agent.clock.point = center + new Vector3(circle.x, 0f, circle.y);
            agent.clock.hasPoint = true;
        }

        public override bool Tick(NpcAgent agent)
        {
            if (!agent.clock.hasPoint)
                return true;

            return agent.MoveToward(agent.clock.point, stopDistance, null, motion);
        }

        public override void CollectNeeds(BrainNeeds needs)
        {
            needs.Place(aroundPlace);
        }
    }
}
