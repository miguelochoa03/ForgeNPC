using System;
using UnityEngine;
using UnityEngine.Events;

namespace ForgeNPC
{
    /// <summary>
    /// Connects a "Send signal" step to anything in the scene without code:
    /// name the signal, then hook up what should happen.
    /// </summary>
    [AddComponentMenu("ForgeNPC/Signal Receiver")]
    public class SignalReceiver : MonoBehaviour
    {
        [Serializable]
        public class Entry
        {
            public string signal = "Alarm";
            public UnityEvent response = new UnityEvent();
        }

        public Entry[] signals = Array.Empty<Entry>();

        NpcAgent _agent;

        void OnEnable()
        {
            _agent = GetComponentInParent<NpcAgent>();
            if (_agent != null)
                _agent.Signaled += OnSignal;
        }

        void OnDisable()
        {
            if (_agent != null)
                _agent.Signaled -= OnSignal;
            _agent = null;
        }

        void OnSignal(string signalName)
        {
            for (int i = 0; i < signals.Length; i++)
            {
                Entry entry = signals[i];
                if (entry != null && entry.signal == signalName)
                    entry.response.Invoke();
            }
        }
    }
}
