// PORTED_CLASS: Framework.Legacy.Ecs.Model.SelectedDescribedModel`2
using Framework.Legacy.Core.Collection;
using Framework.Legacy.Core.Described;
using Framework.Legacy.Core.Identified;
using Framework.Legacy.Core.Property;
using Framework.Legacy.Ecs.Entity;

namespace Framework.Legacy.Ecs.Model
{
    public class SelectedDescribedModel<TDescription, TSelected> : DescribedModel<ReferenceProperty<TSelected>, TDescription>, IDescribedModel<TDescription>, IModel, IProperty, IIdentified, IDescribed<TDescription>, ISelectedModel<TSelected> where TDescription : IIdentified where TSelected : class, IIdentified
    {
        // PORTED_RVA: 0x7a7ec44
        // PORTED_RVA: 0x7a7ecf4
        public event SelectedChangedHandler<TSelected> ValueChanged;

        // PORTED_RVA: 0x7a7eee0
        public virtual TSelected Value => _data.Value;

        // PORTED_RVA: 0x7a7eda4
        public SelectedDescribedModel(string id, IEntity entity, TDescription description, IReadOnlyCollection<TSelected> collection)
            : base(entity, description, new ReferenceProperty<TSelected>(id, collection))
        {
            _data.Updated += OnPropertyUpdated;
        }

        // PORTED_RVA: 0x7a7eea4
        private void OnPropertyUpdated(TSelected oldValue, TSelected newValue)
        {
            Update(oldValue, newValue);
        }

        // PORTED_RVA: 0x7a7eeb4
        protected virtual void Update(TSelected oldValue, TSelected newValue)
        {
            CallValueChanged(oldValue, newValue);
        }

        // PORTED_RVA: 0x7a7eef8
        private void CallValueChanged(TSelected oldValue, TSelected value)
        {
            ValueChanged?.Invoke(this, oldValue, value);
        }
    }
}
