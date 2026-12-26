// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.ReputationPremiumRequirement
using System.Collections.Generic;
using Assets.Core.Game.Dialogs.OverlayDialogs.Reputation;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public sealed class ReputationPremiumRequirement : Requirement
    {
        // PORTED_RVA: 0x4775030
        public string ReputationId { get; }

        // PORTED_RVA: 0x4775038
        public ReputationPremiumRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
            ReputationId = descrNode.GetString("reputation_id", "");
        }

        // PORTED_RVA: 0x47750e8
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            return entity.Context.Player.EventModelStorage.GetModel<ReputationModel>(ReputationId).HasPremium;
        }
    }
}
