// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition.VarNodeConditionDescription
using System.Collections.Generic;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition
{
    public class VarNodeConditionDescription : VarNodeConditionDescriptionBase<VarNodeCondition>
    {
        // PORTED_RVA: 0x46cbb8c
        public VarNodeConditionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }
    }
}
