// PORTED_CLASS: Models.Resources.Resource`1
using Framework.Legacy.Core.Described;
using Framework.Legacy.Core.Identified;
using Framework.Legacy.Core.Property;
using Framework.Legacy.Ecs.Entity;
using Framework.Legacy.Ecs.Model;
using Framework.Legacy.Ecs.Resource;

namespace Models.Resources
{
    public abstract class Resource<T> : DescribedModel<T>, IResource, IDescribedModel<IResourceDescription>, IModel, IProperty, IIdentified, IDescribed<IResourceDescription> where T : IResourceDescription
    {
        protected readonly LongProperty _amount = new LongProperty("amount", 0L);
        private (bool, long, long) _amountChangedState;

        public event UpdatedHandler Updated
        {
            // PORTED_RVA: 0x7a6e09c
            add => _data.Updated += value;
            // PORTED_RVA: 0x7a6e0b4
            remove => _data.Updated -= value;
        }

        // PORTED_RVA: 0x7a6e0cc
        // PORTED_RVA: 0x7a6e168
        public event ResourceChangedHandler AmountChanged;

        public abstract long Amount { get; set; }

        // PORTED_RVA: 0x7a6e204
        IResourceDescription IDescribed<IResourceDescription>.Description => _description;

        // PORTED_RVA: 0x7a6e20c
        protected Resource(string id, IEntity entity, T description)
            : base(id, entity, description)
        {
            _data.AddProperty(_amount);
            _amount.Updated += OnAmountUpdated;
            _data.Updated += OnUpdated;
        }

        // PORTED_RVA: 0x7a6e3d0
        private void OnUpdated()
        {
            if (_amountChangedState.Item1)
            {
                AmountChanged?.Invoke(this, _amountChangedState.Item2, _amountChangedState.Item3);
            }
            _amountChangedState = default;
        }

        // PORTED_RVA: 0x7a6e410
        protected void CallAmountChanged(long oldAmount, long newAmount)
        {
            AmountChanged?.Invoke(this, oldAmount, newAmount);
        }

        // PORTED_RVA: 0x7a6e43c
        private void OnAmountUpdated(long oldValue, long newValue)
        {
            _amountChangedState = (true, oldValue, newValue);
        }
    }
}
