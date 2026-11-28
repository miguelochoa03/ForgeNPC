using UnityEngine;

namespace ForgeNPC
{
    /// <summary>One per scene. Advances the hour that "Time of day" reactions read.</summary>
    [DisallowMultipleComponent]
    [AddComponentMenu("ForgeNPC/Day Clock")]
    public class DayClock : MonoBehaviour
    {
        [Tooltip("Real seconds for one full day.")]
        public float dayLengthSeconds = 120f;
        [Range(0f, 24f)] public float startHour = 8f;
        public bool showOnScreen = true;

        public static float Hour { get; private set; } = 12f;

        int _shownMinutes = -1;
        string _label = "";
        GUIStyle _style;

        // Statics survive between Play sessions when domain reload is off.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            Hour = 12f;
        }

        public static bool IsBetween(float fromHour, float toHour)
        {
            if (fromHour <= toHour)
                return Hour >= fromHour && Hour < toHour;

            return Hour >= fromHour || Hour < toHour;
        }

        void OnEnable()
        {
            Hour = Mathf.Repeat(startHour, 24f);
        }

        void Update()
        {
            if (dayLengthSeconds <= 0f)
                return;

            Hour = Mathf.Repeat(Hour + 24f * Time.deltaTime / dayLengthSeconds, 24f);
        }

        void OnGUI()
        {
            if (!showOnScreen)
                return;

            int minutes = (int)(Hour * 60f);
            minutes -= minutes % 10;
            if (minutes != _shownMinutes)
            {
                _shownMinutes = minutes;
                _label = (minutes / 60).ToString("00") + ":" + (minutes % 60).ToString("00");
            }

            if (_style == null)
            {
                _style = new GUIStyle(GUI.skin.label);
                _style.fontStyle = FontStyle.Bold;
                _style.alignment = TextAnchor.MiddleCenter;
            }

            _style.fontSize = Mathf.Max(16, Screen.height / 24);
            Rect box = new Rect(Screen.width - _style.fontSize * 5f - 16f, 16f, _style.fontSize * 5f, _style.fontSize * 1.8f);
            GUI.Box(box, GUIContent.none);
            GUI.Label(box, _label, _style);
        }
    }
}
