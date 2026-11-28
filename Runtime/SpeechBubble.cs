using UnityEngine;
using UnityEngine.UI;

namespace ForgeNPC
{
    /// <summary>Shows what a "Say" step says, as floating text above the NPC.</summary>
    [DisallowMultipleComponent]
    [AddComponentMenu("ForgeNPC/Speech Bubble")]
    public class SpeechBubble : MonoBehaviour
    {
        [Tooltip("Meters above the NPC's position.")]
        public float height = 1.6f;
        public Color color = Color.white;

        NpcAgent _agent;
        Text _text;
        Transform _board;
        Transform _camera;
        float _until;

        void Awake()
        {
            _agent = GetComponent<NpcAgent>();
            if (_agent != null)
                _agent.Said += Show;

            enabled = false;
        }

        void OnDestroy()
        {
            if (_agent != null)
                _agent.Said -= Show;
        }

        void Show(string line, float seconds)
        {
            if (_text == null)
                Build();

            _text.text = string.IsNullOrEmpty(line) ? " " : line;
            _board.gameObject.SetActive(true);
            _until = Time.time + Mathf.Max(0.2f, seconds);
            enabled = true;
        }

        void LateUpdate()
        {
            if (_text == null || Time.time >= _until)
            {
                if (_board != null)
                    _board.gameObject.SetActive(false);
                enabled = false;
                return;
            }

            if (_camera == null)
            {
                Camera main = Camera.main;
                if (main == null)
                    return;
                _camera = main.transform;
            }

            _board.rotation = _camera.rotation;
        }

        void Build()
        {
            GameObject board = new GameObject("Speech");
            _board = board.transform;
            _board.SetParent(transform, false);
            _board.localPosition = Vector3.up * height;

            Canvas canvas = board.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.WorldSpace;

            RectTransform boardRect = board.GetComponent<RectTransform>();
            boardRect.sizeDelta = new Vector2(400f, 80f);
            boardRect.localScale = Vector3.one * 0.01f;

            GameObject label = new GameObject("Line");
            RectTransform labelRect = label.AddComponent<RectTransform>();
            labelRect.SetParent(boardRect, false);
            labelRect.anchorMin = Vector2.zero;
            labelRect.anchorMax = Vector2.one;
            labelRect.offsetMin = new Vector2(8f, 4f);
            labelRect.offsetMax = new Vector2(-8f, -4f);

            _text = label.AddComponent<Text>();
            _text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            _text.fontSize = 28;
            _text.alignment = TextAnchor.MiddleCenter;
            _text.color = color;
            _text.horizontalOverflow = HorizontalWrapMode.Wrap;
            _text.verticalOverflow = VerticalWrapMode.Overflow;
            _text.raycastTarget = false;

            board.SetActive(false);
        }
    }
}
