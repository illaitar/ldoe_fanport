// PORTED_CLASS: LdoeClient.Models.RewardsBoxes.RewardsBoxModel
using System;
using Framework.Legacy.Core.Now;
using LdoeClient.Models.Battle.Updater;
using LdoeClient.Models.Fields;
using Models.Entities;
using Models.Model.RewardsBox;

namespace LdoeClient.Models.RewardsBoxes
{
    public class RewardsBoxModel : IRewardsBoxModel
    {
        private readonly IRewardsBox _model;
        private readonly INow _userNow;
        private readonly GenericField<IRewardsBox, int> _amountField;
        private readonly GenericField<IRewardsBox, long> _expiringTsField;
        private bool _enabled;

        // PORTED_RVA: 0x89665e0
        public event Action<IRewardsBoxModel, bool> EnableChanged;

        // PORTED_RVA: 0x8966740
        public event Action<int, int> AmountChanged;

        // PORTED_RVA: 0x89668a0
        public event Action<long, long> ExpiringTsChanged;

        // PORTED_RVA: 0x8966fb8
        public string Id => _model.Id;

        // PORTED_RVA: 0x8967058
        public IRewardsBoxDescription Description => _model.Description;

        // PORTED_RVA: 0x89670f8
        public int Amount => _amountField.Value;

        // PORTED_RVA: 0x8967114
        public long ExpiringTs => _expiringTsField.Value;

        // PORTED_RVA: 0x8967130
        public bool Enabled => _enabled;

        // PORTED_RVA: 0x8966a00
        public RewardsBoxModel(IUpdater<IUserEntity> updater, IRewardsBox model, INow userNow)
        {
            _model = model;
            _userNow = userNow;
            _enabled = CalcEnabled();
            _amountField = new GenericField<IRewardsBox, int>(
                updater,
                handler => model.AmountChanged += handler,
                handler => model.AmountChanged -= handler,
                () => model.Amount);
            _expiringTsField = new GenericField<IRewardsBox, long>(
                updater,
                handler => model.ExpiringTsChanged += handler,
                handler => model.ExpiringTsChanged -= handler,
                () => model.ExpiringTs);
        }

        // PORTED_RVA: 0x8966ea8
        public void Tick()
        {
            CheckEnabled();
        }

        // PORTED_RVA: 0x8966eac
        private void CheckEnabled()
        {
            SetEnabled(CalcEnabled());
        }

        // PORTED_RVA: 0x8966ef4
        private void SetEnabled(bool value)
        {
            if (_enabled != value)
            {
                _enabled = value;
                EnableChanged?.Invoke(this, value);
            }
        }

        // PORTED_RVA: 0x8966d08
        private bool CalcEnabled()
        {
            return _model.Amount > 0 && _userNow.Get < _model.ExpiringTs;
        }

        // PORTED_RVA: 0x8966f30
        private void OnAmountChanged(string entityid, int oldvalue, int newvalue)
        {
            if (oldvalue != newvalue)
            {
                AmountChanged?.Invoke(oldvalue, newvalue);
                CheckEnabled();
            }
        }

        // PORTED_RVA: 0x8966f74
        private void OnExpiringTsChanged(string entityid, long oldvalue, long newvalue)
        {
            if (oldvalue != newvalue)
            {
                ExpiringTsChanged?.Invoke(oldvalue, newvalue);
                CheckEnabled();
            }
        }

        // PORTED_RVA: 0x8967138
        public void AddListeners()
        {
            _amountField.AddListener();
            _expiringTsField.AddListener();
            _amountField.ValueChanged += OnAmountChanged;
            _expiringTsField.ValueChanged += OnExpiringTsChanged;
        }

        // PORTED_RVA: 0x8967274
        public void RemoveListeners()
        {
            _amountField.RemoveListener();
            _expiringTsField.RemoveListener();
            _amountField.ValueChanged -= OnAmountChanged;
            _expiringTsField.ValueChanged -= OnExpiringTsChanged;
        }
    }
}
