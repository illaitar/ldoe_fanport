// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.ReputationLevelRequirement
using System.Collections.Generic;
using Assets.Core.Game.Dialogs.OverlayDialogs.Reputation;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public sealed class ReputationLevelRequirement : Requirement
    {
        // PORTED_RVA: 0x4774c64
        public string ReputationId { get; }

        // PORTED_RVA: 0x4774c6c
        public IAmount Level { get; }

        // PORTED_RVA: 0x4774c74
        public ReputationLevelRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
            ReputationId = descrNode.GetString("reputation_id", "");
            Level = BuildDescription<IAmount>(descrNode.GetValue<object>("level"));
        }

        // PORTED_RVA: 0x4774e40
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            ReputationModel model = entity.Context.Player.EventModelStorage.GetModel<ReputationModel>(ReputationId);
            return model.ReputationLevelResource.AvailableLevelIndex >= Level.Generate(entity, arguments);
        }
    }
}
