using UnityEngine;

namespace ForgeNPC
{
    public enum AwarenessLevel
    {
        Unaware,
        Suspicious,
        Spotted
    }

    /// <summary>
    /// Builds a notice meter from a named sense. Beginners get a readable Unaware → Suspicious → Spotted
    /// ramp instead of an instant chase.
    /// </summary>
    [DisallowMultipleComponent]
    [AddComponentMenu("ForgeNPC/Awareness")]
    public class Awareness : MonoBehaviour
    {
        [SensorName] public string sensorName = "Sight";
        [Range(0f, 1f)] public float suspiciousAt = 0.35f;
        [Range(0f, 1f)] public float spottedAt = 1f;
        [Tooltip("How fast the meter fills while the sense has a target.")]
        public float fillPerSecond = 0.55f;
        [Tooltip("How fast the meter empties when nothing is noticed.")]
        public float drainPerSecond = 0.25f;

        public float Amount { get; private set; }
        public AwarenessLevel Level { get; private set; } = AwarenessLevel.Unaware;

        NpcAgent _agent;

        void Awake()
        {
            _agent = GetComponent<NpcAgent>();
        }

        void Update()
        {
            NpcSensor sensor = _agent != null ? _agent.FindSensor(sensorName) : null;
            bool noticing = sensor != null && sensor.HasTarget;
            float delta = noticing ? fillPerSecond : -drainPerSecond;
            Amount = Mathf.Clamp01(Amount + delta * Time.deltaTime);

            if (Amount >= spottedAt)
                Level = AwarenessLevel.Spotted;
            else if (Amount >= suspiciousAt)
                Level = AwarenessLevel.Suspicious;
            else
                Level = AwarenessLevel.Unaware;
        }

        public void ResetMeter()
        {
            Amount = 0f;
            Level = AwarenessLevel.Unaware;
        }
    }
}
