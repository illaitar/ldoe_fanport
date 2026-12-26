// PORTED_CLASS: Assets.Core.Game.Battle.BehaviourNodeTaskDescription
using System.Collections.Generic;
using Assets.Core.Factory;
using Extensions;

namespace Assets.Core.Game.Battle
{
    public class BehaviourNodeTaskDescription : BehaviourNodeDescription
    {
        public readonly List<IBehaviourActionDescription> Tasks;

        // PORTED_RVA: 0x4a4533c
        public BehaviourNodeTaskDescription(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            IList<object> tasksArray = descrNode.GetArray("tasks");
            Tasks = new List<IBehaviourActionDescription>();
            for (int i = 0; i < tasksArray.Count; i++)
            {
                IDictionary<string, object> node = (IDictionary<string, object>)tasksArray[i];
                Tasks.Add(FactoryManager.Factory.Build<IBehaviourActionDescription>(node.GetString("type", ""), node));
            }
        }

        // PORTED_RVA: 0x4a456dc
        protected override bool OnRun(BehaviourTreeContext treeContext)
        {
            foreach (IBehaviourActionDescription task in Tasks)
            {
                if (!task.IsRepeat && treeContext.ContainsPrevRun(this))
                {
                    continue;
                }

                if (!task.Do(treeContext.Player))
                {
                    treeContext.AddNodeStatus(this, BehaviourNodeStatus.Failure);
                    return false;
                }
            }

            treeContext.AddNodeStatus(this, BehaviourNodeStatus.Success);
            return true;
        }
    }
}
