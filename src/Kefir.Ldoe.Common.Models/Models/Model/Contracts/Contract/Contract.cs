// PORTED_CLASS: Models.Model.Contracts.Contract.Contract
using System;
using Framework.Legacy.Core.Described;
using Framework.Legacy.Core.Identified;
using Framework.Legacy.Core.Property;
using Framework.Legacy.Ecs.Entity;
using Framework.Legacy.Ecs.Model;
using Models.Model.Contracts.ContractOption;

namespace Models.Model.Contracts.Contract
{
    public class Contract : DescribedModel<IContractDescription>, IContract, IDescribedModel<IContractDescription>, IModel, IProperty, IIdentified, IDescribed<IContractDescription>
    {
        private Action<IContract, long, long> TsUpdated;
        private ContractOptionChangedHandler OptionChanged;
        private ContractIntChangedHandler AmountChanged;
        private ContractBoolChangedHandler StartedChanged;
        private ContractLongChangedHandler TsChanged;
        private readonly ReferenceProperty<IContractOptionDescription> _option;
        private readonly IntProperty _amount;
        private readonly LongProperty _startTs;
        private readonly LongProperty _ts;

        // PORTED_RVA: 0x8bcd850
        // PORTED_RVA: 0x8bcd900
        public event Action<IContract, IContractOptionDescription, IContractOptionDescription> OptionUpdated;

        // PORTED_RVA: 0x8bcd9b0
        // PORTED_RVA: 0x8bcda60
        public event Action<IContract, int, int> AmountUpdated;

        // PORTED_RVA: 0x8bcdb10
        // PORTED_RVA: 0x8bcdbc0
        public event Action<IContract, bool, bool> StartedUpdated;

        // PORTED_RVA: 0x8bce4a4
        public IContractOptionDescription Option => _option.Value;

        // PORTED_RVA: 0x8bce4ec
        public int Amount => _amount.Value;

        // PORTED_RVA: 0x8bce534
        public bool Started => CheckStarted(_startTs.Value);

        // PORTED_RVA: 0x8bce584
        public long StartTs => _startTs.Value;

        // PORTED_RVA: 0x8bce5cc
        public long Ts => _ts.Value;

        // PORTED_RVA: 0x8bcdc70
        public Contract(string id, IEntity entity, IContractDescription description)
            : base(id, entity, description)
        {
            _option = _data.AddProperty(new ReferenceProperty<IContractOptionDescription>("option", description.Options));
            _amount = _data.AddProperty(new IntProperty("amount", 0));
            _startTs = _data.AddProperty(new LongProperty("start_ts", 0L));
            _ts = _data.AddProperty(new LongProperty("ts", 0L));
            _option.Updated += OnOptionUpdated;
            _startTs.Updated += OnStartTsUpdated;
            _amount.Updated += OnAmountUpdated;
            _ts.Updated += OnTsUpdated;
        }

        // PORTED_RVA: 0x8bce160
        private void OnOptionUpdated(IContractOptionDescription oldValue, IContractOptionDescription newValue)
        {
            CallOptionUpdated(oldValue, newValue);
            CallOptionChanged(oldValue, newValue);
        }

        // PORTED_RVA: 0x8bce228
        private void OnStartTsUpdated(long oldValue, long newValue)
        {
            bool oldStarted = CheckStarted(oldValue);
            bool newStarted = CheckStarted(newValue);
            CallStartedUpdated(oldStarted, newStarted);
            CallStartedChanged(oldStarted, newStarted);
        }

        // PORTED_RVA: 0x8bce314
        private void OnAmountUpdated(int oldValue, int newValue)
        {
            CallAmountUpdated(oldValue, newValue);
            CallAmountChanged(oldValue, newValue);
        }

        // PORTED_RVA: 0x8bce3dc
        private void OnTsUpdated(long oldValue, long newValue)
        {
            CallTsUpdated(oldValue, newValue);
            CallTsChanged(oldValue, newValue);
        }

        // PORTED_RVA: 0x8bce2a8
        private bool CheckStarted(long ts)
        {
            return ts != 0L;
        }

        // PORTED_RVA: 0x8bce1d0
        private void CallOptionUpdated(IContractOptionDescription oldValue, IContractOptionDescription newValue)
        {
            OptionUpdated?.Invoke(this, oldValue, newValue);
        }

        // PORTED_RVA: 0x8bce384
        private void CallAmountUpdated(int oldValue, int newValue)
        {
            AmountUpdated?.Invoke(this, oldValue, newValue);
        }

        // PORTED_RVA: 0x8bce2b4
        private void CallStartedUpdated(bool oldValue, bool newValue)
        {
            StartedUpdated?.Invoke(this, oldValue, newValue);
        }

        // PORTED_RVA: 0x8bce44c
        private void CallTsUpdated(long oldValue, long newValue)
        {
            TsUpdated?.Invoke(this, oldValue, newValue);
        }

        // PORTED_RVA: 0x8bce1fc
        private void CallOptionChanged(IContractOptionDescription oldValue, IContractOptionDescription newValue)
        {
            OptionChanged?.Invoke(this, oldValue, newValue);
        }

        // PORTED_RVA: 0x8bce3b0
        private void CallAmountChanged(int oldValue, int newValue)
        {
            AmountChanged?.Invoke(this, oldValue, newValue);
        }

        // PORTED_RVA: 0x8bce2e4
        private void CallStartedChanged(bool oldValue, bool newValue)
        {
            StartedChanged?.Invoke(this, oldValue, newValue);
        }

        // PORTED_RVA: 0x8bce478
        private void CallTsChanged(long oldValue, long newValue)
        {
            TsChanged?.Invoke(this, oldValue, newValue);
        }
    }
}
