using System;
using UnityEngine;

namespace ForgeNPC
{
    [Serializable]
    public class ClaimRoleStep : BrainStep
    {
        public string role = "Chase";

        public override string Title => "Claim role";
        public override string Explain => "Take a named role from the Role Director in the scene. If the role is full, the claim fails.";

        public override void Begin(NpcAgent agent)
        {
            RoleDirector director = RoleDirector.Instance;
            if (director == null)
            {
                agent.clock.flag = true;
                return;
            }

            agent.clock.flag = director.TryClaim(role, agent);
            if (!agent.clock.flag)
                agent.SetStatus("Role " + role + " is full");
        }

        public override bool Tick(NpcAgent agent)
        {
            return true;
        }
    }
}
