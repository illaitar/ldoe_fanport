// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.HasFriendsRequirement
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Users;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class HasFriendsRequirement : Requirement
    {
        // PORTED_RVA: 0x47626fc
        public HasFriendsRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
        }

        // PORTED_RVA: 0x4762764
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            return ((Player)entity).Context.SyncModels.FriendsModel.Count > 0;
        }
    }
}
