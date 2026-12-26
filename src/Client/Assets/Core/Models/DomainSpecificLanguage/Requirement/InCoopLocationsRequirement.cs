// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.InCoopLocationsRequirement
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public sealed class InCoopLocationsRequirement : Requirement
    {
        // PORTED_RVA: 0x4763840
        public InCoopLocationsRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
        }

        // PORTED_RVA: 0x47638a8
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            return entity.Context.SyncModels.BattleModel.InCoopPartyBattle;
        }
    }
}
