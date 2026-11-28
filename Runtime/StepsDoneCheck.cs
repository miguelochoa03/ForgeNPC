using System;

namespace ForgeNPC
{
    [Serializable]
    public class StepsDoneCheck : BrainCheck
    {
        public override string Title => "Steps finished";
        public override string Explain => "True after the step list in this state has run through to the end.";

        public override string Describe()
        {
            return "the steps finished";
        }

        public override bool Evaluate(NpcAgent agent, float timeInState)
        {
            return agent.LoopsInState > 0;
        }
    }
}
