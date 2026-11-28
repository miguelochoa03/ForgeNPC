using UnityEngine;

namespace ForgeNPC
{
    public static class SensorScan
    {
        public static bool TryFind(
            Vector3 origin,
            Vector3 forward,
            Quaternion rotation,
            float reach,
            SensorShape shape,
            float radius,
            float angleDegrees,
            Vector3 boxSize,
            float height,
            bool lineOfSight,
            bool onlyNpcTargets,
            LayerMask layers,
            LayerMask blockers,
            Transform self,
            Collider[] buffer,
            out Vector3 point,
            out Transform target)
        {
            point = default;
            target = null;
            if (buffer == null || buffer.Length == 0 || reach <= 0f)
                return false;

            int count = Physics.OverlapSphereNonAlloc(
                origin,
                reach,
                buffer,
                layers,
                QueryTriggerInteraction.Ignore);

            float best = float.MaxValue;
            bool found = false;
            for (int i = 0; i < count; i++)
            {
                Collider col = buffer[i];
                buffer[i] = null;
                if (col == null)
                    continue;

                Transform hit = col.transform;
                if (hit == self || hit.IsChildOf(self))
                    continue;

                NpcTarget marker = hit.GetComponentInParent<NpcTarget>();
                if (onlyNpcTargets && (marker == null || !marker.enabled))
                    continue;

                Vector3 center = col.bounds.center;
                if (!Contains(shape, origin, rotation, forward, center, radius, angleDegrees, boxSize, height))
                    continue;
                if (lineOfSight && Blocked(origin, center, hit, blockers))
                    continue;

                float sqr = (center - origin).sqrMagnitude;
                if (sqr >= best)
                    continue;

                best = sqr;
                point = center;
                target = marker != null ? marker.transform : hit;
                found = true;
            }

            return found;
        }

        public static bool Contains(
            SensorShape shape,
            Vector3 origin,
            Quaternion rotation,
            Vector3 forward,
            Vector3 point,
            float radius,
            float angleDegrees,
            Vector3 boxSize,
            float height)
        {
            Vector3 delta = point - origin;
            switch (shape)
            {
                case SensorShape.Cone:
                    return delta.sqrMagnitude <= radius * radius && WithinAngle(forward, delta, angleDegrees);
                case SensorShape.Box:
                    Vector3 localBox = Quaternion.Inverse(rotation) * delta;
                    Vector3 half = boxSize * 0.5f;
                    return Mathf.Abs(localBox.x) <= half.x
                        && Mathf.Abs(localBox.y) <= half.y
                        && Mathf.Abs(localBox.z) <= half.z;
                case SensorShape.Cylinder:
                    Vector3 localCyl = Quaternion.Inverse(rotation) * delta;
                    float flat = localCyl.x * localCyl.x + localCyl.z * localCyl.z;
                    return flat <= radius * radius && Mathf.Abs(localCyl.y) <= height * 0.5f;
                default:
                    return delta.sqrMagnitude <= radius * radius;
            }
        }

        static bool WithinAngle(Vector3 forward, Vector3 delta, float angleDegrees)
        {
            delta.y = 0f;
            forward.y = 0f;
            if (delta.sqrMagnitude < 0.0001f || forward.sqrMagnitude < 0.0001f)
                return true;

            return Vector3.Angle(forward, delta) <= angleDegrees * 0.5f;
        }

        static bool Blocked(Vector3 from, Vector3 to, Transform target, LayerMask blockers)
        {
            Vector3 delta = to - from;
            float distance = delta.magnitude;
            if (distance < 0.05f)
                return false;

            if (!Physics.Raycast(from, delta / distance, out RaycastHit hit, distance, blockers, QueryTriggerInteraction.Ignore))
                return false;

            Transform hitTransform = hit.transform;
            return hitTransform != target && !hitTransform.IsChildOf(target) && !target.IsChildOf(hitTransform);
        }
    }
}
