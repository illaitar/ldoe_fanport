// PORTED_CLASS: LdoeClient.Models.Fields.LongField
using Framework.Legacy.Ecs.Entity;
using LdoeClient.Models.Battle.Updater;
using LdoeClient.Models.Fields.Base;
using Models.Model.Long;

namespace LdoeClient.Models.Fields
{
    public class LongField : Field<long>, ILongField, IField<long>, IListener
    {
        private readonly ILong _field;

        // PORTED_RVA: 0x89ad488
        public override long Value => _field.Value;

        // PORTED_RVA: 0x89ad184
        public LongField(IUpdater<IEntity> updater, ILong field) : base(updater)
        {
            _field = field;
        }

        // PORTED_RVA: 0x89ad1f0
        private void OnValueChanged(ILong model, long oldValue, long newValue)
        {
            if (oldValue != newValue)
            {
                MarkDirty(oldValue);
            }
        }

        // PORTED_RVA: 0x89ad264
        public override void AddListener()
        {
            base.AddListener();
            _field.ValueChanged += OnValueChanged;
        }

        // PORTED_RVA: 0x89ad374
        public override void RemoveListener()
        {
            base.RemoveListener();
            _field.ValueChanged -= OnValueChanged;
        }
    }
}
