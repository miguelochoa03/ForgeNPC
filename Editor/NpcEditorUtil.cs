using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Object = UnityEngine.Object;

namespace ForgeNPC
{
    static class NpcEditorUtil
    {
        static readonly Color PlaceColor = new Color(1f, 0.55f, 0.15f);

        public static Transform Marker(NpcAgent near, string name, Vector3 worldPosition)
        {
            GameObject marker = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            marker.name = name;
            Undo.RegisterCreatedObjectUndo(marker, "Create place");
            if (near.transform.parent != null)
                marker.transform.SetParent(near.transform.parent, true);

            float ground = worldPosition.y;
            if (Physics.Raycast(near.transform.position, Vector3.down, out RaycastHit hit, 50f, ~0, QueryTriggerInteraction.Ignore))
                ground = hit.point.y;

            marker.transform.position = new Vector3(worldPosition.x, ground + 0.05f, worldPosition.z);
            marker.transform.localScale = new Vector3(0.45f, 0.05f, 0.45f);
            Object.DestroyImmediate(marker.GetComponent<Collider>());

            Renderer renderer = marker.GetComponent<Renderer>();
            if (renderer != null)
            {
                Shader shader = Shader.Find("Universal Render Pipeline/Lit");
                if (shader == null)
                    shader = Shader.Find("Standard");
                if (shader != null)
                {
                    Material material = new Material(shader) { name = name, color = PlaceColor };
                    if (material.HasProperty("_BaseColor"))
                        material.SetColor("_BaseColor", PlaceColor);
                    renderer.sharedMaterial = material;
                }
            }

            return marker.transform;
        }

        public static DayClock EnsureDayClock()
        {
            DayClock clock = Object.FindAnyObjectByType<DayClock>();
            if (clock != null)
                return clock;

            GameObject go = new GameObject("Day Clock");
            Undo.RegisterCreatedObjectUndo(go, "Create Day Clock");
            clock = go.AddComponent<DayClock>();
            clock.dayLengthSeconds = 120f;
            clock.startHour = 8f;
            return clock;
        }

        public static void Touch(NpcAgent agent)
        {
            EditorUtility.SetDirty(agent);
            if (PrefabUtility.IsPartOfPrefabInstance(agent))
                PrefabUtility.RecordPrefabInstancePropertyModifications(agent);
            if (!Application.isPlaying && agent.gameObject.scene.IsValid())
                EditorSceneManager.MarkSceneDirty(agent.gameObject.scene);
        }
    }
}
