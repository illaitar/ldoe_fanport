// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Labels.ConditionLabel
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Labels
{
    public class ConditionLabel : ILabel
    {
        // PORTED_RVA: 0x466ff28
        public IRequirement Requirement { get; }

        // PORTED_RVA: 0x466ff30
        public ILabel TrueLabel { get; }

        // PORTED_RVA: 0x466ff38
        public ILabel FalseLabel { get; }

        // PORTED_RVA: 0x466ff40
        public ConditionLabel(IDictionary<string, object> descrNode)
        {
            IDictionary<string, object> node = descrNode.GetNode("requirement");
            Requirement = FactoryManager.Factory.Build<IRequirement>(node.GetString("type"), node);
            TrueLabel = FactoryManager.Factory.Build<ILabel>(descrNode.GetValue("true_label"));
            FalseLabel = FactoryManager.Factory.Build<ILabel>(descrNode.GetValue("false_label"));
        }

        // PORTED_RVA: 0x4670278
        public string GetLabel(IEntity entity, IArguments arguments = default)
        {
            if (Requirement.Check(entity, arguments))
            {
                return TrueLabel.GetLabel(entity, arguments);
            }

            return FalseLabel.GetLabel(entity, arguments);
        }
    }
}
