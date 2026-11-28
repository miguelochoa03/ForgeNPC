using UnityEngine;

namespace ForgeNPC
{
    /// <summary>
    /// Floating label above the NPC in Play mode: current state, awareness, and health.
    /// Aimed at beginners who want to see the brain without opening the debugger.
    /// </summary>
    [DisallowMultipleComponent]
    [AddComponentMenu("ForgeNPC/Status Board")]
    public class StatusBoard : MonoBehaviour
    {
        public float height = 2.1f;
        public float characterSize = 0.08f;
        public Color color = new Color(1f, 0.95f, 0.8f);

        NpcAgent _agent;
        Awareness _awareness;
        Health _health;
        TextMesh _text;
        Transform _camera;

        void Awake()
        {
            _agent = GetComponent<NpcAgent>();
            _awareness = GetComponent<Awareness>();
            _health = GetComponent<Health>();
        }

        void LateUpdate()
        {
            if (_agent == null)
                return;

            if (_text == null)
                Build();

            string line = string.IsNullOrEmpty(_agent.CurrentStateName) ? _agent.status : _agent.CurrentStateName;
            if (_awareness != null)
                line += "\n" + _awareness.Level + " " + Mathf.RoundToInt(_awareness.Amount * 100f) + "%";
            if (_health != null)
                line += "\nHP " + Mathf.RoundToInt(_health.Fraction * 100f) + "%";

            _text.text = line;

            if (_camera == null)
            {
                Camera main = Camera.main;
                if (main == null)
                    return;
                _camera = main.transform;
            }

            _text.transform.rotation = _camera.rotation;
        }

        void Build()
        {
            GameObject board = new GameObject("Status");
            Transform t = board.transform;
            t.SetParent(transform, false);

            Vector3 scale = transform.lossyScale;
            t.localScale = new Vector3(Inverse(scale.x), Inverse(scale.y), Inverse(scale.z));
            t.localPosition = Vector3.up * (height * Inverse(scale.y));

            _text = board.AddComponent<TextMesh>();
            _text.anchor = TextAnchor.LowerCenter;
            _text.alignment = TextAlignment.Center;
            _text.fontSize = 48;
            _text.characterSize = characterSize;
            _text.color = color;
        }

        static float Inverse(float value)
        {
            return Mathf.Abs(value) > 0.0001f ? 1f / value : 1f;
        }
    }
}
