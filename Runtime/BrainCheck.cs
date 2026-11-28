using System;
using UnityEngine;

namespace ForgeNPC
{
    /// <summary>
    /// The condition on a reaction. To add a new kind, subclass this, mark it [Serializable],
    /// and it appears in the "Add reaction" menu. A check only reads; it must not change the NPC.
    /// </summary>
    [Serializable]
    public abstract class BrainCheck
    {
        public abstract string Title { get; }

        /// <summary>Shown when the pointer rests on this choice in the Add reaction menu.</summary>
        public virtual string Explain => Describe();

        /// <summary>A short phrase for the debugger, such as "Hearing has a target".</summary>
        public virtual string Describe()
        {
            return Title;
        }

        public abstract bool Evaluate(NpcAgent agent, float timeInState);

        public virtual void CollectNeeds(BrainNeeds needs)
        {
        }
    }
}
