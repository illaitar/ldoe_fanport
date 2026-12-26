// PORTED_CLASS: LdoeClient.Models.Gacha.GachaModel
using System;
using System.Collections.Generic;
using Framework.Legacy.Core.Now;
using LdoeClient.Models.Battle.Updater;
using Models.Entities;
using Models.Model.Gacha;
using Models.Rewards;

namespace LdoeClient.Models.Gacha
{
    public class GachaModel : IGachaModel
    {
        private readonly IUpdater<IUserEntity> _updater;
        private readonly IGacha _gacha;
        private readonly INow _userNow;
        private bool _enabled;
        private bool _changed;

        // PORTED_RVA: 0x89a0204
        // PORTED_RVA: 0x89a02a0
        public event GachaEnableHandler EnableChanged;

        // PORTED_RVA: 0x89a033c
        // PORTED_RVA: 0x89a03d8
        public event GachaAmountHandler AmountChanged;

        // PORTED_RVA: 0x89a0474
        // PORTED_RVA: 0x89a0510
        public event GachaTsHandler ExpiringTsChanged;

        // PORTED_RVA: 0x89a05ac
        // PORTED_RVA: 0x89a0648
        public event GachaHandler GottenRewardsChanged;

        // PORTED_RVA: 0x89a06e4
        public string Id => _gacha.Id;

        // PORTED_RVA: 0x89a0784
        public IGachaDescription Description => _gacha.Description;

        // PORTED_RVA: 0x89a0824
        public bool Enabled => _enabled;

        // PORTED_RVA: 0x89a082c
        public int Amount => _enabled ? _gacha.Amount : 0;

        // PORTED_RVA: 0x89a08e8
        public long ExpiringTs => _gacha.ExpiringTs;

        // PORTED_RVA: 0x89a098c
        public int OpensCount => (int)_gacha.OpensCount;

        // PORTED_RVA: 0x89a0a4c
        public GachaModel(IUpdater<IUserEntity> updater, IGacha gacha, INow userNow)
        {
            _updater = updater;
            _gacha = gacha;
            _userNow = userNow;
            Attach();
        }

        // PORTED_RVA: 0x89a0ab4
        private void Attach()
        {
            _enabled = _gacha.Amount > 0 && _userNow.Get < _gacha.ExpiringTs;
            _gacha.AmountChanged += OnAmountChanged;
            _gacha.ExpiringTsChanged += OnExpiringTsChanged;
            _gacha.GottenRewardsChanged += OnGottenRewardsChanged;
            _updater.Updated += OnUpdated;
        }

        // PORTED_RVA: 0x89a0f2c
        private void OnAmountChanged(string id, int oldValue, int newValue)
        {
            _changed = true;
            CallAmountChanged(oldValue, newValue);
        }

        // PORTED_RVA: 0x89a1028
        private void OnExpiringTsChanged(string id, long oldValue, long newValue)
        {
            _changed = true;
            CallTsChanged(oldValue, newValue);
        }

        // PORTED_RVA: 0x89a1124
        private void OnGottenRewardsChanged()
        {
            GottenRewardsChanged?.Invoke(_gacha.Id);
        }

        // PORTED_RVA: 0x89a11ec
        private void OnUpdated(long ts)
        {
            if (_changed)
            {
                _changed = false;
                bool enabled = _gacha.Amount > 0 && _userNow.Get < _gacha.ExpiringTs;
                SetEnabled(enabled);
            }
        }

        // PORTED_RVA: 0x89a13d4
        private void SetEnabled(bool value)
        {
            if (_enabled != value)
            {
                _enabled = value;
                CallEnabledChanged(!value, value);
            }
        }

        // PORTED_RVA: 0x89a14dc
        public void Tick()
        {
            double now = _userNow.Get;
            if (_enabled && now > _gacha.ExpiringTs)
            {
                SetEnabled(false);
            }
        }

        // PORTED_RVA: 0x89a1640
        public IList<int> GenerateAvailableRewardsIndexes()
        {
            return _gacha.GenerateAvailableRewardsIndexes();
        }

        // PORTED_RVA: 0x89a16e4
        public IList<int> GenerateAvailableSpecialRewardIndexes()
        {
            var result = new List<int>();
            var context = new EntityContext(_updater.Entity, new Random());
            int index = 0;
            foreach (var reward in _gacha.Description.SpecialRewards)
            {
                if (!reward.IsOwned(context))
                {
                    result.Add(index);
                }
                index++;
            }
            return result;
        }

        // PORTED_RVA: 0x89a0f40
        private void CallAmountChanged(int oldValue, int newValue)
        {
            AmountChanged?.Invoke(_gacha.Id, oldValue, newValue);
        }

        // PORTED_RVA: 0x89a103c
        private void CallTsChanged(long oldValue, long newValue)
        {
            ExpiringTsChanged?.Invoke(_gacha.Id, oldValue, newValue);
        }

        // PORTED_RVA: 0x89a13f8
        private void CallEnabledChanged(bool oldValue, bool newValue)
        {
            EnableChanged?.Invoke(_gacha.Id, oldValue, newValue);
        }
    }
}
