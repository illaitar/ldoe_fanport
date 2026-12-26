// PORTED_CLASS: LdoeClient.Models.Fields.SelectedField`1
using Framework.Legacy.Core.Identified;
using Framework.Legacy.Ecs.Entity;
using Framework.Legacy.Ecs.Model;
using LdoeClient.Models.Battle.Updater;
using LdoeClient.Models.Fields.Base;

namespace LdoeClient.Models.Fields
{
    public class SelectedField<T> : Field<T> where T : class, IIdentified
    {
        private readonly ISelectedModel<T> _selectedModel;

        // PORTED_RVA: 0x7a7f58c
        public override T Value => _selectedModel.Value;

        // PORTED_RVA: 0x7a7f338
        public SelectedField(IUpdater<IEntity> updater, ISelectedModel<T> field) : base(updater)
        {
            _selectedModel = field;
        }

        // PORTED_RVA: 0x7a7f370
        private void OnValueChanged(ISelectedModel<T> model, T oldValue, T newValue)
        {
            if (oldValue != newValue)
            {
                MarkDirty(oldValue);
            }
        }

        // PORTED_RVA: 0x7a7f3a0
        public override void AddListener()
        {
            base.AddListener();
            _selectedModel.ValueChanged += OnValueChanged;
        }

        // PORTED_RVA: 0x7a7f494
        public override void RemoveListener()
        {
            base.RemoveListener();
            _selectedModel.ValueChanged -= OnValueChanged;
        }
    }
}
