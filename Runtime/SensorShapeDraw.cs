using UnityEngine;

namespace ForgeNPC
{
    public static class SensorShapeDraw
    {
        public static void Draw(SightSensor sensor, Color color)
        {
            if (sensor == null)
                return;

            Gizmos.color = color;
            Matrix4x4 previous = Gizmos.matrix;
            Vector3 eye = sensor.Eye;
            switch (sensor.shape)
            {
                case SensorShape.Cone:
                    DrawCone(eye, sensor.transform, sensor.radius, sensor.angle);
                    break;
                case SensorShape.Box:
                    Gizmos.matrix = Matrix4x4.TRS(eye, sensor.transform.rotation, sensor.boxSize);
                    Gizmos.DrawWireCube(Vector3.zero, Vector3.one);
                    break;
                case SensorShape.Cylinder:
                    Gizmos.matrix = Matrix4x4.TRS(eye, sensor.transform.rotation, Vector3.one);
                    DrawWireCylinder(sensor.radius, sensor.height);
                    break;
                default:
                    Gizmos.DrawWireSphere(eye, sensor.radius);
                    break;
            }

            Gizmos.matrix = previous;
        }

        static void DrawCone(Vector3 origin, Transform transform, float radius, float angle)
        {
            Vector3 forward = transform.forward;
            forward.y = 0f;
            if (forward.sqrMagnitude < 0.0001f)
                forward = Vector3.forward;
            forward.Normalize();

            Vector3 left = Quaternion.AngleAxis(-angle * 0.5f, Vector3.up) * forward * radius;
            Vector3 right = Quaternion.AngleAxis(angle * 0.5f, Vector3.up) * forward * radius;
            Gizmos.DrawLine(origin, origin + left);
            Gizmos.DrawLine(origin, origin + right);
            Gizmos.DrawLine(origin + left, origin + forward * radius);
            Gizmos.DrawLine(origin + right, origin + forward * radius);
        }

        static void DrawWireCylinder(float radius, float height)
        {
            float half = height * 0.5f;
            Vector3 up = Vector3.up * half;
            int segments = 16;
            Vector3 previousTop = Vector3.zero;
            Vector3 previousBottom = Vector3.zero;
            for (int i = 0; i <= segments; i++)
            {
                float turn = i / (float)segments * Mathf.PI * 2f;
                Vector3 ring = new Vector3(Mathf.Cos(turn) * radius, 0f, Mathf.Sin(turn) * radius);
                Vector3 top = ring + up;
                Vector3 bottom = ring - up;
                if (i > 0)
                {
                    Gizmos.DrawLine(previousTop, top);
                    Gizmos.DrawLine(previousBottom, bottom);
                }

                if (i % 4 == 0)
                    Gizmos.DrawLine(top, bottom);
                previousTop = top;
                previousBottom = bottom;
            }
        }
    }
}
