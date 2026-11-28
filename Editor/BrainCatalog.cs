using System;
using System.Collections.Generic;
using UnityEditor;

namespace ForgeNPC
{
    /// <summary>
    /// Finds every step, check, and sensor type in the project, including ones a user wrote.
    /// The inspector menus are built from this, so a new class needs no registration.
    /// </summary>
    static class BrainCatalog
    {
        public readonly struct Entry
        {
            public readonly string label;
            public readonly string explain;
            public readonly Type type;

            public Entry(string label, Type type, string explain)
            {
                this.label = label;
                this.type = type;
                this.explain = explain;
            }
        }

        static Entry[] _steps;
        static Entry[] _checks;
        static Entry[] _sensors;

        public static Entry[] Steps => _steps ?? (_steps = BuildPieces(typeof(BrainStep)));
        public static Entry[] Checks => _checks ?? (_checks = BuildPieces(typeof(BrainCheck)));
        public static Entry[] Sensors => _sensors ?? (_sensors = BuildSensors());

        static Entry[] BuildPieces(Type baseType)
        {
            List<Entry> entries = new List<Entry>();
            foreach (Type type in TypeCache.GetTypesDerivedFrom(baseType))
            {
                if (type.IsAbstract || type.IsGenericTypeDefinition || type.GetConstructor(Type.EmptyTypes) == null)
                    continue;

                object instance = Activator.CreateInstance(type);
                string label = type.Name;
                string explain = "";
                if (instance is BrainStep step)
                {
                    label = step.Title;
                    explain = step.Explain;
                }
                else if (instance is BrainCheck check)
                {
                    label = check.Title;
                    explain = check.Explain;
                }

                entries.Add(new Entry(label, type, explain));
            }

            entries.Sort((a, b) => string.Compare(a.label, b.label, StringComparison.OrdinalIgnoreCase));
            return entries.ToArray();
        }

        static Entry[] BuildSensors()
        {
            List<Entry> entries = new List<Entry>();
            foreach (Type type in TypeCache.GetTypesDerivedFrom<NpcSensor>())
            {
                if (type.IsAbstract || type.IsGenericTypeDefinition)
                    continue;

                entries.Add(new Entry(ObjectNames.NicifyVariableName(type.Name), type, ""));
            }

            entries.Sort((a, b) => string.Compare(a.label, b.label, StringComparison.OrdinalIgnoreCase));
            return entries.ToArray();
        }
    }
}
