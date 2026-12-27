// PORTED_CLASS: Assets.Core.Game.Dialogs.TrophyRoad.Descriptions.TrophyRoadPartSyncRewards
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Game.Shop.RewardInfo;
using Assets.Core.Game.SyncRewardInfo;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Extensions;
using Models.SyncActions;

namespace Assets.Core.Game.Dialogs.TrophyRoad.Descriptions
{
    public class TrophyRoadPartSyncRewards : global::Assets.Core.Models.Description.Description, ITrophyRoadSyncRewards
    {
        // PORTED_RVA: 0x4e14e78
        public bool ShowSyncFirst { get; }

        // PORTED_RVA: 0x4e14e80
        public string ActionId { get; }

        // PORTED_RVA: 0x4e14e88
        public IRequirement ClaimedRequirement { get; }

        // PORTED_RVA: 0x4e14e90
        public TrophyRoadPartSyncRewards(IDictionary<string, object> descrNode) : base(string.Empty, descrNode)
        {
            ShowSyncFirst = descrNode.GetBool("show_sync_first", false);
            ActionId = descrNode.GetString("action", string.Empty);
            ClaimedRequirement = BuildTypedDescription<IRequirement>(descrNode.TryGetNode("claimed_requirement"));
        }

        // PORTED_RVA: 0x4e14fc4
        public bool ClaimedCheck(GameManager manager)
        {
            return ClaimedRequirement.Check(manager.Player, manager.EntityContext.Arguments);
        }

        // PORTED_RVA: 0x4e150a0
        public IEnumerable<SingleRewardInfo> GetRewardsInfo(GameManager manager)
        {
            ISyncAction syncAction = manager.Player.Context.SyncModels.UserEntities.UserEntity.Context.References.Get<ISyncAction>("actions")[ActionId];
            return FactoryManager.Factory.Build<ISyncRewardInfo>(syncAction.Reward.Type, manager.EntityContext, syncAction.Reward, manager.EntityContext.Arguments).GetInfo();
        }
    }
}
