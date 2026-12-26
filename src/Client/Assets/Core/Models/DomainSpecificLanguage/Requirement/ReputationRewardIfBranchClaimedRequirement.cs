// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.ReputationRewardIfBranchClaimedRequirement
using System.Collections.Generic;
using Assets.Core.Game.Dialogs.OverlayDialogs.Reputation;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public sealed class ReputationRewardIfBranchClaimedRequirement : Requirement
    {
        // PORTED_RVA: 0x47751cc
        public string ReputationId { get; }

        // PORTED_RVA: 0x47751d4
        public int LevelIndex { get; }

        // PORTED_RVA: 0x47751dc
        public ReputationRewardIfBranchClaimedRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
            ReputationId = descrNode.GetString("reputation_id", "");
            LevelIndex = descrNode.GetInt("level_index", 0);
        }

        // PORTED_RVA: 0x47752bc
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            ReputationModel model = entity.Context.Player.EventModelStorage.GetModel<ReputationModel>(ReputationId);
            return model != null && model.IsRegularRewardIfBranchClaimedAtLevel(LevelIndex);
        }
    }
}
