using System;
using UnityEngine;

namespace ForgeNPC
{
    [Serializable]
    public class AttackStep : BrainStep
    {
        [Tooltip("Hits what this sensor currently has, if that object has a Health component.")]
        [SensorName] public string sensorName = "";
        [Tooltip("The target must be this close, in meters, to be hit.")]
        public float range = 2f;
        public float damage = 10f;
        [Tooltip("Seconds this step lasts after a hit, so the next hit waits.")]
        public float cooldown = 0.8f;

        public override string Title => "Attack";
        public override string Explain => "Hit the Health on a sensor's target when it is close enough, then wait for the cooldown.";

        public override void Begin(NpcAgent agent)
        {
            agent.clock.startedAt = Time.time;

            NpcSensor sensor = agent.FindSensor(sensorName);
            if (sensor == null || !sensor.HasTarget || sensor.Target == null)
                return;

            Vector3 delta = sensor.TargetPosition - agent.transform.position;
            if (delta.x * delta.x + delta.z * delta.z > range * range)
                return;

            Health health = sensor.Target.GetComponentInParent<Health>();
            if (health == null)
                return;

            health.Damage(damage, agent.transform);
            agent.clock.flag = true;
        }

        public override bool Tick(NpcAgent agent)
        {
            if (!agent.clock.flag)
                return true;

            if (agent.TryGetSensorPoint(sensorName, out Vector3 target, out _))
                agent.LookToward(target);

            return Time.time - agent.clock.startedAt >= cooldown;
        }

        public override void CollectNeeds(BrainNeeds needs)
        {
            needs.Sensor(sensorName);
        }
    }
}
