// PORTED_CLASS: LdoeClient.Models.Fields.PlayerEntityIndexField
using Framework.Legacy.Ecs.Entity;
using LdoeClient.Models.Battle.Updater;
using LdoeClient.Models.Fields.Base;
using Models.Model.Long;

namespace LdoeClient.Models.Fields
{
    public class PlayerEntityIndexField : Field<long>, IPlayerEntityIndexField, IField<long>, IListener
    {
        private readonly ILong _field;

        // PORTED_RVA: 0x89ad814
        public override long Value => _field.Value;

        // PORTED_RVA: 0x89ad52c
        public PlayerEntityIndexField(IUpdater<IEntity> updater, ILong field) : base(updater)
        {
            _field = field;
        }

        // PORTED_RVA: 0x89ad598
        private void OnValueChanged(ILong model, long oldValue, long newValue)
        {
            MarkDirty(oldValue);
        }

        // PORTED_RVA: 0x89ad5f0
        public override void AddListener()
        {
            base.AddListener();
            _field.ValueChanged += OnValueChanged;
        }

        // PORTED_RVA: 0x89ad700
        public override void RemoveListener()
        {
            base.RemoveListener();
            _field.ValueChanged -= OnValueChanged;
        }
    }
}
