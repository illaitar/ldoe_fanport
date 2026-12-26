// PORTED_CLASS: Framework.Legacy.Core.Property.Replicated`1
using Framework.Legacy.Core.BinaryStream;
using Framework.Legacy.Core.Identified;
using Framework.Legacy.Core.ReplicationSettings;
using Framework.Legacy.Core.Value;

namespace Framework.Legacy.Core.Property
{
    public abstract class Replicated<T> : IProperty, IIdentified where T : class, IProperty
    {
        protected readonly T _data;

        public event ChangedHandler Changed
        {
            // PORTED_RVA: 0x7a68b5c
            add => _data.Changed += value;
            // PORTED_RVA: 0x7a68c04
            remove => _data.Changed -= value;
        }

        public string Id
        {
            // PORTED_RVA: 0x7a68cb0
            get => _data.Id;
        }

        // PORTED_RVA: 0x7a68b2c
        protected Replicated(T property)
        {
            _data = property;
        }

        // PORTED_RVA: 0x7a68d50
        public IValue To(IReplicationSettings settings)
        {
            return _data.To(settings);
        }

        // PORTED_RVA: 0x7a68dfc
        public void From(IValue value)
        {
            _data.From(value);
        }

        // PORTED_RVA: 0x7a68ea8
        public IValue Diff(IReplicationSettings settings)
        {
            return _data.Diff(settings);
        }

        // PORTED_RVA: 0x7a68f54
        public void Update(IValue value)
        {
            _data.Update(value);
        }

        // PORTED_RVA: 0x7a69000
        public void ToBinary(IReplicationSettings settings, IBinaryWriteStream stream)
        {
            _data.ToBinary(settings, stream);
        }

        // PORTED_RVA: 0x7a690bc
        public void FromBinary(IReplicationSettings settings, IBinaryReadStream stream)
        {
            _data.FromBinary(settings, stream);
        }

        // PORTED_RVA: 0x7a69178
        public void UpdateBinary(IReplicationSettings settings, IBinaryReadStream stream)
        {
            _data.UpdateBinary(settings, stream);
        }

        // PORTED_RVA: 0x7a69234
        public virtual void CompleteChanges()
        {
            _data.CompleteChanges();
        }
    }
}
