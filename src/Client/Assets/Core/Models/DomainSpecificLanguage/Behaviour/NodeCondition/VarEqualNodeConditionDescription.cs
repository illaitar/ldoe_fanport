// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition.VarEqualNodeConditionDescription
using System.Collections.Generic;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition
{
    public class VarEqualNodeConditionDescription : VarNodeConditionDescriptionBase<VarEqualNodeCondition>
    {
        // PORTED_RVA: 0x46cba64
        public VarEqualNodeConditionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }
    }
}
