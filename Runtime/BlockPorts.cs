using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

namespace ForgeNPC
{
    /// <summary>
    /// A value this block reads. Shown as an input port. If nothing is connected, the field value is used.
    /// </summary>
    [AttributeUsage(AttributeTargets.Field)]
    public class BlockInputAttribute : Attribute
    {
    }

    /// <summary>
    /// A value this block writes for other blocks to read. Shown as an output port.
    /// </summary>
    [AttributeUsage(AttributeTargets.Field)]
    public class BlockOutputAttribute : Attribute
    {
    }

    public struct BlockPort
    {
        public string name;
        public Type type;
        public bool isInput;
    }

    /// <summary>
    /// Turns a programmer's action or condition class into ports. The package draws and runs them.
    /// Public fields without these attributes are settings, edited on the node, not wired.
    /// </summary>
    public static class BlockPorts
    {
        static readonly Dictionary<Type, BlockPort[]> Cache = new Dictionary<Type, BlockPort[]>();

        public static BlockPort[] Of(object block)
        {
            if (block == null)
                return Array.Empty<BlockPort>();

            Type type = block.GetType();
            if (Cache.TryGetValue(type, out BlockPort[] ports))
                return ports;

            var list = new List<BlockPort>();
            FieldInfo[] fields = type.GetFields(BindingFlags.Instance | BindingFlags.Public);
            for (int i = 0; i < fields.Length; i++)
            {
                FieldInfo field = fields[i];
                bool input = field.GetCustomAttribute<BlockInputAttribute>() != null;
                bool output = field.GetCustomAttribute<BlockOutputAttribute>() != null;
                if (!input && !output)
                    continue;

                list.Add(new BlockPort
                {
                    name = field.Name,
                    type = field.FieldType,
                    isInput = input
                });
            }

            ports = list.ToArray();
            Cache[type] = ports;
            return ports;
        }

        public static void ApplyInputs(NpcAgent agent, BrainState state, int stepIndex, BrainStep target)
        {
            if (agent == null || state == null || target == null || state.data == null)
                return;

            for (int i = 0; i < state.data.Length; i++)
            {
                DataLink link = state.data[i];
                if (link.toKind != 0 || link.toIndex != stepIndex || string.IsNullOrEmpty(link.toPort))
                    continue;

                object source = Source(state, link);
                if (source == null)
                    continue;

                FieldInfo from = source.GetType().GetField(link.fromPort);
                if (from == null)
                    continue;

                agent.SetInput(stepIndex, link.toPort, from.GetValue(source));
            }
        }

        static object Source(BrainState state, DataLink link)
        {
            if (link.fromKind == 0)
                return state.steps != null && link.fromIndex >= 0 && link.fromIndex < state.steps.Length
                    ? state.steps[link.fromIndex]
                    : null;

            return state.checks != null && link.fromIndex >= 0 && link.fromIndex < state.checks.Length
                ? state.checks[link.fromIndex]
                : null;
        }
    }

    [Serializable]
    public struct FlowLink
    {
        public int fromStep;
        public int toStep;
    }

    [Serializable]
    public struct DataLink
    {
        public int fromKind;
        public int fromIndex;
        public string fromPort;
        public int toKind;
        public int toIndex;
        public string toPort;
    }
}
