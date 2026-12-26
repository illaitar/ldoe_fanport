// PORTED_CLASS: LdoeClient.Models.BattlePass.BattlePassRewardsModel
using System;
using System.Collections.Generic;
using Models.Model.BattlePass;
using Models.Model.BattlePassLevel;

namespace LdoeClient.Models.BattlePass
{
    public class BattlePassRewardsModel : IBattlePassRewardsModel
    {
        private readonly IBattlePass _battlePass;
        private readonly List<BattlePassLevelRewardsModel> _levelRewards;
        private readonly BattlePassLevelModel _level;
        private readonly BattlePassInfiniteLevelRewardsModel _infiniteReward;

        // PORTED_RVA: 0x89f9250
        public event Action AvailableRewardsCountChanged;

        // PORTED_RVA: 0x89f9a44
        public int AvailableRewardsCount
        {
            get
            {
                int count = 0;
                if (_battlePass.IsPremiumActive)
                {
                    for (int i = _battlePass.ReceivedPremiumRewards; i <= _level.CurrentLevel && i < _levelRewards.Count; i++)
                    {
                        count += _levelRewards[i].PremiumRewardsCount;
                    }
                    count += _infiniteReward.RewardsCount * _infiniteReward.LevelsAvailableToClaim;
                }
                for (int i = _battlePass.ReceivedRewards; i <= _level.CurrentLevel && i < _levelRewards.Count; i++)
                {
                    count += _levelRewards[i].CommonRewardsCount;
                }
                return count;
            }
        }

        // PORTED_RVA: 0x89f9ce0
        public List<IBattlePassRewardModel> AvailableRewards
        {
            get
            {
                List<IBattlePassRewardModel> rewards = new List<IBattlePassRewardModel>();
                if (_battlePass.IsPremiumActive)
                {
                    for (int i = _battlePass.ReceivedPremiumRewards; i <= _level.CurrentLevel && i < _levelRewards.Count; i++)
                    {
                        rewards.AddRange(_levelRewards[i].PremiumRewards);
                    }
                    int infiniteCount = _infiniteReward.LevelsAvailableToClaim;
                    for (int i = 0; i < infiniteCount; i++)
                    {
                        rewards.AddRange(_infiniteReward.PremiumRewards);
                    }
                }
                for (int i = _battlePass.ReceivedRewards; i <= _level.CurrentLevel && i < _levelRewards.Count; i++)
                {
                    rewards.AddRange(_levelRewards[i].CommonRewards);
                }
                return rewards;
            }
        }

        // PORTED_RVA: 0x89f9ff8
        public IEnumerable<IBattlePassLevelRewardsModel> LevelRewards => _levelRewards;

        // PORTED_RVA: 0x89fa000
        public IBattlePassInfiniteLevelRewardsModel InfiniteReward => _infiniteReward;

        // PORTED_RVA: 0x89f9388
        public BattlePassRewardsModel(IBattlePass battlePass, BattlePassLevelModel level)
        {
            _battlePass = battlePass;
            _levelRewards = new List<BattlePassLevelRewardsModel>(battlePass.Description.Levels.Count);
            _level = level;
            int index = 0;
            foreach (IBattlePassLevelDescription levelDescription in battlePass.Description.Levels)
            {
                _levelRewards.Add(new BattlePassLevelRewardsModel(battlePass, index, levelDescription, level));
                index++;
            }
            _infiniteReward = new BattlePassInfiniteLevelRewardsModel(battlePass, level);
        }

        // PORTED_RVA: 0x89f99f0
        private void CallAvailableRewardsChanged()
        {
            AvailableRewardsCountChanged?.Invoke();
        }

        // PORTED_RVA: 0x89f9a0c
        private void OnPremiumStatusChanged(bool oldValue, bool newValue)
        {
            AvailableRewardsCountChanged?.Invoke();
        }

        // PORTED_RVA: 0x89f9a28
        private void OnReceivedRewardsChanged(int oldValue, int newValue)
        {
            AvailableRewardsCountChanged?.Invoke();
        }

        // PORTED_RVA: 0x89fa008
        public void AddListeners()
        {
            _level.LevelChanged += CallAvailableRewardsChanged;
            _battlePass.IsPremiumActiveChanged += OnPremiumStatusChanged;
            _battlePass.ReceivedRewardsChanged += OnReceivedRewardsChanged;
            _battlePass.ReceivedPremiumRewardsChanged += OnReceivedRewardsChanged;
            foreach (BattlePassLevelRewardsModel levelReward in _levelRewards)
            {
                levelReward.AddListeners();
            }
            _infiniteReward.AddListeners();
        }

        // PORTED_RVA: 0x89fa3a4
        public void RemoveListeners()
        {
            _level.LevelChanged -= CallAvailableRewardsChanged;
            _battlePass.IsPremiumActiveChanged -= OnPremiumStatusChanged;
            _battlePass.ReceivedRewardsChanged -= OnReceivedRewardsChanged;
            _battlePass.ReceivedPremiumRewardsChanged -= OnReceivedRewardsChanged;
            foreach (BattlePassLevelRewardsModel levelReward in _levelRewards)
            {
                levelReward.RemoveListeners();
            }
            _infiniteReward.RemoveListeners();
        }
    }
}
