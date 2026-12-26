// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.HasClanRequirement
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Users;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class HasClanRequirement : Requirement
    {
        // PORTED_RVA: 0x4762524
        public HasClanRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
        }

        // PORTED_RVA: 0x476258c
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            return ((Player)entity).Context.SyncModels.UserModel.HasClan;
        }
    }
}
