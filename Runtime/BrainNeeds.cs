using System.Collections.Generic;

namespace ForgeNPC
{
    /// <summary>
    /// What a route expects to find on the NPC that runs it. Steps and checks fill this in,
    /// and the inspector turns it into place slots and "missing" hints.
    /// </summary>
    public class BrainNeeds
    {
        public readonly List<string> places = new List<string>();
        public readonly List<string> sensors = new List<string>();
        public readonly List<string> signals = new List<string>();
        public bool health;
        public bool clock;
        public bool speech;
        public bool awareness;

        public void Clear()
        {
            places.Clear();
            sensors.Clear();
            signals.Clear();
            health = false;
            clock = false;
            speech = false;
            awareness = false;
        }

        public void Place(string name)
        {
            Add(places, name);
        }

        public void Sensor(string name)
        {
            Add(sensors, name);
        }

        public void Signal(string name)
        {
            Add(signals, name);
        }

        static void Add(List<string> list, string name)
        {
            if (!string.IsNullOrEmpty(name) && !list.Contains(name))
                list.Add(name);
        }
    }
}
