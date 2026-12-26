// PORTED_CLASS: Assets.Core.Game.Shop.RewardInfo.RotationPoolRewardsInfo
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Extensions;
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Manager;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Assets.Core.Models.Shop.Model;

namespace Assets.Core.Game.Shop.RewardInfo
{
    public class RotationPoolRewardsInfo : RewardInfo<RotationPoolRewards>
    {
        private readonly IList<SingleRewardInfo> _additionalRewardsToShow;
        private readonly PoolShopPackModel _defaultShopPackModel;

        // PORTED_RVA: 0x48d0208
        public RotationPoolRewardsInfo(GameManager manager, RotationPoolRewards reward, IArguments arguments)
            : base(manager, reward, arguments)
        {
            if (arguments != null && arguments.ContainsKey("pack_id"))
            {
                string packId = arguments.GetString("pack_id");
                _defaultShopPackModel = _manager.Player.ShopModel.GetPackModel<PoolShopPackModel>(packId);
            }
        }

        // PORTED_RVA: 0x48d03f4
        public RotationPoolRewards GetReward() => _reward;

        // PORTED_RVA: 0x48d03fc
        protected override void BuildRewardInfo(IArguments innerArguments, bool unfold)
        {
            if (_defaultShopPackModel == null)
            {
                return;
            }

            (IReward reward, int index) = _defaultShopPackModel.TryFindNextRewardIndex(_reward);
            if (reward == null || index < 0)
            {
                if (_defaultShopPackModel.State != ShopPackState.Deactivated)
                {
                    _defaultShopPackModel.ActualItemId = string.Empty;
                    _defaultShopPackModel.DeactivatePack();
                    _defaultShopPackModel.SetCurrentReward(null);
                }

                _defaultShopPackModel.SetCurrentIteration(index);
                return;
            }

            _defaultShopPackModel.ActualItemId = GetRewardId(reward);
            _defaultShopPackModel.SetCurrentReward(reward);
            _defaultShopPackModel.CurrentRewardInfo = this;
            BuildRewardsInfo(new IReward[] { reward }, innerArguments, unfold);
            _defaultShopPackModel.SetCurrentIteration(index);
            TryNotifyChangedAvailableRewards();
            if (_defaultShopPackModel.IsChanged)
            {
                _defaultShopPackModel.IsChanged = false;
                SentNextRewardAnalytic();
            }
        }

        // PORTED_RVA: 0x48d0ca8
        public void TryNotifyChangedAvailableRewards()
        {
            bool isLast = GetAvailableRewards() < 2;
            if (_defaultShopPackModel.IsLastReward != isLast)
            {
                _defaultShopPackModel.IsLastReward = isLast;
                _defaultShopPackModel.NotifyChange();
            }
        }

        // PORTED_RVA: 0x48d0dbc
        public int GetAvailableRewards()
        {
            int count = 0;
            for (int i = 0; i < _reward.RewardsCount; i++)
            {
                IReward reward = _reward.GetReward(i);
                if (reward is RequirementReward requirementReward)
                {
                    if (requirementReward.Requirement.Check(_manager.Player))
                    {
                        count++;
                    }
                }
                else
                {
                    count++;
                }
            }

            return count;
        }

        // PORTED_RVA: 0x48d05f8
        private string GetRewardId(IReward reward)
        {
            while (reward != null)
            {
                if (reward is ShopInboxReward shopInboxReward)
                {
                    return shopInboxReward.StackId;
                }

                if (reward is SetBodypartSkinReward bodypartSkinReward)
                {
                    return bodypartSkinReward.SkinStackId;
                }

                if (reward is SetTransportSkinReward transportSkinReward)
                {
                    return transportSkinReward.SkinStackId;
                }

                if (!(reward is RequirementReward requirementReward))
                {
                    break;
                }

                reward = requirementReward.Reward;
            }

            return string.Empty;
        }

        // PORTED_RVA: 0x48d0744
        private void BuildRewardsInfo(IList<IReward> rewards, IArguments innerArguments, bool unfold)
        {
            foreach (IReward reward in rewards)
            {
                IRewardInfo info = FactoryManager.Factory.Build<IRewardInfo>(reward.Type, _manager, reward, innerArguments);
                _rewardInfo.AddRange(info.ExctractInfo(unfold));
            }
        }

        // PORTED_RVA: 0x48d0d00
        private void SentNextRewardAnalytic()
        {
            _manager.AnalyticsManager.CustomTrack(
                true,
                true,
                "market_2",
                "rotation_appear",
                _defaultShopPackModel.ActualItemId,
                (int)_defaultShopPackModel.ActualPrice,
                _defaultShopPackModel.Description.Id);
        }
    }
}
