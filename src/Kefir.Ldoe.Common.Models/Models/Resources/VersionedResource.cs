// PORTED_CLASS: Models.Resources.VersionedResource
using Framework.Legacy.Core.Property;
using Framework.Legacy.Ecs.Entity;
using Framework.Legacy.Resource.Static;

namespace Models.Resources
{
    public class VersionedResource : Resource<IStaticResourceDescription>
    {
        private readonly LongProperty _version = new LongProperty("version", 0L);
        private readonly LongProperty _lastChangeAmount = new LongProperty("last_change", 0L);
        private readonly LongProperty _tsProperty = new LongProperty("ts", 0L);

        // PORTED_RVA: 0x8af6964
        public long Version => _version.Value;

        // PORTED_RVA: 0x8af69ac
        public long LastChangeAmount => _lastChangeAmount.Value;

        public override long Amount
        {
            // PORTED_RVA: 0x8af69f4
            get => _amount.Value;
            // PORTED_RVA: 0x8af6a3c
            set
            {
                long oldValue = _amount.Value;
                _amount.Value = value;
                OnAmountUpdated(oldValue, value);
                CallAmountChanged(oldValue, value);
            }
        }

        // PORTED_RVA: 0x8adbc58
        public VersionedResource(string id, IEntity entity, IStaticResourceDescription description)
            : base(id, entity, description)
        {
            _data.AddProperty(_lastChangeAmount);
            _data.AddProperty(_version);
        }

        // PORTED_RVA: 0x8af6ae4
        private void OnAmountUpdated(long oldValue, long newValue)
        {
            _version.Value++;
            _lastChangeAmount.Value = newValue - oldValue;
            _tsProperty.Value = _entity.Context.Timers.Now;
        }
    }
}
