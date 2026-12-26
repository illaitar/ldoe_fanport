// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition.VarPeriodNodeConditionDescription
using System.Collections.Generic;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition
{
    public class VarPeriodNodeConditionDescription : BehaviourNodeConditionDescription<VarPeriodNodeCondition>
    {
        // PORTED_RVA: 0x46cbd44
        public string Key { get; }

        // PORTED_RVA: 0x46cbd4c
        public IAmount Period { get; }

        // PORTED_RVA: 0x46cbd54
        public VarPeriodNodeConditionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Key = descrNode.GetString("key", string.Empty);
            Period = BuildTypedDescription<IAmount>(new object[] { descrNode.GetValue("period", 0.0) });
        }
    }
}
