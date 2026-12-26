// PORTED_CLASS: LdoeClient.Models.Fields.Predicted.BoolPredictedField
using Framework.Legacy.Ecs.Entity;
using LdoeClient.Models.Battle.Updater;
using LdoeClient.Models.Fields.Base;
using Models.Model.BoolModel;

namespace LdoeClient.Models.Fields.Predicted
{
    public class BoolPredictedField : PredictedField<bool>
    {
        private readonly IBoolModel _boolModel;

        // PORTED_RVA: 0x89b4c18
        protected override bool OriginalValue => _boolModel.Value;

        // PORTED_RVA: 0x89b4930
        public BoolPredictedField(IPredictionUpdater<IEntity> updater, IBoolModel boolModel) : base(updater)
        {
            _boolModel = boolModel;
        }

        // PORTED_RVA: 0x89b499c
        private void OnValueChanged(IBoolModel model, bool oldvalue, bool newvalue)
        {
            TryMarkDirty(oldvalue);
        }

        // PORTED_RVA: 0x89b49f4
        public override void AddListener()
        {
            base.AddListener();
            _boolModel.ValueChanged += OnValueChanged;
        }

        // PORTED_RVA: 0x89b4b04
        public override void RemoveListener()
        {
            base.RemoveListener();
            _boolModel.ValueChanged -= OnValueChanged;
        }
    }
}
