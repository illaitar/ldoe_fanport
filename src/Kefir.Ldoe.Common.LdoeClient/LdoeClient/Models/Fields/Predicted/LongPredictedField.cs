// PORTED_CLASS: LdoeClient.Models.Fields.Predicted.LongPredictedField
using Framework.Legacy.Ecs.Entity;
using LdoeClient.Models.Battle.Updater;
using LdoeClient.Models.Fields.Base;
using Models.Model.Long;

namespace LdoeClient.Models.Fields.Predicted
{
    public class LongPredictedField : PredictedField<long>
    {
        private readonly ILong _field;

        // PORTED_RVA: 0x89b4fa4
        protected override long OriginalValue => _field.Value;

        // PORTED_RVA: 0x89b4cbc
        public LongPredictedField(IPredictionUpdater<IEntity> updater, ILong field) : base(updater)
        {
            _field = field;
        }

        // PORTED_RVA: 0x89b4d28
        private void OnValueChanged(ILong model, long oldValue, long newValue)
        {
            TryMarkDirty(oldValue);
        }

        // PORTED_RVA: 0x89b4d80
        public override void AddListener()
        {
            base.AddListener();
            _field.ValueChanged += OnValueChanged;
        }

        // PORTED_RVA: 0x89b4e90
        public override void RemoveListener()
        {
            base.RemoveListener();
            _field.ValueChanged -= OnValueChanged;
        }
    }
}
