// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.ClanExperienceBoostAmount
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Users;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount
{
    public class ClanExperienceBoostAmount : Amount
    {
        // PORTED_RVA: 0x47cc188
        public ClanExperienceBoostAmount(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
        }

        // PORTED_RVA: 0x47cc18c
        protected override double OnGenerate(IEntity entity, IArguments arguments = default)
        {
            return ((Player)entity).Context.SyncModels.ClanMembersModel.ExpBonusModel.ExpBonusCount;
        }
    }
}
