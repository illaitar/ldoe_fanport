// PORTED_CLASS: LdoeClient.Models.BattlePass.BattlePassLevelModel
using System;
using Framework.Legacy.Core.Collection;
using Models.Model.BattlePass;
using Models.Model.BattlePassLevel;

namespace LdoeClient.Models.BattlePass
{
    public class BattlePassLevelModel : IBattlePassLevelModel
    {
        private readonly IBattlePass _battlePass;
        private readonly IReadOnlyCollection<IBattlePassLevelDescription> _levels;
        private int _currentLevel;

        // PORTED_RVA: 0x89f43b0
        public event Action PointsChanged;

        // PORTED_RVA: 0x89f44e8
        public event Action LevelChanged;

        // PORTED_RVA: 0x89f4854
        public int CurrentLevelEarnedPoints
        {
            get
            {
                if (IsMaxLevel)
                {
                    return (TotalPoints - _levels[MaxLevel].Points) % _battlePass.Description.PremiumInfiniteRewardPoints;
                }
                int currentLevel = CurrentLevel;
                int prevPoints = currentLevel < 0 ? 0 : _levels[currentLevel].Points;
                return TotalPoints - prevPoints;
            }
        }

        // PORTED_RVA: 0x89f4c44
        public int CurrentLevelPoints
        {
            get
            {
                if (IsMaxLevel)
                {
                    return _battlePass.Description.PremiumInfiniteRewardPoints;
                }
                int currentLevel = CurrentLevel;
                int prevPoints = currentLevel < 0 ? 0 : _levels[currentLevel].Points;
                int nextLevel = IsMaxLevel ? currentLevel : currentLevel + 1;
                return _levels[nextLevel].Points - prevPoints;
            }
        }

        // PORTED_RVA: 0x89f4ba0
        public int TotalPoints => _battlePass.Points;

        // PORTED_RVA: 0x89f405c
        public int CurrentLevel => _battlePass.CurrentLevel;

        // PORTED_RVA: 0x89f3d54
        public int MaxLevel => _battlePass.MaxLevel;

        // PORTED_RVA: 0x89f3f1c
        public bool IsMaxLevel => _levels[MaxLevel].Points <= TotalPoints;

        // PORTED_RVA: 0x89f4620
        public BattlePassLevelModel(IBattlePass battlePass)
        {
            _battlePass = battlePass;
            _levels = battlePass.Description.Levels;
        }

        // PORTED_RVA: 0x89f4764
        private void OnPointsChanged(int oldValue, int newValue)
        {
            int level = _battlePass.CurrentLevel;
            if (_currentLevel != level)
            {
                _currentLevel = level;
                LevelChanged?.Invoke();
            }
            PointsChanged?.Invoke();
        }

        // PORTED_RVA: 0x89f4f78
        public void AddListeners()
        {
            _battlePass.PointsChanged += OnPointsChanged;
        }

        // PORTED_RVA: 0x89f506c
        public void RemoveListeners()
        {
            _battlePass.PointsChanged -= OnPointsChanged;
        }
    }
}
