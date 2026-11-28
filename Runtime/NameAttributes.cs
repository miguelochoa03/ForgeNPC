using UnityEngine;

namespace ForgeNPC
{
    /// <summary>Marks a string field as the name of a place on the NPC. The inspector offers the known names.</summary>
    public class PlaceNameAttribute : PropertyAttribute
    {
    }

    /// <summary>Marks a string field as the name of a sensor on the NPC. The inspector offers the known names.</summary>
    public class SensorNameAttribute : PropertyAttribute
    {
    }
}
