using UnityEngine;

namespace ForgeNPC
{
    [AddComponentMenu("ForgeNPC/Noise Emitter")]
    public class NoiseEmitter : MonoBehaviour
    {
        public float radius = 8f;
        [Tooltip("Seconds between noises. 0 only makes a noise when EmitNow is called.")]
        public float repeatSeconds = 0f;

        float _next;

        /// <summary>Hook this to a button, a trigger, or any UnityEvent.</summary>
        public void EmitNow()
        {
            NoisePing.Emit(transform.position, radius, transform);
            _next = Time.time + repeatSeconds;
        }

        void OnEnable()
        {
            _next = Time.time + repeatSeconds;
        }

        void Update()
        {
            if (repeatSeconds <= 0f)
                return;
            if (Time.time < _next)
                return;

            EmitNow();
        }

        void OnDrawGizmosSelected()
        {
            Gizmos.color = new Color(1f, 0.75f, 0.1f, 0.8f);
            Gizmos.DrawWireSphere(transform.position, radius);
        }
    }
}
