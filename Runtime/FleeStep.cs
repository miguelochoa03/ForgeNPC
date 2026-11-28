using System;
using UnityEngine;

namespace ForgeNPC
{
    [Serializable]
    public class FleeStep : BrainStep
    {
        [Tooltip("Run away from the last thing this sensor noticed.")]
        [SensorName] public string sensorName = "Damage";
        public float distance = 6f;
        [Tooltip("Give up running after this long, even if the distance was not covered.")]
        public float seconds = 3f;
        public StepMotion motion = StepMotion.Walking;

        public override string Title => "Flee";
        public override string Explain => "Move away from whatever the named sensor noticed, for a distance or a number of seconds.";

        public override void Begin(NpcAgent agent)
        {
            Vector3 away = agent.transform.forward;
            if (agent.TryGetSensorPoint(sensorName, out Vector3 threat, out _))
            {
                away = agent.transform.position - threat;
                away.y = 0f;
            }

            if (away.sqrMagnitude < 0.01f)
                away = agent.transform.right;

            agent.clock.point = agent.transform.position + away.normalized * Mathf.Max(0.5f, distance);
            agent.clock.point.y = agent.transform.position.y;
            agent.clock.hasPoint = true;
            agent.clock.startedAt = Time.time;
        }

        public override bool Tick(NpcAgent agent)
        {
            bool arrived = agent.MoveToward(agent.clock.point, 0.3f, null, motion);
            bool timedOut = seconds > 0f && Time.time - agent.clock.startedAt >= seconds;
            return arrived || timedOut;
        }

        public override void CollectNeeds(BrainNeeds needs)
        {
            needs.Sensor(sensorName);
        }
    }
}
