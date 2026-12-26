// PORTED_CLASS: Client.Models.Resources.Behaviour.StackingStatBehaviourDescription
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.Identified;
using Assets.Core.Models.Resources;
using Extensions;

namespace Client.Models.Resources.Behaviour
{
    public sealed class StackingStatBehaviourDescription : Description, IStatBehaviourDescription, IDescription, IIdentified
    {
        // PORTED_RVA: 0x4b2d538
        public string EffectId { get; }
        // PORTED_RVA: 0x4b2d540
        public double[] Thresholds { get; }
        // PORTED_RVA: 0x4b2d548
        public int DangerousStackLevel { get; }
        // PORTED_RVA: 0x4b2d550
        public IRequirement LockCompletedStacksRequirement { get; }

        // PORTED_RVA: 0x4b2d558
        public StackingStatBehaviourDescription(IDictionary<string, object> descrNode)
            : base(descrNode.GetString("type", string.Empty), descrNode)
        {
            EffectId = descrNode.GetString("effect_id", string.Empty);
            Thresholds = descrNode.GetDoubleList("thresholds").ToArray();
            DangerousStackLevel = descrNode.GetInt("dangerous_stack_level", 0);
            LockCompletedStacksRequirement = BuildTypedDescription<IRequirement>(descrNode.TryGetNode("lock_completed_stacks_requirement"));
        }

        // PORTED_RVA: 0x4b2d6f0
        public IStatBehaviour BuildBehaviour(IResource resource, IDictionary<string, object> initNode, IReadOnlyArguments arguments)
        {
            return new StackingStatBehaviour(resource, this, initNode);
        }
    }
}
