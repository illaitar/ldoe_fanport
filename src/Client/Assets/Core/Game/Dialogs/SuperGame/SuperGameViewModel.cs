// PORTED_CLASS: Assets.Core.Game.Dialogs.SuperGame.SuperGameViewModel
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using Assets.Core.Game.Dialogs.SuperGame.Descriptions;
using Assets.Core.Manager;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Assets.Core.Models.Randoms;
using Assets.Core.Models.Resources;

namespace Assets.Core.Game.Dialogs.SuperGame
{
    public class SuperGameViewModel
    {
        private int _poolIndex;
        private readonly int _rewardIndex;
        private readonly int[] _baseCoins;
        private readonly IReward _reward;
        private readonly GameManager _manager;
        private readonly IRandomModel _random;
        private readonly SuperGameDialogViewDescription _view;
        private readonly IResource _superGameAttemptsResource;
        private readonly SuperGameRewardViewDescription _rewardView;
        private readonly List<SuperGameRewardViewDescription> _attemptedRewards;
        private readonly IArguments _args;

        // PORTED_RVA: 0x4dda840
        public SuperGameViewModel(GameManager manager, SuperGameDialogViewDescription view)
        {
            _baseCoins = new int[] { 0, 0, 1, 1, 2, 2, 3, 3 };
            _view = view;
            _manager = manager;
            _random = _manager.Player.RandomModels[_view.RandomId];
            _attemptedRewards = new List<SuperGameRewardViewDescription>();
            _args = _manager.EntityContext.Arguments.Clone();
            _random.DeactivateTempState(false);
            _superGameAttemptsResource = _manager.Player.Resources.Get<IResource>(_view.SuperGameAttemptsResourceId);
            SuperGameRewardPoolViewDescription pool = GetAttemptedPool();
            int totalWeight = 0;
            foreach (SuperGameRewardViewDescription rewardView in pool.Rewards)
            {
                if (rewardView.Requirement.Check(_manager.Player, _args))
                {
                    int weight = (int)_manager.References.Amounts[rewardView.WeightAmountId].Amount.Generate(_manager.Player, _args);
                    totalWeight += weight;
                    _attemptedRewards.Add(rewardView);
                }
            }
            int rnd = _random.FromRange(0, totalWeight, true);
            int currentWeight = 0;
            int index = 0;
            while (index < _attemptedRewards.Count)
            {
                int weight = (int)_manager.References.Amounts[_attemptedRewards[index].WeightAmountId].Amount.Generate(_manager.Player);
                currentWeight += weight;
                if (rnd <= currentWeight)
                {
                    break;
                }
                index++;
            }
            _rewardIndex = Math.Min(index, _attemptedRewards.Count - 1);
            _rewardView = _attemptedRewards[_rewardIndex];
            _reward = _manager.References.Rewards[_rewardView.RewardId].Reward;
        }

        // PORTED_RVA: 0x4ddd084
        private SuperGameRewardPoolViewDescription GetAttemptedPool()
        {
            List<SuperGameRewardPoolViewDescription> pools = new List<SuperGameRewardPoolViewDescription>();
            int totalWeight = 0;
            foreach (SuperGameRewardPoolViewDescription pool in _view.RewardPool)
            {
                if (pool.Requirement.Check(_manager.Player, _args))
                {
                    pools.Add(pool);
                    totalWeight += pool.Weight;
                }
            }
            float rnd = _random.FromRange(0f, (float)totalWeight, true);
            float currentWeight = 0f;
            int index = 0;
            while (index < pools.Count)
            {
                currentWeight += pools[index].Weight;
                if (rnd <= currentWeight)
                {
                    break;
                }
                index++;
            }
            _poolIndex = Math.Min(index, pools.Count - 1);
            return pools[_poolIndex];
        }

        // PORTED_RVA: 0x4ddb6dc
        public List<int> GetCoins()
        {
            List<int> list = new List<int>(_baseCoins);
            list.Add(_rewardIndex);
            return list;
        }

        // PORTED_RVA: 0x4ddd4c4
        public SuperGameRewardViewDescription GetRewardView()
        {
            return _rewardView;
        }

        // PORTED_RVA: 0x4ddb30c
        public IList<string> GetPoolStackIds(int count = 4)
        {
            List<string> list = new List<string>();
            for (int i = 0; i < count && i < _attemptedRewards.Count; i++)
            {
                list.Add(_attemptedRewards[i].StackId);
            }
            return list;
        }

        // PORTED_RVA: 0x4ddb45c
        public IList<string> GetPoolRewardAmounts(int count = 4)
        {
            List<string> list = new List<string>();
            for (int i = 0; i < count && i < _attemptedRewards.Count; i++)
            {
                list.Add(_attemptedRewards[i].RewardAmount);
            }
            return list;
        }

        // PORTED_RVA: 0x4ddbd58
        public void GetReward()
        {
            _superGameAttemptsResource.SetAmount(0);
            _reward.Award(_manager.Player);
            _random.DeactivateTempState(true);
            CryptoManager.SetDirty();
        }

        // PORTED_RVA: 0x4ddc5e8
        public void SkipReward()
        {
            _superGameAttemptsResource.SetAmount(0);
            _random.DeactivateTempState(true);
        }
    }
}
