// PORTED_CLASS: LdoeClient.Models.Fields.ByteField
using Framework.Legacy.Ecs.Entity;
using LdoeClient.Models.Battle.Updater;
using LdoeClient.Models.Fields.Base;
using Models.Model.Byte;

namespace LdoeClient.Models.Fields
{
    public class ByteField : Field<byte>, IByteField, IField<byte>, IListener
    {
        private readonly IByte _field;

        // PORTED_RVA: 0x89aa888
        public override byte Value => _field.Value;

        // PORTED_RVA: 0x89aa580
        public ByteField(IUpdater<IEntity> updater, IByte field) : base(updater)
        {
            _field = field;
        }

        // PORTED_RVA: 0x89aa5ec
        public override void AddListener()
        {
            base.AddListener();
            _field.ValueChanged += OnFieldChanged;
        }

        // PORTED_RVA: 0x89aa6fc
        public override void RemoveListener()
        {
            base.RemoveListener();
            _field.ValueChanged -= OnFieldChanged;
        }

        // PORTED_RVA: 0x89aa810
        private void OnFieldChanged(IByte model, byte oldvalue, byte newvalue)
        {
            if (oldvalue != newvalue)
            {
                MarkDirty(oldvalue);
            }
        }
    }
}
