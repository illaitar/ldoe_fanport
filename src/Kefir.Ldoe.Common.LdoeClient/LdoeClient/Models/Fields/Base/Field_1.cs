// PORTED_CLASS: LdoeClient.Models.Fields.Base.Field`1
using Framework.Legacy.Ecs.Entity;
using LdoeClient.Models.Battle.Updater;

namespace LdoeClient.Models.Fields.Base
{
    public abstract class Field<T> : IField<T>, IListener
    {
        private readonly IUpdater<IEntity> _updater;
        private bool _isDirty;
        protected T _oldValue;

        // PORTED_RVA: 0x6b81e1c
        // PORTED_RVA: 0x6b81ecc
        public event FieldChangedHandler<T> ValueChanged;

        public abstract T Value { get; }

        // PORTED_RVA: 0x6b81f7c
        protected Field(IUpdater<IEntity> updater)
        {
            _updater = updater;
        }

        // PORTED_RVA: 0x6b81fac
        protected void MarkDirty(T oldValue)
        {
            if (!_isDirty)
            {
                _oldValue = oldValue;
            }
            _isDirty = true;
        }

        // PORTED_RVA: 0x6b81fc8
        private void OnUpdated(long ts)
        {
            if (_isDirty)
            {
                _isDirty = false;
                ValueChanged?.Invoke(_updater.Entity.Id, _oldValue, Value);
                _oldValue = Value;
            }
        }

        // PORTED_RVA: 0x6b82150
        public virtual void AddListener()
        {
            _updater.Updated += OnUpdated;
        }

        // PORTED_RVA: 0x6b82238
        public virtual void RemoveListener()
        {
            _updater.Updated -= OnUpdated;
        }
    }
}
