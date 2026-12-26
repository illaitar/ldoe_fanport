// PORTED_CLASS: LdoeClient.Models.Pvp.Rewards.PvpInfiniteRewardModel
using System;
using LdoeClient.Models.Fields.Base;
using Models.Model.PvpRewardsLine;

namespace LdoeClient.Models.Pvp.Rewards
{
    public class PvpInfiniteRewardModel : PvpLevelRewardsModel
    {
        private readonly IPvpRewardsLineDescription _description;
        private readonly IField<int> _points;
        private readonly int _maxLevelPoints;
        private RewardState _currentState;

        // PORTED_RVA: 0x8979b6c
        public override bool IsInfinite => true;

        // PORTED_RVA: 0x8979b74
        public override int Level => -1;

        // PORTED_RVA: 0x8979b7c
        public override float Progress =>
            (float)(Math.Max(0, _points.Value - _maxLevelPoints) % _description.InfiniteRewardPoints) /
            (float)_description.InfiniteRewardPoints;

        // PORTED_RVA: 0x8979d64
        public override RewardState State => _currentState;

        // PORTED_RVA: 0x89793e4
        public PvpInfiniteRewardModel(IPvpRewardsLineDescription description, IField<int> points)
            : base(description.InfiniteReward)
        {
            _description = description;
            _points = points;
            _maxLevelPoints = _description.GetLevelPoints(_description.Levels.Count - 1);
        }

        // PORTED_RVA: 0x8979610
        private void OnValueChanged(string entityId, int oldValue, int newValue)
        {
            UpdateState();
            CheckAchieved(oldValue, newValue);
        }

        // PORTED_RVA: 0x8979640
        private void UpdateState()
        {
            RewardState state = _points.Value >= _maxLevelPoints ? RewardState.Available : RewardState.Locked;
            if (_currentState != state)
            {
                _currentState = state;
                CallStateChanged();
            }
        }

        // PORTED_RVA: 0x8979720
        private void CheckAchieved(int oldValue, int newValue)
        {
            int maxLevel = _description.Levels.Count - 1;
            int oldLevel = _description.GetLevel(oldValue);
            int newLevel = _description.GetLevel(newValue);
            if (newLevel > maxLevel && newLevel > oldLevel)
            {
                CallAchieved();
            }
        }

        // PORTED_RVA: 0x8979980
        public void AddListeners()
        {
            UpdateState();
            _points.ValueChanged += OnValueChanged;
        }

        // PORTED_RVA: 0x8979a78
        public void RemoveListeners()
        {
            _points.ValueChanged -= OnValueChanged;
        }
    }
}
