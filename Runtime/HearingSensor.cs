using UnityEngine;

namespace ForgeNPC
{
    [AddComponentMenu("ForgeNPC/Sensors/Hearing Sensor")]
    public class HearingSensor : NpcSensor
    {
        [Tooltip("Noises farther than this are ignored, however loud.")]
        public float maxRange = 20f;
        [Tooltip("Seconds a noise counts as 'has a target'. The spot is remembered after that.")]
        public float memorySeconds = 2f;

        float _until;

        void Reset()
        {
            sensorName = "Hearing";
            tickInterval = 0.1f;
        }

        protected override void OnSensorEnabled()
        {
            NoisePing.Emitted += OnNoise;
        }

        protected override void OnSensorDisabled()
        {
            NoisePing.Emitted -= OnNoise;
        }

        protected override void OnSensorTick()
        {
            if (HasTarget && Time.time >= _until)
                Clear();
        }

        void OnNoise(NoisePing.Noise noise)
        {
            // An NPC does not hear its own shout.
            if (noise.source != null && transform.IsChildOf(noise.source))
                return;

            float range = maxRange > 0f ? Mathf.Min(maxRange, noise.radius) : noise.radius;
            Vector3 delta = noise.position - transform.position;
            delta.y = 0f;
            if (delta.sqrMagnitude > range * range)
                return;

            Acquire(noise.position, null);
            _until = Time.time + Mathf.Max(0.05f, memorySeconds);
        }

        void OnDrawGizmosSelected()
        {
            Gizmos.color = new Color(1f, 0.85f, 0.2f, 0.45f);
            Gizmos.DrawWireSphere(transform.position, maxRange);
        }
    }
}
