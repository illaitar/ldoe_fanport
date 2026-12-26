// PORTED_CLASS: LdoeClient.Models.Fields.BoolField
using Framework.Legacy.Ecs.Entity;
using LdoeClient.Models.Battle.Updater;
using LdoeClient.Models.Fields.Base;
using Models.Model.BoolModel;

namespace LdoeClient.Models.Fields
{
    public class BoolField : Field<bool>, IBoolField, IField<bool>, IListener
    {
        private readonly IBoolModel _model;

        // PORTED_RVA: 0x89aa4dc
        public override bool Value => _model.Value;

        // PORTED_RVA: 0x89aa1d4
        public BoolField(IUpdater<IEntity> updater, IBoolModel field) : base(updater)
        {
            _model = field;
        }

        // PORTED_RVA: 0x89aa240
        private void OnValueChanged(IBoolModel model, bool oldValue, bool newValue)
        {
            if (oldValue != newValue)
            {
                MarkDirty(oldValue);
            }
        }

        // PORTED_RVA: 0x89aa2b8
        public override void AddListener()
        {
            base.AddListener();
            _model.ValueChanged += OnValueChanged;
        }

        // PORTED_RVA: 0x89aa3c8
        public override void RemoveListener()
        {
            base.RemoveListener();
            _model.ValueChanged -= OnValueChanged;
        }
    }
}
