using System;
using UnityEngine;

namespace ForgeNPC
{
    [Serializable]
    public class AlwaysCheck : BrainCheck
    {
        public override string Title => "Always";
        public override string Explain => "True on every frame, so the NPC switches state immediately.";

        public override string Describe()
        {
            return "always";
        }

        public override bool Evaluate(NpcAgent agent, float timeInState)
        {
            return true;
        }
    }

    [Serializable]
    public class TimerCheck : BrainCheck
    {
        [Tooltip("Seconds spent in this state before the reaction fires.")]
        public float seconds = 2f;

        public override string Title => "Timer";
        public override string Explain => "True after the NPC has been in this state for the given seconds.";

        public override string Describe()
        {
            return seconds + " s passed in this state";
        }

        public override bool Evaluate(NpcAgent agent, float timeInState)
        {
            return timeInState >= seconds;
        }
    }

    [Serializable]
    public class SensorHasTargetCheck : BrainCheck
    {
        [SensorName] public string sensorName = "";

        public override string Title => "Sensor has a target";
        public override string Explain => "True while the named sensor currently notices something.";

        public override string Describe()
        {
            return sensorName + " has a target";
        }

        public override bool Evaluate(NpcAgent agent, float timeInState)
        {
            NpcSensor sensor = agent.FindSensor(sensorName);
            return sensor != null && sensor.HasTarget;
        }

        public override void CollectNeeds(BrainNeeds needs)
        {
            needs.Sensor(sensorName);
        }
    }

    [Serializable]
    public class SensorLostTargetCheck : BrainCheck
    {
        [SensorName] public string sensorName = "";

        public override string Title => "Sensor lost its target";
        public override string Explain => "True after the named sensor had a target and then lost it.";

        public override string Describe()
        {
            return sensorName + " lost its target";
        }

        public override bool Evaluate(NpcAgent agent, float timeInState)
        {
            NpcSensor sensor = agent.FindSensor(sensorName);
            return sensor != null && sensor.LostTarget;
        }

        public override void CollectNeeds(BrainNeeds needs)
        {
            needs.Sensor(sensorName);
        }
    }
}
