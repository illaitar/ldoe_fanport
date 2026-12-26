// PORTED_CLASS: Assets.Core.Game.Shop.RewardInfo.ShopInboxRewardInfo
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System;
using Assets.Core.Game.Shop.RewardInfo.ShopInboxRewardInfoBuilders;
using Assets.Core.Manager;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Assets.Core.Models.Shop.ShopInboxItem;

namespace Assets.Core.Game.Shop.RewardInfo
{
    public class ShopInboxRewardInfo : RewardInfo<ShopInboxReward>
    {
        // PORTED_RVA: 0x48d2858
        public ShopInboxRewardInfo(GameManager manager, ShopInboxReward reward)
            : base(manager, reward)
        {
        }

        // PORTED_RVA: 0x48d28bc
        protected override void BuildRewardInfo(IArguments innerArguments, bool unfold)
        {
            ShopInboxItemDescription itemDesc = _manager.References.ShopInboxItemsDescription.Items[_reward.StackId];
            ShopInboxItemGroupDescription groupDesc = _manager.References.ShopInboxItemsDescription.Groups[itemDesc.GroupId];
            IShopInboxRewardInfoBuilder builder = CreateBuilder(groupDesc.Type);
            _rewardInfo.Add(builder.Build(_reward));
        }

        // PORTED_RVA: 0x48d2a84
        private IShopInboxRewardInfoBuilder CreateBuilder(string builderType)
        {
            switch (builderType)
            {
                case "pool_gacha":
                    return new ShopInboxPoolGachaRewardInfoBuilder(_manager);
                case "dota_gacha":
                    return new ShopInboxDotaGachaRewardInfoBuilder(_manager);
                case "gacha":
                    return new ShopInboxGachaRewardInfoBuilder(_manager);
                case "abonement":
                    return new ShopInboxAbonementRewardInfoBuilder(_manager);
                case "weapon_stack":
                    return new ShopInboxWeaponStackRewardInfoBuilder(_manager);
                case "guaranteed_rewards_gacha":
                case "hybrid_guaranteed_rewards_gacha":
                case "shop_full_height_gacha":
                    return new ShopInboxGuaranteedRewardsGachaInfoBuilder(_manager);
                case "stack":
                case "kitten_box":
                case "dog":
                case "special_box":
                case "expiring_coupon":
                    return new ShopInboxStackRewardInfoBuilder(_manager);
                default:
                    throw new Exception("No such ShopInboxRewardInfo builder");
            }
        }
    }
}
