using UnityEngine;

namespace ForgeNPC
{
    [AddComponentMenu("ForgeNPC/Sensors/Damage Sensor")]
    public class DamageSensor : NpcSensor
    {
        public float memorySeconds = 3f;

        float _until;

        void Reset()
        {
            sensorName = "Damage";
            tickInterval = 0.1f;
        }

        public void Notify(float amount, Transform source)
        {
            if (amount <= 0f || !isActiveAndEnabled)
                return;

            Vector3 position = source != null ? source.position : transform.position;
            Acquire(position, source);
            _until = Time.time + Mathf.Max(0.05f, memorySeconds);
        }

        protected override void OnSensorTick()
        {
            if (HasTarget && Time.time >= _until)
                Clear();
        }
    }
}
