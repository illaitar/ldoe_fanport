// PORTED_CLASS: Assets.Core.Game.Dialogs.TrophyRoad.Descriptions.TrophyRoadPartVoidSyncRewards
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Game.Shop.RewardInfo;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;

namespace Assets.Core.Game.Dialogs.TrophyRoad.Descriptions
{
    public class TrophyRoadPartVoidSyncRewards : global::Assets.Core.Models.Description.Description, ITrophyRoadSyncRewards
    {
        // PORTED_RVA: 0x4e15724
        public bool ShowSyncFirst => false;

        // PORTED_RVA: 0x4e1572c
        public string ActionId => string.Empty;

        // PORTED_RVA: 0x4e15744
        public IRequirement ClaimedRequirement => Requirement.True;

        // PORTED_RVA: 0x4e15794
        public TrophyRoadPartVoidSyncRewards(IDictionary<string, object> descrNode) : base(string.Empty, descrNode)
        {
        }

        // PORTED_RVA: 0x4e157b8
        public bool ClaimedCheck(GameManager manager)
        {
            return true;
        }

        // PORTED_RVA: 0x4e157c0
        public IEnumerable<SingleRewardInfo> GetRewardsInfo(GameManager manager)
        {
            yield break;
        }
    }
}
