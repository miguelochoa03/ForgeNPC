using UnityEngine;
using UnityEngine.Events;

namespace ForgeNPC
{
    [DisallowMultipleComponent]
    [AddComponentMenu("ForgeNPC/Health")]
    public class Health : MonoBehaviour
    {
        public float max = 100f;
        [Tooltip("Health gained per second. 0 never heals.")]
        public float regenPerSecond = 0f;
        [Tooltip("On: the NPC stops running its route at zero health.")]
        public bool stopBrainOnDeath = true;
        public UnityEvent died = new UnityEvent();

        public float Current { get; private set; }
        public float Fraction => max > 0f ? Current / max : 0f;
        public bool IsDead { get; private set; }

        DamageSensor[] _sensors;

        void Awake()
        {
            Current = max;
        }

        void Update()
        {
            if (IsDead || regenPerSecond <= 0f || Current >= max)
                return;

            Current = Mathf.Min(max, Current + regenPerSecond * Time.deltaTime);
        }

        public void Damage(float amount, Transform source)
        {
            if (IsDead || amount <= 0f || !isActiveAndEnabled)
                return;

            Current = Mathf.Max(0f, Current - amount);

            if (_sensors == null)
                _sensors = GetComponentsInChildren<DamageSensor>(true);
            for (int i = 0; i < _sensors.Length; i++)
            {
                if (_sensors[i] != null)
                    _sensors[i].Notify(amount, source);
            }

            if (Current > 0f)
                return;

            IsDead = true;

            // Sensors skip a disabled NPC Target, so nothing keeps chasing a body.
            NpcTarget target = GetComponent<NpcTarget>();
            if (target != null)
                target.enabled = false;

            if (stopBrainOnDeath)
            {
                NpcAgent agent = GetComponent<NpcAgent>();
                if (agent != null)
                    agent.Stop("Defeated");
            }

            died.Invoke();
        }

        public void Heal(float amount)
        {
            if (IsDead || amount <= 0f)
                return;

            Current = Mathf.Min(max, Current + amount);
        }
    }
}
