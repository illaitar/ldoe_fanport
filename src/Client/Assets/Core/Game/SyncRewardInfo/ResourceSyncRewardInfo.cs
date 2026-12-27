// PORTED_CLASS: Assets.Core.Game.SyncRewardInfo.ResourceSyncRewardInfo
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using Assets.Core.Game.Shop.ResourceViewDescriptions;
using Assets.Core.Game.Shop.RewardInfo;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Models.Rewards;

namespace Assets.Core.Game.SyncRewardInfo
{
    public class ResourceSyncRewardInfo : SyncRewardInfo<ResourceReward>
    {
        // PORTED_RVA: 0x480dddc
        public ResourceSyncRewardInfo(global::Assets.Core.Models.Entity.EntityContext context, ResourceReward reward, IArguments innerArguments = default)
            : base(context, reward, innerArguments ?? context.Arguments)
        {
        }

        // PORTED_RVA: 0x480de4c
        public override IEnumerable<IRewardResult> GetRewardResults()
        {
            global::Models.Rewards.EntityContext rewardContext = new global::Models.Rewards.EntityContext(
                _context.SyncContext.SyncGameManager.Models.UserEntities.UserEntity,
                new Random());
            float amount = _reward.Amount.Get(rewardContext);
            yield return new SyncResourceRewardResult("sync_resource", _reward.ResourceId, (int)amount);
        }

        // PORTED_RVA: 0x480df00
        protected override IEnumerable<SingleRewardInfo> BuildRewardInfo()
        {
            ServerResourceViewDescription view = _context.References.ServerResourceViewDescriptions[_reward.ResourceId];
            global::Models.Rewards.EntityContext rewardContext = new global::Models.Rewards.EntityContext(
                _context.SyncContext.SyncGameManager.Models.UserEntities.UserEntity,
                new Random());
            float amount = _reward.Amount.Get(rewardContext);
            yield return new SingleRewardInfo(
                view.Id,
                view.Icon,
                amount,
                view.Name,
                view.Description,
                view.Material,
                true,
                view.AmountFormatter);
        }
    }
}
