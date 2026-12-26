// PORTED_CLASS: LdoeClient.Models.Pvp.Rewards.PvpRewardsModel
using System;
using System.Collections.Generic;
using System.Linq;
using LdoeClient.Models.Battle.Updater;
using LdoeClient.Models.Fields;
using LdoeClient.Models.Fields.Base;
using Models.Entities;
using Models.Model.InventoryItem;
using Models.Model.PvpRewardsLine;

namespace LdoeClient.Models.Pvp.Rewards
{
    public class PvpRewardsModel : IPvpRewardsModel
    {
        private readonly IPvpRewardsLine _pvpRewards;
        private readonly IField<int> _claimedLevels;
        private readonly IField<int> _points;
        private readonly IReadOnlyList<PvpCommonLevelRewardsModel> _commonRewards;
        private readonly PvpInfiniteRewardModel _infiniteReward;
        private readonly PvpLevelModel _pvpLevel;

        // PORTED_RVA: 0x897c4a0
        // PORTED_RVA: 0x897c53c
        public event Action ReceivedRewardsChanged;

        // PORTED_RVA: 0x897d55c
        public int MaxLevel => _pvpRewards.Description.Levels.Count - 1;

        // PORTED_RVA: 0x897d6f0
        public int ClaimedLevel => _claimedLevels.Value - 1;

        // PORTED_RVA: 0x897d79c
        public IInventoryItemDescription TokenItem => _pvpRewards.Description.TokenItem;

        // PORTED_RVA: 0x897d8b0
        public IReadOnlyList<IPvpLevelRewardsModel> CommonRewards => _commonRewards;

        // PORTED_RVA: 0x897d8b8
        public IPvpLevelRewardsModel InfiniteReward => _infiniteReward;

        // PORTED_RVA: 0x897d8c0
        public IPvpLevelModel PvpLevel => _pvpLevel;

        // PORTED_RVA: 0x897d8c8
        public bool HasAvailableRewards => _pvpRewards.HasRewards;

        // PORTED_RVA: 0x897d96c
        public int InfiniteRewardsAvailableCount
        {
            get
            {
                int currentLevel = _pvpRewards.Description.GetLevel(_points.Value);
                int diff = currentLevel - Math.Max(MaxLevel, ClaimedLevel);
                return diff >= 0 ? diff : 0;
            }
        }

        // PORTED_RVA: 0x897db74
        public int AvailableToClaim
        {
            get
            {
                int count = 0;
                for (int level = ClaimedLevel + 1; level <= _pvpLevel.CurrentLevel; level++)
                {
                    IPvpLevelRewardsModel reward = level > MaxLevel
                        ? (IPvpLevelRewardsModel)_infiniteReward
                        : _commonRewards[level];
                    count += reward.Count;
                }

                return count;
            }
        }

        // PORTED_RVA: 0x897c5d8
        public PvpRewardsModel(IUpdater<IUserEntity> userUpdater)
        {
            _pvpRewards = userUpdater.Entity.PvpRewardsLine;
            _claimedLevels = new GenericField<IPvpRewardsLine, int>(
                userUpdater,
                handler => _pvpRewards.ReceivedRewardsChanged += handler,
                handler => _pvpRewards.ReceivedRewardsChanged -= handler,
                () => _pvpRewards.ReceivedRewards);
            _points = new GenericField<IPvpRewardsLine, int>(
                userUpdater,
                handler => _pvpRewards.PointsChanged += handler,
                handler => _pvpRewards.PointsChanged -= handler,
                () => _pvpRewards.Points);
            _commonRewards = Enumerable.Range(0, _pvpRewards.Description.Levels.Count)
                .Select(level => new PvpCommonLevelRewardsModel(_pvpRewards.Description, level, _claimedLevels, _points))
                .ToList();
            _infiniteReward = new PvpInfiniteRewardModel(_pvpRewards.Description, _points);
            _pvpLevel = new PvpLevelModel(_pvpRewards.Description, _points);
        }

        // PORTED_RVA: 0x897cc84
        private void OnClaimedLevelsChanged(string entityId, int oldValue, int newValue)
        {
            ReceivedRewardsChanged?.Invoke();
        }

        // PORTED_RVA: 0x897cca0
        public void AddListeners()
        {
            _claimedLevels.AddListener();
            _points.AddListener();
            foreach (var reward in _commonRewards)
            {
                reward.AddListeners();
            }

            _infiniteReward.AddListeners();
            _pvpLevel.AddListeners();
            _claimedLevels.ValueChanged += OnClaimedLevelsChanged;
        }

        // PORTED_RVA: 0x897d0f8
        public void RemoveListeners()
        {
            _claimedLevels.RemoveListener();
            _points.RemoveListener();
            foreach (var reward in _commonRewards)
            {
                reward.RemoveListeners();
            }

            _infiniteReward.RemoveListeners();
            _pvpLevel.RemoveListeners();
            _claimedLevels.ValueChanged -= OnClaimedLevelsChanged;
        }
    }
}
