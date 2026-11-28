using System.Collections.Generic;
using UnityEngine;

namespace ForgeNPC
{
    /// <summary>
    /// Caps how many NPCs may hold a named role at once. Put one in the scene so five guards
    /// do not all chase the same visitor.
    /// </summary>
    [AddComponentMenu("ForgeNPC/Role Director")]
    public class RoleDirector : MonoBehaviour
    {
        public static RoleDirector Instance { get; private set; }

        [System.Serializable]
        public class Cap
        {
            public string role = "Chase";
            public int max = 1;
        }

        public Cap[] caps =
        {
            new Cap { role = "Chase", max = 1 },
            new Cap { role = "Investigate", max = 1 }
        };

        readonly Dictionary<string, HashSet<int>> _holders = new Dictionary<string, HashSet<int>>();

        void OnEnable()
        {
            Instance = this;
        }

        void OnDisable()
        {
            if (Instance == this)
                Instance = null;
            _holders.Clear();
        }

        public bool Holds(string role, NpcAgent agent)
        {
            return !string.IsNullOrEmpty(role)
                && agent != null
                && _holders.TryGetValue(role, out HashSet<int> set)
                && set.Contains(agent.RuntimeId);
        }

        public bool HasRoom(string role, NpcAgent agent)
        {
            if (string.IsNullOrEmpty(role) || agent == null)
                return false;
            if (Holds(role, agent))
                return true;
            if (!_holders.TryGetValue(role, out HashSet<int> set))
                return MaxFor(role) > 0;
            return set.Count < MaxFor(role);
        }

        public bool TryClaim(string role, NpcAgent agent)
        {
            if (!HasRoom(role, agent))
                return false;

            if (!_holders.TryGetValue(role, out HashSet<int> set))
            {
                set = new HashSet<int>();
                _holders[role] = set;
            }

            set.Add(agent.RuntimeId);
            return true;
        }

        public void Release(string role, NpcAgent agent)
        {
            if (string.IsNullOrEmpty(role) || agent == null)
                return;
            if (_holders.TryGetValue(role, out HashSet<int> set))
                set.Remove(agent.RuntimeId);
        }

        public void ReleaseAll(NpcAgent agent)
        {
            if (agent == null)
                return;

            int id = agent.RuntimeId;
            foreach (KeyValuePair<string, HashSet<int>> pair in _holders)
                pair.Value.Remove(id);
        }

        int MaxFor(string role)
        {
            if (caps == null)
                return int.MaxValue;

            for (int i = 0; i < caps.Length; i++)
            {
                if (caps[i] != null && caps[i].role == role)
                    return Mathf.Max(0, caps[i].max);
            }

            return int.MaxValue;
        }
    }
}
