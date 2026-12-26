// PORTED_CLASS: LdoeClient.Models.BattlePass.BattlePassInfiniteLevelRewardsModel
using System;
using System.Collections.Generic;
using Framework.Legacy.Ecs.Resource;
using Models.Model.BattlePass;
using Models.Model.BattlePassReward;
using Models.Model.DescriptionCounter;
using Models.Model.Gacha;
using Models.Model.InventoryItem;
using Models.Model.SkinReward;
using Models.Model.StallSkins;

namespace LdoeClient.Models.BattlePass
{
    public class BattlePassInfiniteLevelRewardsModel : IBattlePassInfiniteLevelRewardsModel
    {
        private readonly IBattlePass _battlePass;
        private readonly BattlePassLevelModel _levelModel;
        private readonly List<BattlePassRewardModel> _rewards;

        // PORTED_RVA: 0x89f3df8
        public int LevelsAvailableToClaim
        {
            get
            {
                if (!_levelModel.IsMaxLevel)
                {
                    return 0;
                }
                return _levelModel.CurrentLevel - Math.Max(_battlePass.ReceivedPremiumRewards - 1, _levelModel.MaxLevel);
            }
        }

        // PORTED_RVA: 0x89f4100
        public int RewardsCount => _rewards.Count;

        // PORTED_RVA: 0x89f4148
        public IEnumerable<IBattlePassRewardModel> PremiumRewards => _rewards;

        // PORTED_RVA: 0x89f2a9c
        public BattlePassInfiniteLevelRewardsModel(IBattlePass battlePass, BattlePassLevelModel levelModel)
        {
            _battlePass = battlePass;
            _levelModel = levelModel;
            _rewards = new List<BattlePassRewardModel>();
            IBattlePassRewardDescription reward = battlePass.Description.PremiumInfiniteReward;
            int level = _levelModel.MaxLevel + 1;
            foreach (IDescriptionCounter<IInventoryItemDescription> item in reward.Items)
            {
                _rewards.Add(new ItemBattlePassReward(item, battlePass, true, level, levelModel));
            }
            foreach (IDescriptionCounter<IResourceDescription> resource in reward.Resources)
            {
                _rewards.Add(new ResourceBattlePassReward(resource, battlePass, true, level, levelModel));
            }
            foreach (ISkinRewardDescription skin in reward.Skins)
            {
                _rewards.Add(new SkinBattlePassReward(skin, battlePass, true, level, levelModel));
            }
            foreach (IStallSkinDescription stallSkin in reward.StallSkins)
            {
                _rewards.Add(new StallSkinBattlePassReward(stallSkin, battlePass, true, level, levelModel));
            }
            foreach (IDescriptionCounter<IGachaDescription> gacha in reward.Gachas)
            {
                _rewards.Add(new GachaBattlePassReward(gacha, battlePass, true, level, levelModel));
            }
        }

        // PORTED_RVA: 0x89f4150
        public void AddListeners()
        {
            foreach (BattlePassRewardModel reward in _rewards)
            {
                reward.AddListeners();
            }
        }

        // PORTED_RVA: 0x89f4280
        public void RemoveListeners()
        {
            foreach (BattlePassRewardModel reward in _rewards)
            {
                reward.RemoveListeners();
            }
        }
    }
}
