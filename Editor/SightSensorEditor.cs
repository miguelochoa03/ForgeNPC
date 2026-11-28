using UnityEditor;
using UnityEngine;

namespace ForgeNPC
{
    [CustomEditor(typeof(SightSensor))]
    public class SightSensorEditor : Editor
    {
        public override void OnInspectorGUI()
        {
            serializedObject.Update();
            EditorGUILayout.PropertyField(serializedObject.FindProperty("sensorName"));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("shape"));
            SensorShape shape = (SensorShape)serializedObject.FindProperty("shape").enumValueIndex;

            if (shape != SensorShape.Box)
                EditorGUILayout.PropertyField(serializedObject.FindProperty("radius"));
            if (shape == SensorShape.Cone)
                EditorGUILayout.PropertyField(serializedObject.FindProperty("angle"));
            if (shape == SensorShape.Box)
                EditorGUILayout.PropertyField(serializedObject.FindProperty("boxSize"));
            if (shape == SensorShape.Cylinder)
                EditorGUILayout.PropertyField(serializedObject.FindProperty("height"));

            EditorGUILayout.HelpBox("Drag the handles on the shape in the Scene view, or type the numbers here. Both change the same size.", MessageType.None);
            EditorGUILayout.PropertyField(serializedObject.FindProperty("layers"));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("onlyNpcTargets"));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("lineOfSight"));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("blockers"));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("forgetSeconds"));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("tickInterval"));
            serializedObject.ApplyModifiedProperties();
        }

        void OnSceneGUI()
        {
            SightSensor sensor = (SightSensor)target;
            Transform body = sensor.transform;
            Vector3 eye = sensor.Eye;
            serializedObject.Update();

            switch (sensor.shape)
            {
                case SensorShape.Cone:
                    EditRadius(eye, FlatForward(body), "radius");
                    EditConeAngle(eye, FlatForward(body));
                    break;
                case SensorShape.Box:
                    EditExtent(eye, body.right, "boxSize", 0);
                    EditExtent(eye, body.up, "boxSize", 1);
                    EditExtent(eye, body.forward, "boxSize", 2);
                    break;
                case SensorShape.Cylinder:
                    EditRadius(eye, body.right, "radius");
                    EditExtent(eye, body.up, "height");
                    break;
                default:
                    EditRadius(eye, body.right, "radius");
                    break;
            }

            serializedObject.ApplyModifiedProperties();
        }

        void EditRadius(Vector3 origin, Vector3 axis, string property)
        {
            SerializedProperty value = serializedObject.FindProperty(property);
            float radius = Mathf.Max(0.1f, value.floatValue);
            Vector3 moved = Slider(origin + axis * radius, axis);
            value.floatValue = Mathf.Max(0.1f, Vector3.Dot(moved - origin, axis));
        }

        void EditExtent(Vector3 origin, Vector3 axis, string property, int component)
        {
            SerializedProperty value = serializedObject.FindProperty(property);
            Vector3 size = value.vector3Value;
            float extent = Mathf.Max(0.05f, size[component] * 0.5f);
            Vector3 moved = Slider(origin + axis * extent, axis);
            size[component] = Mathf.Max(0.1f, Vector3.Dot(moved - origin, axis) * 2f);
            value.vector3Value = size;
        }

        void EditExtent(Vector3 origin, Vector3 axis, string property)
        {
            SerializedProperty value = serializedObject.FindProperty(property);
            float extent = Mathf.Max(0.05f, value.floatValue * 0.5f);
            Vector3 moved = Slider(origin + axis * extent, axis);
            value.floatValue = Mathf.Max(0.1f, Vector3.Dot(moved - origin, axis) * 2f);
        }

        void EditConeAngle(Vector3 origin, Vector3 forward)
        {
            SerializedProperty angle = serializedObject.FindProperty("angle");
            SerializedProperty radius = serializedObject.FindProperty("radius");
            float reach = Mathf.Max(0.1f, radius.floatValue);
            float half = angle.floatValue * 0.5f;
            Vector3 left = Quaternion.AngleAxis(-half, Vector3.up) * forward;
            Vector3 tangent = Vector3.Cross(Vector3.up, left);
            Vector3 moved = Slider(origin + left * reach, tangent);
            Vector3 direction = moved - origin;
            direction.y = 0f;
            if (direction.sqrMagnitude < 0.0001f)
                return;

            angle.floatValue = Mathf.Clamp(Vector3.Angle(forward, direction) * 2f, 1f, 360f);
        }

        static Vector3 Slider(Vector3 position, Vector3 direction)
        {
            float size = HandleUtility.GetHandleSize(position) * 0.12f;
            return Handles.Slider(position, direction, size, Handles.SphereHandleCap, 0f);
        }

        static Vector3 FlatForward(Transform transform)
        {
            Vector3 forward = transform.forward;
            forward.y = 0f;
            if (forward.sqrMagnitude < 0.0001f)
                forward = Vector3.forward;
            return forward.normalized;
        }
    }
}
