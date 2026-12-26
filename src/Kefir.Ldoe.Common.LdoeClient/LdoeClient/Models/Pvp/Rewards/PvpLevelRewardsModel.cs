// PORTED_CLASS: LdoeClient.Models.Pvp.Rewards.PvpLevelRewardsModel
using System;
using System.Collections.Generic;
using System.Linq;
using LdoeClient.Models.Pvp.Rewards.Items;
using Models.Model.PvpRewardsLineReward;

namespace LdoeClient.Models.Pvp.Rewards
{
    public abstract class PvpLevelRewardsModel : IPvpLevelRewardsModel
    {
        // PORTED_RVA: 0x897a5c4
        // PORTED_RVA: 0x897a660
        public event Action StateChanged;

        // PORTED_RVA: 0x897a6fc
        // PORTED_RVA: 0x897a798
        public event Action Achieved;

        public abstract int Level { get; }
        public abstract bool IsInfinite { get; }
        public abstract float Progress { get; }
        public abstract RewardState State { get; }

        // PORTED_RVA: 0x897a8e8
        public IEnumerable<IPvpRewardItemModel> LevelRewards { get; }

        // PORTED_RVA: 0x897a8f0
        public int Count { get; }

        // PORTED_RVA: 0x8978b3c
        protected PvpLevelRewardsModel(IPvpRewardsLineRewardDescription rewardDescription)
        {
            LevelRewards = CreateRewards(rewardDescription).ToList();
            Count = LevelRewards.Count();
        }

        // PORTED_RVA: 0x897a834
        private IEnumerable<IPvpRewardItemModel> CreateRewards(IPvpRewardsLineRewardDescription rewardDescription)
        {
            foreach (var item in rewardDescription.Items)
            {
                yield return new InventoryItemPvpReward(item.Description, item.Count);
            }

            foreach (var resource in rewardDescription.Resources)
            {
                yield return new ResourcePvpReward(resource.Description, resource.Count);
            }

            foreach (var skin in rewardDescription.Skins)
            {
                yield return new SkinPvpReward(skin.SkinGroup, skin.Skin);
            }

            foreach (var stallSkin in rewardDescription.StallSkins)
            {
                yield return new StallSkinPvpReward(stallSkin);
            }

            foreach (var gacha in rewardDescription.Gachas)
            {
                yield return new GachaPvpReward(gacha.Description, gacha.Count);
            }

            foreach (var furniture in rewardDescription.Furnitures)
            {
                yield return new FurniturePvpReward(furniture.Description, furniture.Count);
            }
        }

        // PORTED_RVA: 0x8978e70
        protected void CallStateChanged()
        {
            StateChanged?.Invoke();
        }

        // PORTED_RVA: 0x8979964
        protected void CallAchieved()
        {
            Achieved?.Invoke();
        }
    }
}
