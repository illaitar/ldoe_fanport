// PORTED_CLASS: LdoeClient.Models.BattlePass.BattlePassLevelRewardsModel
using System;
using System.Collections.Generic;
using Framework.Legacy.Ecs.Resource;
using Models.Model.BattlePass;
using Models.Model.BattlePassLevel;
using Models.Model.DescriptionCounter;
using Models.Model.Gacha;
using Models.Model.InventoryItem;
using Models.Model.SkinReward;
using Models.Model.StallSkins;

namespace LdoeClient.Models.BattlePass
{
    public class BattlePassLevelRewardsModel : IBattlePassLevelRewardsModel
    {
        private readonly List<BattlePassRewardModel> _commonRewards;
        private readonly List<BattlePassRewardModel> _premiumRewards;
        private readonly BattlePassLevelModel _battlePassLevelModel;
#pragma warning disable 0414
        private readonly IBattlePass _battlePass;
#pragma warning restore 0414
        private readonly int _level;

        public event Action AvailableChanged;

        // PORTED_RVA: 0x89f77ec
        public IEnumerable<IBattlePassRewardModel> CommonRewards => _commonRewards;

        // PORTED_RVA: 0x89f77f4
        public IEnumerable<IBattlePassRewardModel> PremiumRewards => _premiumRewards;

        // PORTED_RVA: 0x89f77fc
        public int Level => _level;

        // PORTED_RVA: 0x89f7804
        public int CommonRewardsCount => _commonRewards.Count;

        // PORTED_RVA: 0x89f784c
        public int PremiumRewardsCount => _premiumRewards.Count;

        // PORTED_RVA: 0x89f7894
        public int RewardsCount => _commonRewards.Count + _premiumRewards.Count;

        // PORTED_RVA: 0x89f5160
        public BattlePassLevelRewardsModel(IBattlePass battlePass, int level, IBattlePassLevelDescription levelDescription, BattlePassLevelModel battlePassLevelModel)
        {
            _battlePass = battlePass;
            _level = level;
            _battlePassLevelModel = battlePassLevelModel;
            _commonRewards = new List<BattlePassRewardModel>();
            _premiumRewards = new List<BattlePassRewardModel>();

            foreach (IDescriptionCounter<IInventoryItemDescription> item in levelDescription.Reward.Items)
            {
                _commonRewards.Add(new ItemBattlePassReward(item, battlePass, false, level, battlePassLevelModel));
            }
            foreach (IDescriptionCounter<IResourceDescription> resource in levelDescription.Reward.Resources)
            {
                _commonRewards.Add(new ResourceBattlePassReward(resource, battlePass, false, level, battlePassLevelModel));
            }
            foreach (ISkinRewardDescription skin in levelDescription.Reward.Skins)
            {
                _commonRewards.Add(new SkinBattlePassReward(skin, battlePass, false, level, battlePassLevelModel));
            }
            foreach (IStallSkinDescription stallSkin in levelDescription.Reward.StallSkins)
            {
                _commonRewards.Add(new StallSkinBattlePassReward(stallSkin, battlePass, false, level, battlePassLevelModel));
            }
            foreach (IDescriptionCounter<IGachaDescription> gacha in levelDescription.Reward.Gachas)
            {
                _commonRewards.Add(new GachaBattlePassReward(gacha, battlePass, false, level, battlePassLevelModel));
            }

            foreach (IDescriptionCounter<IInventoryItemDescription> item in levelDescription.PremiumReward.Items)
            {
                _premiumRewards.Add(new ItemBattlePassReward(item, battlePass, true, level, battlePassLevelModel));
            }
            foreach (IDescriptionCounter<IResourceDescription> resource in levelDescription.PremiumReward.Resources)
            {
                _premiumRewards.Add(new ResourceBattlePassReward(resource, battlePass, true, level, battlePassLevelModel));
            }
            foreach (ISkinRewardDescription skin in levelDescription.PremiumReward.Skins)
            {
                _premiumRewards.Add(new SkinBattlePassReward(skin, battlePass, true, level, battlePassLevelModel));
            }
            foreach (IStallSkinDescription stallSkin in levelDescription.PremiumReward.StallSkins)
            {
                _premiumRewards.Add(new StallSkinBattlePassReward(stallSkin, battlePass, true, level, battlePassLevelModel));
            }
            foreach (IDescriptionCounter<IGachaDescription> gacha in levelDescription.PremiumReward.Gachas)
            {
                _premiumRewards.Add(new GachaBattlePassReward(gacha, battlePass, true, level, battlePassLevelModel));
            }
        }

        // PORTED_RVA: 0x89f77d0
        private void OnLevelChanged()
        {
            AvailableChanged?.Invoke();
        }

        // PORTED_RVA: 0x89f78ec
        public void AddListeners()
        {
            _battlePassLevelModel.LevelChanged += OnLevelChanged;
            foreach (BattlePassRewardModel reward in _commonRewards)
            {
                reward.AddListeners();
            }
            foreach (BattlePassRewardModel reward in _premiumRewards)
            {
                reward.AddListeners();
            }
        }

        // PORTED_RVA: 0x89f7b3c
        public void RemoveListeners()
        {
            _battlePassLevelModel.LevelChanged -= OnLevelChanged;
            foreach (BattlePassRewardModel reward in _commonRewards)
            {
                reward.RemoveListeners();
            }
            foreach (BattlePassRewardModel reward in _premiumRewards)
            {
                reward.RemoveListeners();
            }
        }
    }
}
