// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.BattlePassSelectableRewardsBoxClaimedRequirement
using System.Collections.Generic;
using Assets.Core.Game.Dialogs.Seasons.BattlePass;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class BattlePassSelectableRewardsBoxClaimedRequirement : Requirement
    {
        private readonly string _rarity;

        // PORTED_RVA: 0x474ff44
        public BattlePassSelectableRewardsBoxClaimedRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
            _rarity = descrNode.GetString("rarity", "");
        }

        // PORTED_RVA: 0x474fff8
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            return BattlePassHelper.PlayerStorage.IsRewardBoxClaimed(entity.Context.Player, _rarity);
        }
    }
}
