// PORTED_CLASS: LdoeClient.Models.Fields.StateField
using Framework.Legacy.Ecs.Entity;
using LdoeClient.Models.Battle.Updater;
using LdoeClient.Models.Fields.Base;
using Models.Model.State;

namespace LdoeClient.Models.Fields
{
    public class StateField : Field<bool>, IBoolField, IField<bool>, IListener
    {
        private readonly IState _model;

        // PORTED_RVA: 0x89b0e84
        public override bool Value => _model.Value;

        // PORTED_RVA: 0x89b0b7c
        public StateField(IUpdater<IEntity> updater, IState model) : base(updater)
        {
            _model = model;
        }

        // PORTED_RVA: 0x89b0be8
        private void OnValueChanged(IState state, bool oldValue, bool newValue)
        {
            if (oldValue != newValue)
            {
                MarkDirty(oldValue);
            }
        }

        // PORTED_RVA: 0x89b0c60
        public override void AddListener()
        {
            base.AddListener();
            _model.ValueChanged += OnValueChanged;
        }

        // PORTED_RVA: 0x89b0d70
        public override void RemoveListener()
        {
            base.RemoveListener();
            _model.ValueChanged -= OnValueChanged;
        }
    }
}
