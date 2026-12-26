// PORTED_CLASS: Framework.Legacy.Ecs.Resource.Resource`1
using Framework.Legacy.Core.Described;
using Framework.Legacy.Core.Identified;
using Framework.Legacy.Core.Property;
using Framework.Legacy.Ecs.Entity;
using Framework.Legacy.Ecs.Model;

namespace Framework.Legacy.Ecs.Resource
{
    public abstract class Resource<T> : DescribedModel<T>, IResource, IDescribedModel<IResourceDescription>, IModel, IProperty, IIdentified, IDescribed<IResourceDescription> where T : IResourceDescription
    {
        protected readonly LongProperty _amount = new LongProperty("amount", 0L);

        // PORTED_RVA: 0x7a6d834
        // PORTED_RVA: 0x7a6d8d0
        public event ResourceChangedHandler AmountChanged;

        public abstract long Amount { get; set; }

        // PORTED_RVA: 0x7a6dae4
        IResourceDescription IDescribed<IResourceDescription>.Description => _description;

        // PORTED_RVA: 0x7a6d96c
        protected Resource(string id, IEntity entity, T description)
            : base(id, entity, description)
        {
            _data.AddProperty(_amount);
            _amount.Updated += OnAmountUpdated;
        }

        // PORTED_RVA: 0x7a6daec
        protected void CallAmountChanged(long oldAmount, long newAmount)
        {
            AmountChanged?.Invoke(this, oldAmount, newAmount);
        }

        // PORTED_RVA: 0x7a6db18
        private void OnAmountUpdated(long oldValue, long newValue)
        {
            CallAmountChanged(oldValue, newValue);
        }
    }
}
