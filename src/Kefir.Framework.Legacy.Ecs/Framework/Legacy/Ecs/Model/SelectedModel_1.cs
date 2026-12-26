// PORTED_CLASS: Framework.Legacy.Ecs.Model.SelectedModel`1
using Framework.Legacy.Core.Collection;
using Framework.Legacy.Core.Identified;
using Framework.Legacy.Core.Property;
using Framework.Legacy.Ecs.Entity;

namespace Framework.Legacy.Ecs.Model
{
    public class SelectedModel<T> : Model<ReferenceProperty<T>>, ISelectedModel<T>, IModel, IProperty, IIdentified where T : class, IIdentified
    {
        // PORTED_RVA: 0x7a805b0
        // PORTED_RVA: 0x7a80660
        public event SelectedChangedHandler<T> ValueChanged;

        // PORTED_RVA: 0x7a80844
        public virtual T Value => _data.Value;

        // PORTED_RVA: 0x7a80710
        public SelectedModel(string id, IEntity entity, IReadOnlyCollection<T> collection)
            : base(entity, new ReferenceProperty<T>(id, collection))
        {
            _data.Updated += OnPropertyUpdated;
        }

        // PORTED_RVA: 0x7a80808
        private void OnPropertyUpdated(T oldValue, T newValue)
        {
            Update(oldValue, newValue);
        }

        // PORTED_RVA: 0x7a80818
        protected virtual void Update(T oldValue, T newValue)
        {
            CallValueChanged(oldValue, newValue);
        }

        // PORTED_RVA: 0x7a8085c
        private void CallValueChanged(T oldValue, T value)
        {
            ValueChanged?.Invoke(this, oldValue, value);
        }
    }
}
