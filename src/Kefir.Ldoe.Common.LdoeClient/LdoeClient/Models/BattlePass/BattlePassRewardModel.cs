// PORTED_CLASS: LdoeClient.Models.BattlePass.BattlePassRewardModel
using System;
using Models.Model.BattlePass;

namespace LdoeClient.Models.BattlePass
{
    public abstract class BattlePassRewardModel : IBattlePassRewardModel
    {
        private readonly IBattlePass _battlePass;
#pragma warning disable 0414
        private readonly BattlePassLevelModel _battlePassLevel;
#pragma warning restore 0414
        private readonly bool _isInfinite;
        private readonly int _level;

        // PORTED_RVA: 0x89f8bd8
        public event Action ReceivedChanged;

        public abstract bool IsSync { get; }

        // PORTED_RVA: 0x89f8d90
        public bool IsPremium { get; }

        // PORTED_RVA: 0x89f8d98
        public bool IsReceived
        {
            get
            {
                if (_isInfinite)
                {
                    return false;
                }
                int received = IsPremium ? _battlePass.ReceivedPremiumRewards : _battlePass.ReceivedRewards;
                return _level < received;
            }
        }

        // PORTED_RVA: 0x89f8ed4
        public bool IsLockedByPremium => !_battlePass.IsPremiumActive && IsPremium;

        public abstract RewardType RewardType { get; }

        // PORTED_RVA: 0x89f8d10
        protected BattlePassRewardModel(IBattlePass battlePass, bool isPremium, int level, BattlePassLevelModel battlePassLevel)
        {
            _battlePass = battlePass;
            _battlePassLevel = battlePassLevel;
            IsPremium = isPremium;
            _level = level;
            _isInfinite = battlePassLevel.MaxLevel < level;
        }

        // PORTED_RVA: 0x89f8f94
        private void OnReceivedChanged(int oldvalue, int newvalue)
        {
            ReceivedChanged?.Invoke();
        }

        // PORTED_RVA: 0x89f8fb0
        public void AddListeners()
        {
            if (IsPremium)
            {
                _battlePass.ReceivedPremiumRewardsChanged += OnReceivedChanged;
            }
            else
            {
                _battlePass.ReceivedRewardsChanged += OnReceivedChanged;
            }
        }

        // PORTED_RVA: 0x89f9100
        public void RemoveListeners()
        {
            if (IsPremium)
            {
                _battlePass.ReceivedPremiumRewardsChanged -= OnReceivedChanged;
            }
            else
            {
                _battlePass.ReceivedRewardsChanged -= OnReceivedChanged;
            }
        }
    }
}
