// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.IsParticipateInTournamentRequirement
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public sealed class IsParticipateInTournamentRequirement : Requirement
    {
        // PORTED_RVA: 0x4767300
        public IsParticipateInTournamentRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
        }

        // PORTED_RVA: 0x4767364
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            return entity.Context.SyncModels.Tournaments.IsAnyDistributed();
        }
    }
}
