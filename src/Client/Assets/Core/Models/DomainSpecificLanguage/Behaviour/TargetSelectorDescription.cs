// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TargetSelectorDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour
{
    public abstract class TargetSelectorDescription : ITargetSelectorDescription, global::Core.Models.Typed.ITyped
    {
        // PORTED_RVA: 0x467e26c
        public string Type { get; private set; }

        // PORTED_RVA: 0x4678358
        protected TargetSelectorDescription(IDictionary<string, object> descrNode)
        {
            Type = descrNode.GetString("type", "");
        }
    }
}
