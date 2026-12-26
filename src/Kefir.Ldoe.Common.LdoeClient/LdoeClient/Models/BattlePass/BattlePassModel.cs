// PORTED_CLASS: LdoeClient.Models.BattlePass.BattlePassModel
using System;
using Framework.Legacy.Core.Now;
using LdoeClient.Models.Battle.Updater;
using LdoeClient.Models.Fields;
using LdoeClient.Models.Fields.Base;
using Models.Entities;
using Models.Model.BattlePass;

namespace LdoeClient.Models.BattlePass
{
    public class BattlePassModel : IBattlePassModel
    {
        private readonly IBattlePass _battlePass;
        private readonly IField<long> _startTsField;
        private readonly BattlePassLevelModel _battlePassLevel;
        private readonly BattlePassRewardsModel _rewardsModel;
        private readonly BattlePassTimelineModel _timelineModel;
        private readonly INow _userNow;

        // PORTED_RVA: 0x89f7d8c
        public event Action PremiumStatusChanged;

        // PORTED_RVA: 0x89f8410
        public bool IsStarted => _battlePass.StartTs <= _userNow.Get;

        // PORTED_RVA: 0x89f853c
        public bool IsPremiumUnlocked => _battlePass.IsPremiumActive;

        // PORTED_RVA: 0x89f85e0
        public IBattlePassLevelModel Level => _battlePassLevel;

        // PORTED_RVA: 0x89f85e8
        public IBattlePassRewardsModel Rewards => _rewardsModel;

        // PORTED_RVA: 0x89f85f0
        public IBattlePassTimelineModel Timeline => _timelineModel;

        // PORTED_RVA: 0x89f85f8
        public IBattlePassDescription Description => _battlePass.Description;

        // PORTED_RVA: 0x89f7ec4
        public BattlePassModel(IUpdater<IUserEntity> userUpdater, INow userNow)
        {
            _battlePass = userUpdater.Entity.BattlePass;
            _userNow = userNow;
            _startTsField = new GenericField<IBattlePass, long>(
                userUpdater,
                act => _battlePass.StartTsChanged += act,
                act => _battlePass.StartTsChanged -= act,
                () => _battlePass.StartTs);
            _battlePassLevel = new BattlePassLevelModel(_battlePass);
            _rewardsModel = new BattlePassRewardsModel(_battlePass, _battlePassLevel);
            _timelineModel = new BattlePassTimelineModel(_startTsField, _battlePass.Description, userUpdater.Entity.Context.Timers);
        }

        // PORTED_RVA: 0x89f8698
        private void OnPremiumStatusChanged(bool oldValue, bool newValue)
        {
            PremiumStatusChanged?.Invoke();
        }

        // PORTED_RVA: 0x89f86b4
        public void AddListeners()
        {
            _startTsField.AddListener();
            _battlePassLevel.AddListeners();
            _rewardsModel.AddListeners();
            _timelineModel.AddListeners();
            _battlePass.IsPremiumActiveChanged += OnPremiumStatusChanged;
        }

        // PORTED_RVA: 0x89f8848
        public void RemoveListeners()
        {
            _startTsField.RemoveListener();
            _battlePassLevel.RemoveListeners();
            _rewardsModel.RemoveListeners();
            _timelineModel.RemoveListeners();
            _battlePass.IsPremiumActiveChanged -= OnPremiumStatusChanged;
        }
    }
}
