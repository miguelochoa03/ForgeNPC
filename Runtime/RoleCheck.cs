using System;
using UnityEngine;

namespace ForgeNPC
{
    [Serializable]
    public class RoleCheck : BrainCheck
    {
        [Tooltip("Role name on the scene's Role Director.")]
        public string role = "Chase";

        public override string Title => "Role free";
        public override string Explain => "True when the Role Director still has room for this role, or there is no director in the scene.";

        public override string Describe()
        {
            return "role " + role + " is free";
        }

        public override bool Evaluate(NpcAgent agent, float timeInState)
        {
            RoleDirector director = RoleDirector.Instance;
            return director == null || director.HasRoom(role, agent);
        }
    }
}
