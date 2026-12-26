// PORTED_CLASS: LdoeClient.Models.Pvp.Rewards.PvpCommonLevelRewardsModel
using System;
using LdoeClient.Models.Fields.Base;
using Models.Model.PvpRewardsLine;

namespace LdoeClient.Models.Pvp.Rewards
{
    public class PvpCommonLevelRewardsModel : PvpLevelRewardsModel
    {
        private readonly IPvpRewardsLineDescription _description;
        private readonly IField<int> _points;
        private readonly IField<int> _claimedLevels;
        private readonly int _level;
        private RewardState _currentState;

        // PORTED_RVA: 0x897918c
        public override bool IsInfinite => false;

        // PORTED_RVA: 0x8979194
        public override int Level => _level;

        // PORTED_RVA: 0x897919c
        public override float Progress
        {
            get
            {
                if (_points.Value >= TargetPoints)
                {
                    return 1f;
                }

                return Clamp((float)(_points.Value - StartPoints) / (float)(TargetPoints - StartPoints), 0f, 1f);
            }
        }

        // PORTED_RVA: 0x8979318
        private int StartPoints => _level > 0 ? _description.GetLevelPoints(_level - 1) : 0;

        // PORTED_RVA: 0x8978dc4
        private int TargetPoints => _description.GetLevelPoints(_level);

        // PORTED_RVA: 0x89793dc
        public override RewardState State => _currentState;

        // PORTED_RVA: 0x8978948
        public PvpCommonLevelRewardsModel(
            IPvpRewardsLineDescription description,
            int level,
            IField<int> claimedLevels,
            IField<int> points)
            : base(description.Levels[level].Reward)
        {
            _description = description;
            _level = level;
            _claimedLevels = claimedLevels;
            _points = points;
        }

        // PORTED_RVA: 0x8978bd8
        private float Clamp(float value, float min, float max)
        {
            return Math.Min(max, Math.Max(min, value));
        }

        // PORTED_RVA: 0x8978c5c
        private void OnValueChanged(string entityId, int oldValue, int newValue)
        {
            UpdateState();
        }

        // PORTED_RVA: 0x8978c60
        private void UpdateState()
        {
            RewardState state;
            if (_level < _claimedLevels.Value)
            {
                state = RewardState.Claimed;
            }
            else
            {
                state = _points.Value >= TargetPoints ? RewardState.Available : RewardState.Locked;
            }

            if (_currentState != state)
            {
                _currentState = state;
                CallStateChanged();
            }
        }

        // PORTED_RVA: 0x8978e8c
        public void AddListeners()
        {
            UpdateState();
            _points.ValueChanged += OnValueChanged;
            _claimedLevels.ValueChanged += OnValueChanged;
        }

        // PORTED_RVA: 0x897900c
        public void RemoveListeners()
        {
            _points.ValueChanged -= OnValueChanged;
            _claimedLevels.ValueChanged -= OnValueChanged;
        }
    }
}
