using UnityEngine;

namespace ForgeNPC
{
    [AddComponentMenu("ForgeNPC/Damage Pulse")]
    public class DamagePulse : MonoBehaviour
    {
        public float radius = 2.5f;
        public float amount = 1f;
        public float everySeconds = 4f;

        float _next;
        readonly Collider[] _hits = new Collider[16];

        void Update()
        {
            if (everySeconds <= 0f)
                return;
            if (Time.time < _next)
                return;

            _next = Time.time + everySeconds;
            int count = Physics.OverlapSphereNonAlloc(transform.position, radius, _hits, ~0, QueryTriggerInteraction.Collide);
            for (int i = 0; i < count; i++)
            {
                Collider hit = _hits[i];
                _hits[i] = null;
                if (hit == null)
                    continue;

                // Health passes the hit on to any Damage Sensor itself.
                Health health = hit.GetComponentInParent<Health>();
                if (health != null)
                {
                    health.Damage(amount, transform);
                    continue;
                }

                DamageSensor sensor = hit.GetComponentInParent<DamageSensor>();
                if (sensor != null)
                    sensor.Notify(amount, transform);
            }
        }

        void OnDrawGizmosSelected()
        {
            Gizmos.color = new Color(1f, 0.25f, 0.2f, 0.8f);
            Gizmos.DrawWireSphere(transform.position, radius);
        }
    }
}
