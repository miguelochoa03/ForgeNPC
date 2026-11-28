using UnityEngine;

namespace ForgeNPC
{
    /// <summary>
    /// A sense on an NPC. To add a new kind, subclass this, override OnSensorTick, and call
    /// Acquire when something is noticed and Clear when it is gone. Steps and checks reach a
    /// sensor by its name.
    /// </summary>
    public abstract class NpcSensor : MonoBehaviour
    {
        [Tooltip("The name routes use to refer to this sense.")]
        public string sensorName = "Sensor";
        [Tooltip("Seconds between checks. 0 checks every frame.")]
        public float tickInterval = 0.1f;

        public bool HasTarget { get; private set; }
        public bool LostTarget { get; private set; }
        public bool HasLastPosition { get; private set; }
        public Vector3 TargetPosition { get; private set; }
        public Transform Target { get; private set; }

        float _nextTick;
        NpcAgent _agent;

        protected NpcAgent Agent => _agent;

        void OnEnable()
        {
            _agent = GetComponentInParent<NpcAgent>();
            if (_agent != null)
                _agent.MarkSensorsDirty();

            // Spread sensors across frames so a crowd does not scan on the same frame.
            _nextTick = Time.time + Random.value * Mathf.Max(0f, tickInterval);
            OnSensorEnabled();
        }

        void OnDisable()
        {
            OnSensorDisabled();
            if (_agent != null)
                _agent.MarkSensorsDirty();
            _agent = null;
        }

        protected virtual void OnSensorEnabled()
        {
        }

        protected virtual void OnSensorDisabled()
        {
        }

        protected void Update()
        {
            if (tickInterval > 0f)
            {
                if (Time.time < _nextTick)
                    return;
                _nextTick = Time.time + tickInterval;
            }

            OnSensorTick();
        }

        protected virtual void OnSensorTick()
        {
        }

        protected void Acquire(Vector3 position, Transform target)
        {
            HasTarget = true;
            LostTarget = false;
            HasLastPosition = true;
            TargetPosition = position;
            Target = target;
        }

        protected void Clear()
        {
            HasTarget = false;
            Target = null;
            LostTarget = HasLastPosition;
        }
    }
}
