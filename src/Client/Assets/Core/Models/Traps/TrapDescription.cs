// PORTED_CLASS: Assets.Core.Models.Traps.TrapDescription
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Extensions;

namespace Assets.Core.Models.Traps
{
    public class TrapDescription : global::Assets.Core.Models.Description.Description
    {
        public IRequirement TargetEnterRequirement { get; }
        public IAmount Damage { get; }

        // PORTED_RVA: 0x5b80974
        public TrapDescription(string id, IDictionary<string, object> descrNode) : base(id, descrNode)
        {
            TargetEnterRequirement = BuildTypedDescription<IRequirement>(descrNode.TryGetNode("target_enter_requirement"));
            Damage = FactoryManager.Factory.Build<IAmount>(descrNode.GetValue("damage", (object)0));
        }
    }
}
