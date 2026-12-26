// PORTED_CLASS: LdoeClient.Models.Fields.Predicted.SelectedPredictedField`1
using Framework.Legacy.Core.Identified;
using Framework.Legacy.Ecs.Entity;
using Framework.Legacy.Ecs.Model;
using LdoeClient.Models.Battle.Updater;
using LdoeClient.Models.Fields.Base;

namespace LdoeClient.Models.Fields.Predicted
{
    public class SelectedPredictedField<T> : PredictedField<T> where T : class, IIdentified
    {
        private readonly ISelectedModel<T> _selectedModel;

        // PORTED_RVA: 0x7a80ad0
        protected override T OriginalValue => _selectedModel.Value;

        // PORTED_RVA: 0x7a80888
        public SelectedPredictedField(IPredictionUpdater<IEntity> updater, ISelectedModel<T> selectedModel) : base(updater)
        {
            _selectedModel = selectedModel;
        }

        // PORTED_RVA: 0x7a808c0
        private void OnValueChanged(ISelectedModel<T> model, T oldValue, T newValue)
        {
            TryMarkDirty(oldValue);
        }

        // PORTED_RVA: 0x7a808e4
        public override void AddListener()
        {
            base.AddListener();
            _selectedModel.ValueChanged += OnValueChanged;
        }

        // PORTED_RVA: 0x7a809d8
        public override void RemoveListener()
        {
            base.RemoveListener();
            _selectedModel.ValueChanged -= OnValueChanged;
        }
    }
}
