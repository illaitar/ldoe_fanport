// PORTED_CLASS: Framework.Legacy.Core.Property.PrimitiveProperty`1
using Framework.Legacy.Core.BinaryStream;
using Framework.Legacy.Core.Identified;
using Framework.Legacy.Core.ReplicationSettings;
using Framework.Legacy.Core.Value;

namespace Framework.Legacy.Core.Property
{
    public abstract class PrimitiveProperty<T> : Property, IProperty, IIdentified
    {
        protected readonly IValue _nullValue = new NullValue();
        protected T _value;

        // PORTED_RVA: 0x773910c
        // PORTED_RVA: 0x77391bc
        public event UpdatedHandler<T> Updated;

        public T Value
        {
            // PORTED_RVA: 0x77392e8
            get => _value;
            // PORTED_RVA: 0x77392f0
            set
            {
                _value = value;
                MarkChanges();
            }
        }

        // PORTED_RVA: 0x773926c
        protected PrimitiveProperty(string id)
            : base(id)
        {
        }

        // PORTED_RVA: 0x7739300
        public override void From(IValue value)
        {
            UpdateItem(FromValue(value));
        }

        // PORTED_RVA: 0x773935c
        public override IValue Diff(IReplicationSettings settings)
        {
            return ToValue(_value);
        }

        // PORTED_RVA: 0x7739370
        public override void Update(IValue value)
        {
            From(value);
        }

        protected abstract IValue ToValue(T value);
        protected abstract T FromValue(IValue value);

        // PORTED_RVA: 0x773938c
        public override void FromBinary(IReplicationSettings settings, IBinaryReadStream stream)
        {
            TryFromBinaryItem(settings, stream, out T item);
            UpdateItem(item);
        }

        // PORTED_RVA: 0x77393f0
        protected void UpdateItem(T newValue)
        {
            T oldValue = _value;
            _value = newValue;
            CallUpdated(oldValue, newValue);
        }

        // PORTED_RVA: 0x7739424
        public override void UpdateBinary(IReplicationSettings settings, IBinaryReadStream stream)
        {
            FromBinary(settings, stream);
        }

        protected abstract void ToBinaryItem(IReplicationSettings settings, IBinaryWriteStream stream, T item);
        protected abstract bool TryFromBinaryItem(IReplicationSettings settings, IBinaryReadStream stream, out T item);

        // PORTED_RVA: 0x7739440
        private void CallUpdated(T oldValue, T newValue)
        {
            Updated?.Invoke(oldValue, newValue);
        }
    }
}
