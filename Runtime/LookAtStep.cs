using System;
using UnityEngine;

namespace ForgeNPC
{
    [Serializable]
    public class LookAtStep : BrainStep
    {
        [Tooltip("Place: a named spot on this NPC. Sensor: the last thing that sensor noticed.")]
        public StepAim aim = StepAim.Sensor;
        [PlaceName] public string placeName = "";
        [SensorName] public string sensorName = "";
        [Tooltip("0 keeps looking until a reaction switches state.")]
        public float seconds = 1f;

        public override string Title => "Look at";
        public override string Explain => "Turn to face a place or a sensor's target. Zero seconds keeps facing until a reaction switches state.";

        public override void Begin(NpcAgent agent)
        {
            agent.clock.startedAt = Time.time;
        }

        public override bool Tick(NpcAgent agent)
        {
            if (agent.TryGetAim(aim, placeName, sensorName, out Vector3 destination, out _))
                agent.LookToward(destination);

            if (seconds <= 0f)
                return false;

            return Time.time - agent.clock.startedAt >= seconds;
        }

        public override void CollectNeeds(BrainNeeds needs)
        {
            if (aim == StepAim.Place)
                needs.Place(placeName);
            else
                needs.Sensor(sensorName);
        }
    }
}
