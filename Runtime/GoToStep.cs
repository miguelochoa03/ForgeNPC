using System;
using UnityEngine;

namespace ForgeNPC
{
    [Serializable]
    public class GoToStep : BrainStep
    {
        [Tooltip("Place: a named spot on this NPC. Sensor: the last thing that sensor noticed.")]
        public StepAim aim = StepAim.Place;
        [BlockInput, PlaceName] public string placeName = "";
        [BlockInput, SensorName] public string sensorName = "";
        public StepMotion motion = StepMotion.Walking;
        [Tooltip("How close, in meters, counts as arrived.")]
        public float stopDistance = 0.25f;
        [Tooltip("On: the step ends on arrival. Off: keep following until a reaction switches state.")]
        public bool untilArrival = true;

        public override string Title => "Go to";
        public override string Explain => "Walk to a named place, or toward the last thing a sensor noticed. Turn off Finish on arrival to keep following.";

        public override bool Tick(NpcAgent agent)
        {
            string place = agent.Input(nameof(placeName), placeName);
            string sensor = agent.Input(nameof(sensorName), sensorName);
            if (!agent.TryGetAim(aim, place, sensor, out Vector3 destination, out Transform ignore))
                return false;

            bool arrived = agent.MoveToward(destination, stopDistance, ignore, motion);
            if (arrived && !untilArrival)
                agent.LookToward(destination);

            return untilArrival && arrived;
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
