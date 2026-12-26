// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.CommonInventoryRequirement.CommonInventoryCheckers.HasStackInventoryChecker
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Identified;
using Core.Models.Typed;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement.CommonInventoryRequirement.CommonInventoryCheckers
{
    public class HasStackInventoryChecker : TypedDescription, ICommonInventoryChecker, ITypedDescription, IDescription, IIdentified, ITyped
    {
        // PORTED_RVA: 0x4781aec
        public HasStackInventoryChecker(IDictionary<string, object> descrNode) : base(string.Empty, descrNode)
        {
        }

        // PORTED_RVA: 0x4781b10
        public bool Check(IEntity entity, IEnumerable<InventoryStackContext> stacks)
        {
            return stacks.Any();
        }
    }
}
