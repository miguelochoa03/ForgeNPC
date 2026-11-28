using UnityEngine;

namespace ForgeNPC
{
    public enum SensorShape
    {
        Sphere,
        Cone,
        Box,
        Cylinder
    }

    /// <summary>
    /// One sight volume. The shape, and its size, are fields. Scene handles and the Inspector edit the same fields.
    /// </summary>
    [AddComponentMenu("ForgeNPC/Sensors/Sight Sensor")]
    public class SightSensor : NpcSensor
    {
        public const float EyeHeight = 0.6f;

        public SensorShape shape = SensorShape.Sphere;
        [Tooltip("Radius of a sphere, cone, or cylinder.")]
        public float radius = 6f;
        [Tooltip("Full width of a cone, in degrees.")]
        [Range(1f, 360f)] public float angle = 70f;
        [Tooltip("Full width, height, and depth of a box, in the NPC's local axes.")]
        public Vector3 boxSize = new Vector3(4f, 2f, 6f);
        [Tooltip("Full height of a cylinder.")]
        public float height = 3f;

        [Tooltip("Which layers can be noticed.")]
        public LayerMask layers = ~0;
        [Tooltip("On: only objects with an NPC Target component count.")]
        public bool onlyNpcTargets = true;
        [Tooltip("On: walls between the NPC and the target hide it.")]
        public bool lineOfSight;
        [Tooltip("Which layers count as walls for line of sight.")]
        public LayerMask blockers = ~0;
        [Tooltip("Seconds the sensor keeps tracking a target after it slips out of view.")]
        public float forgetSeconds = 0.5f;

        readonly Collider[] _hits = new Collider[24];
        float _lastSeen;

        public Vector3 Eye => transform.position + Vector3.up * EyeHeight;

        void Reset()
        {
            sensorName = "Sight";
        }

        protected override void OnSensorTick()
        {
            bool found = SensorScan.TryFind(
                Eye,
                transform.forward,
                transform.rotation,
                Reach(),
                shape,
                radius,
                angle,
                boxSize,
                height,
                lineOfSight,
                onlyNpcTargets,
                layers,
                blockers,
                transform,
                _hits,
                out Vector3 point,
                out Transform target);

            if (found)
            {
                _lastSeen = Time.time;
                Acquire(point, target);
            }
            else if (StillTracking())
            {
                Acquire(Target.position, Target);
            }
            else
            {
                Clear();
            }
        }

        public float Reach()
        {
            switch (shape)
            {
                case SensorShape.Box:
                    return boxSize.magnitude * 0.5f;
                case SensorShape.Cylinder:
                    float half = height * 0.5f;
                    return Mathf.Sqrt(radius * radius + half * half);
                default:
                    return radius;
            }
        }

        void OnDrawGizmosSelected()
        {
            SensorShapeDraw.Draw(this, new Color(0.25f, 0.85f, 0.55f, 0.9f));
        }

        bool StillTracking()
        {
            if (!HasTarget || Target == null || forgetSeconds <= 0f)
                return false;
            if (Time.time - _lastSeen >= forgetSeconds)
                return false;
            if (!Target.gameObject.activeInHierarchy)
                return false;
            if (!onlyNpcTargets)
                return true;

            NpcTarget marker = Target.GetComponent<NpcTarget>();
            return marker != null && marker.enabled;
        }
    }
}
