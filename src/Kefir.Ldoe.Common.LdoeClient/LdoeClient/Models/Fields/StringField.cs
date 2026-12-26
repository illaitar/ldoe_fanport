// PORTED_CLASS: LdoeClient.Models.Fields.StringField
using Framework.Legacy.Ecs.Entity;
using Framework.Legacy.Ecs.String;
using LdoeClient.Models.Battle.Updater;
using LdoeClient.Models.Fields.Base;

namespace LdoeClient.Models.Fields
{
    public class StringField : Field<string>
    {
        private readonly IString _model;

        // PORTED_RVA: 0x89b1960
        public override string Value => _model.Value;

        // PORTED_RVA: 0x89b1650
        public StringField(IUpdater<IEntity> updater, IString model) : base(updater)
        {
            _model = model;
        }

        // PORTED_RVA: 0x89b16bc
        private void OnValueChanged(IString model, string oldValue, string newValue)
        {
            if (oldValue != newValue)
            {
                MarkDirty(oldValue);
            }
        }

        // PORTED_RVA: 0x89b173c
        public override void AddListener()
        {
            base.AddListener();
            _model.StringChanged += OnValueChanged;
        }

        // PORTED_RVA: 0x89b184c
        public override void RemoveListener()
        {
            base.RemoveListener();
            _model.StringChanged -= OnValueChanged;
        }
    }
}
