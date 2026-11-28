using System;
using UnityEngine;

namespace ForgeNPC
{
    public enum StepAim
    {
        Place,
        Sensor
    }

    public enum MoveMode
    {
        Straight,
        NavMesh,
        NavMeshIfBlocked
    }

    /// <summary>How one moving step travels. Each step keeps its own.</summary>
    [Serializable]
    public struct StepMotion
    {
        public float speed;
        public MoveMode movement;

        public static StepMotion Walking => new StepMotion { speed = 2.5f, movement = MoveMode.Straight };
    }

    public struct StepClock
    {
        public float startedAt;
        public Vector3 point;
        public bool hasPoint;
        public bool flag;
    }

    /// <summary>
    /// One thing an NPC does inside a state. To add a new kind, subclass this, mark it
    /// [Serializable], and it appears in the "Add step" menu.
    /// A step lives on a shared route asset, so it must not store anything about one NPC.
    /// Keep per-NPC progress in <see cref="NpcAgent.clock"/>, which is reset before Begin.
    /// </summary>
    [Serializable]
    public abstract class BrainStep
    {
        public abstract string Title { get; }

        /// <summary>Shown when the pointer rests on this choice in the Add step menu.</summary>
        public virtual string Explain => "";

        public virtual void Begin(NpcAgent agent)
        {
        }

        /// <summary>Runs every frame while this step is active. Return true when the step is finished.</summary>
        public abstract bool Tick(NpcAgent agent);

        /// <summary>Report the place names, sensor names, and components this step relies on.</summary>
        public virtual void CollectNeeds(BrainNeeds needs)
        {
        }
    }
}
