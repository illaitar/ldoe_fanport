// PORTED_CLASS: LdoeClient.Models.Fields.IntField
using Framework.Legacy.Ecs.Entity;
using LdoeClient.Models.Battle.Updater;
using LdoeClient.Models.Fields.Base;
using Models.Model.Int;

namespace LdoeClient.Models.Fields
{
    public class IntField : Field<int>, IIntField, IField<int>, IListener
    {
        private readonly IInt _field;

        // PORTED_RVA: 0x89ac7c8
        public override int Value => _field.Value;

        // PORTED_RVA: 0x89ac4c4
        public IntField(IUpdater<IEntity> updater, IInt field) : base(updater)
        {
            _field = field;
        }

        // PORTED_RVA: 0x89ac530
        private void OnValueChanged(IInt model, int oldValue, int newValue)
        {
            if (oldValue != newValue)
            {
                MarkDirty(oldValue);
            }
        }

        // PORTED_RVA: 0x89ac5a4
        public override void AddListener()
        {
            base.AddListener();
            _field.ValueChanged += OnValueChanged;
        }

        // PORTED_RVA: 0x89ac6b4
        public override void RemoveListener()
        {
            _field.ValueChanged -= OnValueChanged;
            base.RemoveListener();
        }
    }
}
