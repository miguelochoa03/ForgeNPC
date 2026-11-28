using System;
using UnityEngine;

namespace ForgeNPC
{
    /// <summary>
    /// Stays near a sensed target without closing all the way: walk closer if too far,
    /// back up if too close. Good for escorts, pets, and cautious fighters.
    /// </summary>
    [Serializable]
    public class KeepDistanceStep : BrainStep
    {
        [SensorName] public string sensorName = "";
        public float preferredMeters = 2.5f;
        public float slack = 0.6f;
        [Tooltip("0 = keep doing this until a reaction switches state.")]
        public float seconds = 0f;
        public StepMotion motion = StepMotion.Walking;

        public override string Title => "Keep distance";
        public override string Explain => "Stay around a set distance from a sensor's target: step closer when far, step back when too close.";

        public override void Begin(NpcAgent agent)
        {
            agent.clock.startedAt = Time.time;
        }

        public override bool Tick(NpcAgent agent)
        {
            if (!agent.TryGetSensorPoint(sensorName, out Vector3 target, out Transform ignore))
                return seconds > 0f && Time.time - agent.clock.startedAt >= seconds;

            Vector3 self = agent.transform.position;
            Vector3 flat = new Vector3(target.x, self.y, target.z);
            Vector3 delta = flat - self;
            float distance = new Vector2(delta.x, delta.z).magnitude;
            float min = Mathf.Max(0.1f, preferredMeters - slack);
            float max = preferredMeters + slack;

            if (distance > max)
            {
                agent.MoveToward(flat, preferredMeters, ignore, motion);
            }
            else if (distance < min)
            {
                Vector3 away = self - flat;
                away.y = 0f;
                if (away.sqrMagnitude < 0.01f)
                    away = -agent.transform.forward;
                Vector3 retreat = self + away.normalized * preferredMeters;
                agent.MoveToward(retreat, 0.2f, null, motion);
            }
            else
            {
                agent.LookToward(flat);
            }

            return seconds > 0f && Time.time - agent.clock.startedAt >= seconds;
        }

        public override void CollectNeeds(BrainNeeds needs)
        {
            needs.Sensor(sensorName);
        }
    }
}