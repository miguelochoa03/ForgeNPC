using System;
using UnityEngine;

namespace ForgeNPC
{
    public static class NoisePing
    {
        public struct Noise
        {
            public Vector3 position;
            public float radius;
            public Transform source;
        }

        public static event Action<Noise> Emitted;

        // Statics survive between Play sessions when domain reload is off.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            Emitted = null;
        }

        public static void Emit(Vector3 position, float radius)
        {
            Emit(position, radius, null);
        }

        /// <summary>Hearing sensors on <paramref name="source"/> ignore this noise.</summary>
        public static void Emit(Vector3 position, float radius, Transform source)
        {
            if (radius <= 0f)
                return;

            Action<Noise> emitted = Emitted;
            if (emitted != null)
                emitted.Invoke(new Noise { position = position, radius = radius, source = source });
        }
    }
}
