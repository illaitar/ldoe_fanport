// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.CoopPartyMembersAmount
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount
{
    public sealed class CoopPartyMembersAmount : Amount
    {
        // PORTED_RVA: 0x47ccd20
        public CoopPartyMembersAmount(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
        }

        // PORTED_RVA: 0x47ccd24
        protected override double OnGenerate(IEntity entity, IArguments arguments = default)
        {
            if (!entity.Context.SyncModels.UserEntities.UserEntity.Party.InParty)
            {
                return 0.0;
            }
            return entity.Context.SyncModels.UserEntities.UserTempEntity.PartyMembers.PartyMembers.Count();
        }
    }
}
