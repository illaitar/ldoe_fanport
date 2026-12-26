// PORTED_CLASS: LdoeClient.Models.Pvp.Rewards.PvpLevelModel
using System;
using LdoeClient.Models.Fields.Base;
using Models.Model.PvpRewardsLine;

namespace LdoeClient.Models.Pvp.Rewards
{
    public class PvpLevelModel : IPvpLevelModel
    {
        private readonly IPvpRewardsLineDescription _description;
        private readonly IField<int> _points;

        // PORTED_RVA: 0x8979d6c
        // PORTED_RVA: 0x8979e08
        public event Action ProgressChanged;

        // PORTED_RVA: 0x897a0e8
        private int StartPoints => CurrentLevel >= 0 ? _description.GetLevelPoints(CurrentLevel) : 0;

        // PORTED_RVA: 0x897a1b8
        public int CurrentLevel => _description.GetLevel(_points.Value);

        // PORTED_RVA: 0x897a2dc
        public int CurrentPoints => _points.Value - StartPoints;

        // PORTED_RVA: 0x897a394
        public int TargetPoints => _description.GetLevelPoints(CurrentLevel + 1) - StartPoints;

        // PORTED_RVA: 0x897a45c
        public float Progress => (float)CurrentPoints / (float)TargetPoints;

        // PORTED_RVA: 0x897a490
        public bool IsMaxLevel => CurrentLevel >= _description.Levels.Count - 1;

        // PORTED_RVA: 0x8979ea4
        public PvpLevelModel(IPvpRewardsLineDescription description, IField<int> points)
        {
            _description = description;
            _points = points;
        }

        // PORTED_RVA: 0x8979ee8
        private void OnValueChanged(string entityId, int oldValue, int newValue)
        {
            ProgressChanged?.Invoke();
        }

        // PORTED_RVA: 0x8979f04
        public void AddListeners()
        {
            _points.ValueChanged += OnValueChanged;
        }

        // PORTED_RVA: 0x8979ff4
        public void RemoveListeners()
        {
            _points.ValueChanged -= OnValueChanged;
        }
    }
}
